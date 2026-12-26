using lunch.Models.Internet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Internet
{
    /// <summary>
    /// Looks through the compiled code of lunch for anything that can open a connection, so that
    /// all internet access keeps going through <see cref="Network"/>.
    /// </summary>
    public class OneWayOutTests
    {
        private const BindingFlags Everything = BindingFlags.Public | BindingFlags.NonPublic
            | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;

        private static readonly string[] Online = ["System.Net", "LibGit2Sharp"];

        private static readonly Dictionary<short, OpCode> OpCodesByValue = typeof(OpCodes)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => (OpCode)field.GetValue(null)!)
            .ToDictionary(code => code.Value);

        [Fact]
        public void Only_Network_opens_connections()
        {
            var types = typeof(Network).Assembly.GetTypes();
            var allowed = typeof(Network).Namespace;

            Assert.NotEmpty(FindOnline(types.Where(type => type.Namespace == allowed)));
            Assert.Empty(FindOnline(types.Where(type => type.Namespace != allowed)));
        }

        [Fact]
        public void Connection_in_other_code_is_found()
        {
            var types = typeof(Offender).GetNestedTypes(Everything).Append(typeof(Offender));

            Assert.Contains(FindOnline(types), found => found.Contains("HttpClient.GetStringAsync"));
        }

        private static List<string> FindOnline(IEnumerable<Type> types) =>
        [
            .. from type in types
               from method in type.GetMethods(Everything).Concat<MethodBase>(type.GetConstructors(Everything))
               from used in UsedBy(method)
               let owner = used as Type ?? used.DeclaringType
               where Online.Any(name => owner?.Namespace == name || owner?.Namespace?.StartsWith(name + ".") == true)
               select $"{type.FullName}.{method.Name} uses {owner!.Name}.{used.Name}",
        ];

        /// <summary>Every type, method and field that the code of a method mentions.</summary>
        private static IEnumerable<MemberInfo> UsedBy(MethodBase method)
        {
            var code = method.GetMethodBody()?.GetILAsByteArray() ?? [];
            var typeArguments = method.DeclaringType!.GetGenericArguments();
            var methodArguments = method.IsGenericMethod ? method.GetGenericArguments() : [];

            for (var i = 0; i < code.Length;)
            {
                // Codes that start with 0xFE are two bytes long.
                var opCode = OpCodesByValue[code[i] == 0xFE ? (short)(0xFE00 | code[i + 1]) : code[i]];
                i += opCode.Size;

                switch (opCode.OperandType)
                {
                    case OperandType.InlineMethod or OperandType.InlineField
                        or OperandType.InlineType or OperandType.InlineTok:
                        yield return method.Module.ResolveMember(
                            BitConverter.ToInt32(code, i), typeArguments, methodArguments)!;
                        i += 4;
                        break;
                    case OperandType.InlineSwitch:
                        i += 4 + (4 * BitConverter.ToInt32(code, i));
                        break;
                    case OperandType.InlineNone:
                        break;
                    case OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar:
                        i += 1;
                        break;
                    case OperandType.InlineVar:
                        i += 2;
                        break;
                    case OperandType.InlineI8 or OperandType.InlineR:
                        i += 8;
                        break;
                    default:
                        i += 4;
                        break;
                }
            }
        }

        private sealed class Offender
        {
            public static async Task<string> GetAsync()
            {
                using var client = new HttpClient();
                return await client.GetStringAsync("https://test/");
            }
        }
    }
}
