using QrTool.Core;
using QrTool;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace barcode_Form
{
    public partial class FormMain : Form
    {
        private static string LogoFallbackMessage => Loc.T("Messages.LogoFallback");

        private readonly QrGenerator qrGenerator = new();
        private readonly QrPngExporter pngExporter = new();
        private readonly QrSvgExporter svgExporter = new();
        private Color foregroundColor = Color.Black;
        private Color backgroundColor = Color.White;
        private QrErrorCorrection errorCorrectionLevel = QrErrorCorrection.M;
        private byte[] logoPng;
        private bool languageReady;

        public FormMain()
        {
            InitializeComponent();
            tlpHeader.ColumnCount = 4;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var about = new Button
            {
                Text = Loc.T("About.Title"), AutoSize = true, Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 104, 93),
                ForeColor = Color.White, Margin = Padding.Empty, Font = btnReadQr.Font,
                Padding = new Padding(8, 0, 8, 0), TabIndex = 3
            };
            about.Click += ShowAbout;
            tlpHeader.Controls.Add(about, 3, 0);
            Loc.ApplyDirection(this);
            Loc.ApplyAccessibility(this);
            lblLogoSize.Text = Loc.Format("Logo.SizeFormat", trkLogoSize.Value);
            cmbLanguage.SelectedIndex = Loc.IsRightToLeft ? 1 : 0;
            languageReady = true;
        }

        /// <summary>True when the form closed so Program can recreate it in the new language.</summary>
        public bool LanguageChangeRequested { get; private set; }

        private void ShowAbout(object sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = Loc.T("About.Title"), StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, Icon = Icon,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Font = Font, BackColor = Color.White, ForeColor = Color.FromArgb(19, 46, 57)
            };
            Loc.ApplyDirection(dialog);
            var panel = new TableLayoutPanel
            {
                ColumnCount = 1, AutoSize = true, Padding = new Padding(22),
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            dialog.Controls.Add(panel);
            Label Line(string text) => new Label
            {
                Text = text, Anchor = AnchorStyles.None, AutoSize = true,
                Margin = new Padding(6), TextAlign = ContentAlignment.MiddleCenter
            };
            var heading = Line("QR Tool  " + AuthorProfile.Version);
            heading.RightToLeft = RightToLeft.No;
            using var titleFont = new Font(Font.FontFamily, 16, FontStyle.Bold);
            heading.Font = titleFont;
            panel.Controls.Add(heading);
            panel.Controls.Add(Line(Loc.T("About.Description")));
            using var source = AuthorProfile.OpenLogo();
            using var original = Image.FromStream(source);
            int side = LogicalToDeviceUnits(112);
            using var image = new Bitmap(original, side, side);
            var logo = new Button
            {
                AccessibleName = Loc.T("About.Profile"), Image = image, Anchor = AnchorStyles.None,
                BackColor = Color.FromArgb(16, 53, 54), FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand, Size = new Size(side, side), RightToLeft = RightToLeft.No
            };
            logo.FlatAppearance.BorderSize = 0;
            var profile = new LinkLabel
            {
                Text = AuthorProfile.Caption, AutoSize = true, Anchor = AnchorStyles.None,
                LinkColor = Color.Teal, RightToLeft = RightToLeft.No, Margin = new Padding(8)
            };
            void OpenProfile()
            {
                if (!AuthorProfile.TryOpen())
                    MessageBox.Show(dialog, Loc.T("About.Error") + Environment.NewLine + AuthorProfile.Url, dialog.Text);
            }
            logo.Click += (_, _) => OpenProfile();
            profile.LinkClicked += (_, _) => OpenProfile();
            panel.Controls.Add(logo);
            panel.Controls.Add(profile);
            panel.Controls.Add(Line(Loc.T("About.Note")));
            var close = new Button { Text = Loc.T("Common.Close"), AutoSize = true,
                Anchor = AnchorStyles.None, DialogResult = DialogResult.Cancel };
            panel.Controls.Add(close);
            dialog.CancelButton = close;
            dialog.ShowDialog(this);
        }

        private void ReadSettings()
        {
            if (!rdoForegroundCustom.Checked)
            {
                foregroundColor = rdoForegroundWhite.Checked ? Color.White : Color.Black;
            }

            if (!rdoBackgroundCustom.Checked)
            {
                backgroundColor = rdoBackgroundWhite.Checked ? Color.White : Color.Black;
            }

            if (rdoEccL.Checked)
            {
                errorCorrectionLevel = QrErrorCorrection.L;
            }
            else if (rdoEccM.Checked)
            {
                errorCorrectionLevel = QrErrorCorrection.M;
            }
            else if (rdoEccQ.Checked)
            {
                errorCorrectionLevel = QrErrorCorrection.Q;
            }
            else if (rdoEccH.Checked)
            {
                errorCorrectionLevel = QrErrorCorrection.H;
            }
        }

        private QrGenerationResult GenerateQrPreview(string content)
        {
            var result = qrGenerator.Generate(CreateQrOptions(content));

            SetPreviewImage(UiHelpers.CreateBitmap(result.Png));
            return result;
        }

        private QrOptions CreateQrOptions(string content)
        {
            ReadSettings();

            var logo = logoPng is null
                ? null
                : new QrLogoOptions(
                    logoPng,
                    SizePercent: trkLogoSize.Value,
                    Padding: true,
                    PaddingColorHex: UiHelpers.ToHex(backgroundColor));

            return new QrOptions(
                content,
                PixelsPerModule: 25,
                ErrorCorrection: errorCorrectionLevel,
                DarkColorHex: UiHelpers.ToHex(foregroundColor),
                LightColorHex: UiHelpers.ToHex(backgroundColor),
                QuietZone: true,
                Logo: logo);
        }

        private int SelectedExportSize =>
            cmbExportSize.SelectedItem is int size ? size : 1024;

        private void SetPreviewImage(Image image)
        {
            var previous = picQrPreview.Image;
            picQrPreview.Image = image;
            previous?.Dispose();
        }

        private void SetLogoPreview(Image image)
        {
            var previous = picLogoPreview.Image;
            picLogoPreview.Image = image;
            previous?.Dispose();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!TryGetContent(out var content))
            {
                return;
            }

            try
            {
                var result = GenerateQrPreview(content);
                ShowGenerationResult(result);
            }
            catch (Exception ex)
            {
                ShowError(Loc.T("Error.GeneratePrefix") + UiHelpers.FriendlyMessage(ex));
                Debug.WriteLine(ex);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!TryGetContent(out var content))
            {
                return;
            }

            try
            {
                var exportSize = SelectedExportSize;
                var result = pngExporter.Export(CreateQrOptions(content), exportSize);
                var logoFallback = NotifyLogoFallback(result);

                using var dialog = new SaveFileDialog
                {
                    Filter = Loc.T("Common.PngFilter"),
                    DefaultExt = "png",
                    AddExtension = true,
                    FileName = UiHelpers.CreateDefaultFileName(content)
                };

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    using var bitmap = UiHelpers.CreateBitmap(result.Png);
                    bitmap.Save(dialog.FileName, ImageFormat.Png);
                    var lowContrast = UiHelpers.HasLowContrast(foregroundColor, backgroundColor);
                    SetStatus(
                        lowContrast
                            ? Loc.T("Status.LowContrast")
                            : logoFallback
                                ? LogoFallbackMessage
                                : Loc.Format("Status.PngSaved", exportSize),
                        logoFallback || lowContrast);
                }
                else
                {
                    SetStatus(Loc.T("Common.SaveCancelled"));
                }
            }
            catch (Exception ex)
            {
                ShowError(Loc.T("Error.SavePngPrefix") + UiHelpers.FriendlyMessage(ex));
                Debug.WriteLine(ex);
            }
        }

        private void btnExportSvg_Click(object sender, EventArgs e)
        {
            if (!TryGetContent(out var content))
            {
                return;
            }

            try
            {
                var svg = svgExporter.Export(CreateQrOptions(content));

                using var dialog = new SaveFileDialog
                {
                    Filter = Loc.T("Common.SvgFilter"),
                    DefaultExt = "svg",
                    AddExtension = true,
                    FileName = UiHelpers.CreateDefaultFileName(content)
                };

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    File.WriteAllText(dialog.FileName, svg, new UTF8Encoding(false));
                    SetStatus(Loc.T("Status.SvgSaved"));
                }
                else
                {
                    SetStatus(Loc.T("Common.SaveCancelled"));
                }
            }
            catch (Exception ex)
            {
                ShowError(Loc.T("Error.SaveSvgPrefix") + UiHelpers.FriendlyMessage(ex));
                Debug.WriteLine(ex);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!TryGetContent(out var content))
            {
                return;
            }

            try
            {
                var result = GenerateQrPreview(content);
                var logoFallback = NotifyLogoFallback(result);

                using var bitmap = UiHelpers.CreateBitmap(result.Png);
                UiHelpers.CopyImageToClipboard(bitmap);
                var lowContrast = UiHelpers.HasLowContrast(foregroundColor, backgroundColor);
                SetStatus(
                    lowContrast
                        ? Loc.T("Status.LowContrast")
                        : logoFallback
                            ? LogoFallbackMessage
                            : Loc.T("Status.ImageCopied"),
                    logoFallback || lowContrast);
            }
            catch (Exception ex)
            {
                ShowError(Loc.T("Error.CopyImagePrefix") + UiHelpers.FriendlyMessage(ex));
                Debug.WriteLine(ex);
            }
        }

        private void ShowGenerationResult(QrGenerationResult result)
        {
            if (NotifyLogoFallback(result))
            {
                return;
            }

            if (UiHelpers.HasLowContrast(foregroundColor, backgroundColor))
            {
                SetStatus(Loc.T("Status.LowContrast"), isWarning: true);
                return;
            }

            SetStatus(result.LogoApplied
                ? Loc.Format("Status.GeneratedWithLogo", result.FinalLogoPercent.ToString("0"))
                : Loc.T("Status.Generated"));
        }

        private bool NotifyLogoFallback(QrGenerationResult result)
        {
            if (string.IsNullOrEmpty(result.Warning))
            {
                return false;
            }

            Debug.WriteLine(result.Warning);
            SetStatus(LogoFallbackMessage, isWarning: true);
            MessageBox.Show(
                this,
                LogoFallbackMessage,
                Loc.T("Common.WarningTitle"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return true;
        }

        private bool TryGetContent(out string content)
        {
            content = string.Empty;

            if (!contentEditor.TryGetPayload(out var payload))
            {
                var message = string.IsNullOrWhiteSpace(contentEditor.ValidationMessage)
                    ? Loc.T("Validation.EnterContent")
                    : contentEditor.ValidationMessage;

                SetStatus(message);
                contentEditor.FocusFirstInput();
                return false;
            }

            content = payload.ToContent();
            return true;
        }

        private void rdoForegroundCustom_CheckedChanged(object sender, EventArgs e)
        {
            if (!rdoForegroundCustom.Checked)
            {
                foregroundColor = Color.Black;
                return;
            }

            using var dialog = new ColorDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                foregroundColor = dialog.Color;
            }
        }

        private void rdoBackgroundCustom_CheckedChanged(object sender, EventArgs e)
        {
            if (!rdoBackgroundCustom.Checked)
            {
                backgroundColor = Color.Black;
                return;
            }

            using var dialog = new ColorDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                backgroundColor = dialog.Color;
            }
        }

        private void btnChooseLogo_Click(object sender, EventArgs e)
        {
            try
            {
                using var dialog = new OpenFileDialog
                {
                    Title = Loc.T("Logo.FileDialogTitle"),
                    Filter = Loc.T("Common.PngFilter")
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                var bytes = File.ReadAllBytes(dialog.FileName);
                var preview = UiHelpers.CreateBitmap(bytes);

                logoPng = bytes;
                SetLogoPreview(preview);
                btnRemoveLogo.Enabled = true;
                btnChooseLogo.Text = Loc.T("Logo.Change");
                trkLogoSize.Enabled = true;
                grpErrorCorrection.Enabled = false;
                SetStatus(Loc.T("Status.LogoSelected"));
            }
            catch (Exception ex)
            {
                ShowError(Loc.T("Error.LoadLogoPrefix") + UiHelpers.FriendlyMessage(ex));
                Debug.WriteLine(ex);
            }
        }

        private void btnRemoveLogo_Click(object sender, EventArgs e)
        {
            logoPng = null;
            SetLogoPreview(null);
            btnRemoveLogo.Enabled = false;
            btnChooseLogo.Text = Loc.T("Logo.Choose");
            trkLogoSize.Enabled = false;
            grpErrorCorrection.Enabled = true;
            SetStatus(Loc.T("Status.LogoRemoved"));
        }

        private void trkLogoSize_ValueChanged(object sender, EventArgs e)
        {
            lblLogoSize.Text = Loc.Format("Logo.SizeFormat", trkLogoSize.Value);
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();

        private void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!languageReady || cmbLanguage.SelectedIndex < 0)
            {
                return;
            }

            var language = cmbLanguage.SelectedIndex == 1 ? "ar" : "en";
            if (language == Loc.Language)
            {
                return;
            }

            AppSettingsStore.SaveLanguage(language);
            Loc.SetLanguage(language);
            LanguageChangeRequested = true;
            Close();
        }

        private void btnReadQr_Click(object sender, EventArgs e)
        {
            using var reader = new ReaderForm();
            reader.ShowDialog(this);
        }

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                e.SuppressKeyPress = true;
                btnSave.PerformClick();
            }
            else if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnGenerate.PerformClick();
            }
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            picQrPreview.Image?.Dispose();
            picQrPreview.Image = null;
            picLogoPreview.Image?.Dispose();
            picLogoPreview.Image = null;
        }

        private void SetStatus(string message, bool isWarning = false)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = isWarning ? Color.Gold : Color.Gainsboro;
        }

        private void ShowError(string message)
        {
            SetStatus(message);
            MessageBox.Show(this, message, Loc.T("Common.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
