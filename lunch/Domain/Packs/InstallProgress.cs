namespace lunch.Models.Packs
{
    /// <summary>How many files are done.</summary>
    /// <param name="IsMinecraft">
    /// If true, this counts the files of the game itself. Otherwise the blueprint's downloads.
    /// </param>
    internal sealed record InstallProgress(int Finished, int Total, bool IsMinecraft = false);
}
