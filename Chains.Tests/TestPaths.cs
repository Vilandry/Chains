namespace Chains.Tests;

internal static class TestPaths
{
    /// <summary>The folder that holds Chains, Chains.Tests and Client.</summary>
    public static string RepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "Client")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new DirectoryNotFoundException("Could not find the repository root.");
    }
}
