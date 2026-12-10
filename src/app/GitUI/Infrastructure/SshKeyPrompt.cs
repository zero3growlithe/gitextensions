using GitCommands;
using GitCommands.Config;
using GitExtensions.Extensibility.Git;
using GitUI.CommandsDialogs;

namespace GitUI.Infrastructure;

/// <summary>
///  Asks the user which SSH private key to use for a remote and stores the selection for the repository.
/// </summary>
/// <remarks>
///  The selection is persisted in the repository configuration, so every later git operation
///  (including background fetches) uses the same key without asking again.
/// </remarks>
public static class SshKeyPrompt
{
    /// <summary>
    ///  Asks the user which SSH private key to use for <paramref name="remoteOrUrl"/> and stores the selection.
    /// </summary>
    /// <param name="owner">The window owning the selection dialog.</param>
    /// <param name="module">The module the operations are executed on.</param>
    /// <param name="remoteOrUrl">The name of the remote or the URL the operation connects to.</param>
    /// <returns>
    ///  <see langword="false"/> if the user cancelled the selection and the operation shall be aborted,
    ///  <see langword="true"/> otherwise.
    /// </returns>
    /// <remarks>
    ///  Nothing is asked (and <see langword="true"/> is returned) when the remote is not addressed over SSH.
    /// </remarks>
    public static bool EnsureSshKeySelected(IWin32Window? owner, IGitModule module, string? remoteOrUrl)
    {
        // plink takes the key from Pageant or from the remote's PuTTY key, never from the git settings
        // stored here, so there is nothing to ask for.
        if (GitSshHelpers.IsPlink)
        {
            return true;
        }

        string? url = ResolveSshUrl(module, remoteOrUrl);
        if (url is null)
        {
            return true;
        }

        string storedKey = module.GetStoredSshKey();
        string preselectedKey = string.IsNullOrEmpty(storedKey) ? AppSettings.LastSshKey : storedKey;

        if (!FormChooseSshKey.TrySelectKey(owner, url, preselectedKey, out string? keyPath))
        {
            return false;
        }

        ApplySshKey(module, keyPath);

        return true;
    }

    /// <summary>
    ///  Stores <paramref name="keyPath"/> as the SSH private key to use for <paramref name="module"/>.
    /// </summary>
    /// <param name="module">The module the key is stored for.</param>
    /// <param name="keyPath">The key, or <see langword="null"/> to use the default SSH key again.</param>
    public static void ApplySshKey(IGitModule module, string? keyPath)
    {
        if (string.IsNullOrWhiteSpace(keyPath))
        {
            module.ClearStoredSshKey();
            return;
        }

        module.SetStoredSshKey(keyPath);
        AppSettings.LastSshKey = keyPath;
    }

    private static string? ResolveSshUrl(IGitModule module, string? remoteOrUrl)
    {
        if (string.IsNullOrWhiteSpace(remoteOrUrl))
        {
            return null;
        }

        string remoteOrUrlTrimmed = remoteOrUrl.Trim();

        if (SshKeyHelper.IsSshUrl(remoteOrUrlTrimmed))
        {
            return remoteOrUrlTrimmed;
        }

        if (remoteOrUrlTrimmed == "--all")
        {
            // Fetching all remotes: ask once, using the first remote reachable over SSH.
            foreach (string remoteName in module.GetRemoteNames())
            {
                string? sshUrl = GetSshUrlOfRemote(module, remoteName);
                if (sshUrl is not null)
                {
                    return sshUrl;
                }
            }

            return null;
        }

        return GetSshUrlOfRemote(module, remoteOrUrlTrimmed);
    }

    private static string? GetSshUrlOfRemote(IGitModule module, string remoteName)
    {
        string url = module.GetEffectiveSetting(string.Format(SettingKeyString.RemotePushUrl, remoteName));

        if (!SshKeyHelper.IsSshUrl(url))
        {
            url = module.GetEffectiveSetting(string.Format(SettingKeyString.RemoteUrl, remoteName));
        }

        return SshKeyHelper.IsSshUrl(url) ? url.Trim() : null;
    }
}
