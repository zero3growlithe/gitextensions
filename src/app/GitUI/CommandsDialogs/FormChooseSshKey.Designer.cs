namespace GitUI.CommandsDialogs;

partial class FormChooseSshKey
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblCaption = new Label();
        lblUrl = new Label();
        comboBoxKeys = new ComboBox();
        btnBrowse = new Button();
        btnOk = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // lblCaption
        // 
        lblCaption.AutoSize = true;
        lblCaption.Font = new Font(Font, FontStyle.Bold);
        lblCaption.Location = new Point(12, 12);
        lblCaption.Name = "lblCaption";
        lblCaption.Size = new Size(235, 15);
        lblCaption.TabIndex = 0;
        lblCaption.Text = "Select the SSH private key to use for:";
        // 
        // lblUrl
        // 
        lblUrl.AutoEllipsis = true;
        lblUrl.ForeColor = SystemColors.ControlDarkDark;
        lblUrl.Location = new Point(12, 31);
        lblUrl.Name = "lblUrl";
        lblUrl.Size = new Size(476, 21);
        lblUrl.TabIndex = 1;
        // 
        // comboBoxKeys
        // 
        comboBoxKeys.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxKeys.FormattingEnabled = true;
        comboBoxKeys.IntegralHeight = false;
        comboBoxKeys.Location = new Point(12, 58);
        comboBoxKeys.Name = "comboBoxKeys";
        comboBoxKeys.Size = new Size(372, 23);
        comboBoxKeys.TabIndex = 2;
        // 
        // btnBrowse
        // 
        btnBrowse.Location = new Point(392, 57);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(96, 25);
        btnBrowse.TabIndex = 3;
        btnBrowse.Text = "Browse...";
        btnBrowse.UseVisualStyleBackColor = true;
        btnBrowse.Click += Browse_Click;
        // 
        // btnOk
        // 
        btnOk.DialogResult = DialogResult.OK;
        btnOk.Location = new Point(316, 132);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(79, 25);
        btnOk.TabIndex = 4;
        btnOk.Text = "OK";
        btnOk.UseVisualStyleBackColor = true;
        btnOk.Click += Ok_Click;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(409, 132);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(79, 25);
        btnCancel.TabIndex = 5;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // FormChooseSshKey
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnCancel;
        ClientSize = new Size(500, 169);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        Controls.Add(btnBrowse);
        Controls.Add(comboBoxKeys);
        Controls.Add(lblUrl);
        Controls.Add(lblCaption);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormChooseSshKey";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "SSH key";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblCaption;
    private Label lblUrl;
    private ComboBox comboBoxKeys;
    private Button btnBrowse;
    private Button btnOk;
    private Button btnCancel;
}
