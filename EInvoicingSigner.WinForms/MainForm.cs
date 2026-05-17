using System;
using System.IO;
using System.Windows.Forms;

namespace EInvoicingSigner.WinForms
{
    public sealed class MainForm : Form
    {
        private readonly TextBox _sourceFileTextBox = new TextBox();
        private readonly TextBox _pinTextBox = new TextBox();
        private readonly TextBox _issuerTextBox = new TextBox();
        private readonly TextBox _dllPathTextBox = new TextBox();
        private readonly Button _browseFileButton = new Button();
        private readonly Button _signButton = new Button();
        private readonly Button _saveSignedButton = new Button();
        private readonly Label _statusLabel = new Label();
        private readonly TextBox _canonicalTextBox = new TextBox();
        private readonly TextBox _cadesTextBox = new TextBox();
        private readonly TextBox _signedDocumentTextBox = new TextBox();

        public MainForm()
        {
            Text = "ETA E-Invoicing Signer";
            Width = 1100;
            Height = 750;
            StartPosition = FormStartPosition.CenterScreen;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(root);

            var inputGrid = BuildInputGrid();
            root.Controls.Add(inputGrid, 0, 0);

            var actionPanel = BuildActionPanel();
            root.Controls.Add(actionPanel, 0, 1);

            var outputTabs = BuildOutputTabs();
            root.Controls.Add(outputTabs, 0, 2);
        }

        private Control BuildInputGrid()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 3
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));

            _sourceFileTextBox.Dock = DockStyle.Fill;
            _pinTextBox.Dock = DockStyle.Fill;
            _pinTextBox.UseSystemPasswordChar = true;
            _issuerTextBox.Dock = DockStyle.Fill;
            _dllPathTextBox.Dock = DockStyle.Fill;
            _issuerTextBox.Text = "Egypt Trust Sealing CA";
            _dllPathTextBox.Text = "eps2003csp11.dll";

            _browseFileButton.Text = "Browse...";
            _browseFileButton.AutoSize = true;
            _browseFileButton.Click += BrowseFileButton_Click;

            grid.Controls.Add(new Label { Text = "Source JSON File", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            grid.Controls.Add(_sourceFileTextBox, 1, 0);
            grid.Controls.Add(_browseFileButton, 2, 0);

            grid.Controls.Add(new Label { Text = "Token PIN", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 1);
            grid.Controls.Add(_pinTextBox, 1, 1);
            grid.Controls.Add(new Label { Text = "", AutoSize = true }, 2, 1);

            grid.Controls.Add(new Label { Text = "Certificate Issuer", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 2);
            grid.Controls.Add(_issuerTextBox, 1, 2);
            grid.Controls.Add(new Label { Text = "", AutoSize = true }, 2, 2);

            grid.Controls.Add(new Label { Text = "PKCS#11 DLL", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 3);
            grid.Controls.Add(_dllPathTextBox, 1, 3);
            grid.Controls.Add(new Label { Text = "", AutoSize = true }, 2, 3);

            return grid;
        }

        private Control BuildActionPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 12, 0, 12)
            };

            _signButton.Text = "Sign Document";
            _signButton.AutoSize = true;
            _signButton.Click += SignButton_Click;

            _saveSignedButton.Text = "Save Signed JSON";
            _saveSignedButton.AutoSize = true;
            _saveSignedButton.Enabled = false;
            _saveSignedButton.Click += SaveSignedButton_Click;

            _statusLabel.AutoSize = true;
            _statusLabel.Text = "Ready.";
            _statusLabel.Padding = new Padding(12, 8, 0, 0);

            panel.Controls.Add(_signButton);
            panel.Controls.Add(_saveSignedButton);
            panel.Controls.Add(_statusLabel);
            return panel;
        }

        private Control BuildOutputTabs()
        {
            var tabs = new TabControl { Dock = DockStyle.Fill };

            _canonicalTextBox.Multiline = true;
            _canonicalTextBox.ScrollBars = ScrollBars.Both;
            _canonicalTextBox.WordWrap = false;
            _canonicalTextBox.Dock = DockStyle.Fill;

            _cadesTextBox.Multiline = true;
            _cadesTextBox.ScrollBars = ScrollBars.Both;
            _cadesTextBox.WordWrap = false;
            _cadesTextBox.Dock = DockStyle.Fill;

            _signedDocumentTextBox.Multiline = true;
            _signedDocumentTextBox.ScrollBars = ScrollBars.Both;
            _signedDocumentTextBox.WordWrap = false;
            _signedDocumentTextBox.Dock = DockStyle.Fill;

            var canonicalTab = new TabPage("Canonical");
            canonicalTab.Controls.Add(_canonicalTextBox);
            tabs.TabPages.Add(canonicalTab);

            var cadesTab = new TabPage("CAdES");
            cadesTab.Controls.Add(_cadesTextBox);
            tabs.TabPages.Add(cadesTab);

            var signedTab = new TabPage("Signed JSON");
            signedTab.Controls.Add(_signedDocumentTextBox);
            tabs.TabPages.Add(signedTab);

            return tabs;
        }

        private void BrowseFileButton_Click(object? sender, EventArgs e)
        {
            using var openDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Select SourceDocumentJson.json"
            };

            if (openDialog.ShowDialog(this) == DialogResult.OK)
                _sourceFileTextBox.Text = openDialog.FileName;
        }

        private void SignButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var sourceFilePath = _sourceFileTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
                    throw new InvalidOperationException("Please select a valid source JSON file.");

                var sourceDocumentJson = File.ReadAllText(sourceFilePath);
                var signer = new TokenSigner
                {
                    Pin = _pinTextBox.Text,
                    CertificateIssuer = _issuerTextBox.Text,
                    DllLibPath = _dllPathTextBox.Text
                };

                var artifacts = signer.SignDocument(sourceDocumentJson);
                _canonicalTextBox.Text = artifacts.CanonicalString;
                _cadesTextBox.Text = artifacts.Cades;
                _signedDocumentTextBox.Text = artifacts.FullSignedDocument;
                _saveSignedButton.Enabled = true;
                _statusLabel.Text = "Signing completed successfully.";
            }
            catch (Exception ex)
            {
                _statusLabel.Text = "Failed: " + ex.Message;
                MessageBox.Show(this, ex.ToString(), "Signing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveSignedButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_signedDocumentTextBox.Text))
                return;

            using var saveDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = "FullSignedDocument.json",
                Title = "Save Signed JSON"
            };

            if (saveDialog.ShowDialog(this) == DialogResult.OK)
            {
                File.WriteAllText(saveDialog.FileName, _signedDocumentTextBox.Text);
                _statusLabel.Text = "Saved signed JSON to " + saveDialog.FileName;
            }
        }
    }
}
