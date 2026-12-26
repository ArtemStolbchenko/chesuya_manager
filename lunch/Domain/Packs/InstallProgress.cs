namespace lunch.Models.Packs
{
    /// <summary>How many of a blueprint's downloads are done.</summary>
    internal sealed record InstallProgress(int Finished, int Total);
}
