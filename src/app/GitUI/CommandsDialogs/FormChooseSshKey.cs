using GitCommands;
using ResourceManager;

namespace GitUI.CommandsDialogs;

/// <summary>
///  Dialog asking which SSH private key shall be used to connect to a remote repository.
/// </summary>
public sealed partial class FormChooseSshKey : GitExtensionsForm
{
    private readonly TranslationString _defaultKeyText =
        new("(use the default SSH key)");

    private readonly TranslationString _selectKeyTitle =
        new("Select SSH private key");

    private readonly TranslationString _keyFilesFilter =
        new("Private keys (*.ppk;*.pem;id_*)|*.ppk;*.pem;id_*|All files (*.*)|*.*");

    private FormChooseSshKey(string url, IReadOnlyList<string> keys, string? preselectedKey)
    {
        InitializeComponent();
        InitializeComplete();

        lblUrl.Text = url;

        // Key paths are long, so widen the drop-down past the control width.
        comboBoxKeys.DropDownWidth = comboBoxKeys.Width * 2;

        comboBoxKeys.Items.Add(_defaultKeyText.Text);

        foreach (string key in keys)
        {
            comboBoxKeys.Items.Add(key);
        }

        int preselectedIndex = string.IsNullOrEmpty(preselectedKey) ? -1 : IndexOfKey(preselectedKey);

        // Index 0 offers to use the default SSH key, so keys start at index 1.
        comboBoxKeys.SelectedIndex = preselectedIndex > 0 ? preselectedIndex : 0;
    }

    /// <summary>
    ///  Gets the selected SSH private key, or <see langword="null"/> when the default SSH key shall be used.
    /// </summary>
    public string? SelectedKeyPath { get; private set; }

    /// <summary>
    ///  Shows the key selection dialog for <paramref name="url"/>.
    /// </summary>
    /// <param name="owner">The window owning the dialog.</param>
    /// <param name="url">The remote URL the key is used for.</param>
    /// <param name="preselectedKey">The key selected by default, typically the one last used for the repository.</param>
    /// <param name="keyPath">The selected key, or <see langword="null"/> if the default SSH key shall be used.</param>
    /// <returns><see langword="true"/> if the selection was confirmed, <see langword="false"/> if it was cancelled.</returns>
    public static bool TrySelectKey(IWin32Window? owner, string url, string? preselectedKey, out string? keyPath)
    {
        IReadOnlyList<string> keys = SshKeyHelper.GetSshKeyCandidates(preselectedKey);

        using FormChooseSshKey form = new(url, keys, preselectedKey);

        bool confirmed = form.ShowDialog(owner) == DialogResult.OK;
        keyPath = confirmed ? form.SelectedKeyPath : null;

        return confirmed;
    }

    private void Browse_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            CheckFileExists = true,
            Filter = _keyFilesFilter.Text,
            InitialDirectory = SshKeyHelper.GetSshDirectory() ?? string.Empty,
            Title = _selectKeyTitle.Text
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        string keyPath = dialog.FileName;
        int index = IndexOfKey(keyPath);
        if (index < 0)
        {
            index = comboBoxKeys.Items.Add(keyPath);
        }

        comboBoxKeys.SelectedIndex = index;
    }

    private void Ok_Click(object sender, EventArgs e)
    {
        if (comboBoxKeys.SelectedIndex <= 0)
        {
            SelectedKeyPath = null;
            return;
        }

        SelectedKeyPath = comboBoxKeys.SelectedItem as string;
    }

    private int IndexOfKey(string keyPath)
    {
        for (int index = 0; index < comboBoxKeys.Items.Count; index++)
        {
            if (comboBoxKeys.Items[index] is string item && StringComparer.OrdinalIgnoreCase.Equals(item, keyPath))
            {
                return index;
            }
        }

        return -1;
    }
}
