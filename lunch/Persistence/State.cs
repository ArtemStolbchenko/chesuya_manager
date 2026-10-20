using System;

namespace lunch.Persistence
{
    internal class State : ISerializable
    {
        public Guid Guid { get; set; }
        public DateTime Timestamp { get; set; }

        public string Name { get; set; }

        public Func<string> Serialize => this.Serialize;

        public State(Guid guid, DateTime timestamp, string name, Func<string> serialize)
        {
            this.Guid = guid;
            this.Timestamp = timestamp;
            this.Name = name;
            this.Guid = guid;
        }

        string ISerializable.Serialize() => this.Serialize();
    }
}
