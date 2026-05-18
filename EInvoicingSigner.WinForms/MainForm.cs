using System;
using System.IO;
using System.Windows.Forms;

namespace EInvoicingSigner.WinForms
{
    public sealed class MainForm : Form
    {
        private readonly TextBox _sourceFileTextBox = new TextBox();
        private readonly TextBox _pinTextBox = new TextBox();
        private readonly Button _browseFileButton = new Button();
        private readonly Button _signButton = new Button();
        private readonly Button _saveSignedButton = new Button();
        private readonly Label _statusLabel = new Label();
        private string? _signedDocumentJson;

        public MainForm()
        {
            Text = "Octo ETA E-Invoicing Signer";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Width = 560;
            Height = 220;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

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

            root.Controls.Add(BuildInputGrid(), 0, 0);
            root.Controls.Add(BuildActionPanel(), 0, 1);
            root.Controls.Add(_statusLabel, 0, 2);
        }

        private Control BuildInputGrid()
        {
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 3
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));

            _sourceFileTextBox.Dock = DockStyle.Fill;
            _pinTextBox.Dock = DockStyle.Fill;
            _pinTextBox.UseSystemPasswordChar = true;

            _browseFileButton.Text = "Browse...";
            _browseFileButton.AutoSize = true;
            _browseFileButton.Click += BrowseFileButton_Click;

            grid.Controls.Add(new Label { Text = "JSON file", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 0);
            grid.Controls.Add(_sourceFileTextBox, 1, 0);
            grid.Controls.Add(_browseFileButton, 2, 0);

            grid.Controls.Add(new Label { Text = "Token PIN", AutoSize = true, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, 1);
            grid.Controls.Add(_pinTextBox, 1, 1);
            grid.Controls.Add(new Label { Text = "", AutoSize = true }, 2, 1);

            return grid;
        }

        private Control BuildActionPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 12, 0, 0)
            };

            _signButton.Text = "Sign";
            _signButton.AutoSize = true;
            _signButton.Click += SignButton_Click;

            _saveSignedButton.Text = "Save";
            _saveSignedButton.AutoSize = true;
            _saveSignedButton.Enabled = false;
            _saveSignedButton.Click += SaveSignedButton_Click;

            panel.Controls.Add(_signButton);
            panel.Controls.Add(_saveSignedButton);
            return panel;
        }

        private void BrowseFileButton_Click(object? sender, EventArgs e)
        {
            using var openDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Select invoice JSON"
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
                    throw new InvalidOperationException("Please select a valid JSON file.");

                var sourceDocumentJson = TokenSigner.ReadSourceDocumentFromFile(sourceFilePath);
                var signer = new TokenSigner { Pin = _pinTextBox.Text };
                var artifacts = signer.SignDocument(sourceDocumentJson);

                _signedDocumentJson = artifacts.FullSignedDocument;
                _saveSignedButton.Enabled = true;
                _statusLabel.Text = "Signed successfully.";
            }
            catch (Exception ex)
            {
                _signedDocumentJson = null;
                _saveSignedButton.Enabled = false;
                _statusLabel.Text = "Failed: " + ex.Message;
                var detail = ex is InvalidDataException ? ex.Message : ex.ToString();
                MessageBox.Show(this, detail, "Signing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveSignedButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_signedDocumentJson))
                return;

            using var saveDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = "FullSignedDocument.json",
                Title = "Save signed JSON"
            };

            if (saveDialog.ShowDialog(this) == DialogResult.OK)
            {
                File.WriteAllText(saveDialog.FileName, _signedDocumentJson);
                _statusLabel.Text = "Saved to " + saveDialog.FileName;
            }
        }
    }
}
