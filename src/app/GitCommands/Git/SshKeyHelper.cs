using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using GitExtensions.Extensibility.Git;
using GitExtensions.Extensibility.Settings;

namespace GitCommands;

/// <summary>
///  Builds and stores the SSH private key used for the remotes of a repository.
/// </summary>
/// <remarks>
///  The selection is persisted in the repository configuration as <see cref="SshKeySettingName"/> and is
///  applied by writing <see cref="SshCommandSettingName"/>, which git honors for every transport
///  operation (fetch, pull, push, submodule update...).
/// </remarks>
public static partial class SshKeyHelper
{
    /// <summary>Git config key holding the ssh command built from the selected key.</summary>
    public const string SshCommandSettingName = "core.sshCommand";

    /// <summary>Git config key recording the SSH private key selected for the repository.</summary>
    public const string SshKeySettingName = "gitextensions.sshkey";

    private static readonly string[] NonKeyFileNames = ["config", "known_hosts", "known_hosts.old", "authorized_keys", "environment", "rc"];

    [GeneratedRegex(@"^[a-zA-Z]:[\\/]", RegexOptions.ExplicitCapture)]
    private static partial Regex DriveLetterRegex { get; }

    [GeneratedRegex(@"^(?:[^@/\\:]+@)?[^@/\\:]+:", RegexOptions.ExplicitCapture)]
    private static partial Regex ScpSyntaxRegex { get; }

    /// <summary>
    ///  Determines whether <paramref name="url"/> addresses a repository reachable over SSH
    ///  (<c>ssh://...</c> or the scp-like <c>[user@]host:path</c> syntax).
    /// </summary>
    public static bool IsSshUrl([NotNullWhen(returnValue: true)] string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        url = url.Trim();

        if (url.StartsWith("ssh://", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // Other protocols (http, https, git, file) are never SSH URLs.
        if (url.Contains("://", StringComparison.Ordinal))
        {
            return false;
        }

        // Local paths, including Windows drive letters, are not SSH URLs.
        if (DriveLetterRegex.IsMatch(url) || url.StartsWith('\\') || url.StartsWith('/') || url.StartsWith('.'))
        {
            return false;
        }

        return ScpSyntaxRegex.IsMatch(url);
    }

    /// <summary>
    ///  Builds the value of the <c>core.sshCommand</c> setting that forces <paramref name="keyPath"/>
    ///  as the identity used for SSH connections.
    /// </summary>
    public static string BuildSshCommand(string keyPath)
    {
        string key = keyPath.ToPosixPath().Quote();

        if (GitSshHelpers.IsPlink)
        {
            return $"{AppSettings.SshPath.ToPosixPath().Quote()} -i {key}";
        }

        // Fall back to the ssh command resolved from the PATH, which is the ssh bundled with git.
        string sshCommand = string.IsNullOrWhiteSpace(AppSettings.SshPath) ? "ssh" : AppSettings.SshPath.ToPosixPath().Quote();
        return $"{sshCommand} -i {key} -o IdentitiesOnly=yes";
    }

    /// <summary>
    ///  Returns the directory holding the user's SSH keys, or <see langword="null"/> if it cannot be determined.
    /// </summary>
    public static string? GetSshDirectory()
    {
        string home = EnvironmentConfiguration.GetHomeDir();
        if (string.IsNullOrEmpty(home))
        {
            home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }

        return string.IsNullOrEmpty(home) ? null : Path.Combine(home, ".ssh");
    }

    /// <summary>
    ///  Returns the SSH private keys the user may choose from, with <paramref name="preferredKey"/> first.
    /// </summary>
    public static IReadOnlyList<string> GetSshKeyCandidates(string? preferredKey)
    {
        List<string> keys = [];

        Add(preferredKey);

        foreach (string key in EnumerateSshDirectoryKeys())
        {
            Add(key);
        }

        return keys;

        void Add(string? keyPath)
        {
            if (!string.IsNullOrWhiteSpace(keyPath) && !keys.Contains(keyPath, StringComparer.OrdinalIgnoreCase))
            {
                keys.Add(keyPath);
            }
        }
    }

    /// <summary>
    ///  Enumerates the SSH private keys found in the user's SSH directory.
    /// </summary>
    public static IReadOnlyList<string> EnumerateSshDirectoryKeys()
    {
        string? sshDirectory = GetSshDirectory();
        if (string.IsNullOrEmpty(sshDirectory) || !Directory.Exists(sshDirectory))
        {
            return [];
        }

        string[] files;
        try
        {
            files = Directory.GetFiles(sshDirectory);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return [];
        }

        return files
            .Where(IsPrivateKeyFile)
            .OrderBy(static path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool IsPrivateKeyFile(string path)
    {
        string fileName = Path.GetFileName(path);

        if (fileName.StartsWith('.') || fileName.EndsWith(".pub", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (NonKeyFileNames.Contains(fileName, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        string extension = Path.GetExtension(fileName);
        return extension.Length == 0
            || extension.Equals(".ppk", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".pem", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".key", StringComparison.OrdinalIgnoreCase)
            || fileName.StartsWith("id_", StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>
///  Reads and writes the SSH private key selected for a repository.
/// </summary>
public static class SshKeyModuleExtensions
{
    /// <summary>
    ///  Returns the path of the SSH private key stored for this repository, or an empty string if none is stored.
    /// </summary>
    public static string GetStoredSshKey(this IGitModule module)
        => module.GetEffectiveSetting(SshKeyHelper.SshKeySettingName);

    /// <summary>
    ///  Stores <paramref name="keyPath"/> as the SSH private key used for this repository.
    /// </summary>
    public static void SetStoredSshKey(this IGitModule module, string keyPath)
    {
        module.SetSetting(SshKeyHelper.SshCommandSettingName, SshKeyHelper.BuildSshCommand(keyPath));
        module.SetSetting(SshKeyHelper.SshKeySettingName, keyPath.ConvertPathToGitSetting()!);
    }

    /// <summary>
    ///  Removes the SSH private key stored for this repository, if any.
    /// </summary>
    public static void ClearStoredSshKey(this IGitModule module)
    {
        if (string.IsNullOrEmpty(module.GetStoredSshKey()))
        {
            return;
        }

        module.UnsetSetting(SshKeyHelper.SshCommandSettingName);
        module.UnsetSetting(SshKeyHelper.SshKeySettingName);
    }
}
