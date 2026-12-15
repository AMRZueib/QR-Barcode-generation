using QrTool.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace barcode_Form
{
    /// <summary>
    /// Reads one or more QR codes from an image file, a drop, or the clipboard.
    /// </summary>
    public partial class ReaderForm : Form
    {
        private static readonly HashSet<string> SupportedImageExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".png",
                ".jpg",
                ".jpeg",
                ".bmp",
                ".gif",
                ".webp"
            };

        private readonly QrReader qrReader = new();

        public ReaderForm()
        {
            InitializeComponent();
            Loc.ApplyDirection(this);
            Loc.ApplyAccessibility(this);
        }

        private void btnOpenImage_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = Loc.T("Reader.OpenTitle"),
                Filter = Loc.T("Reader.FileFilter")
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadImageFile(dialog.FileName);
            }
        }

        private void btnPasteImage_Click(object sender, EventArgs e) => PasteFromClipboard();

        private void btnClearResults_Click(object sender, EventArgs e)
        {
            dgvReaderResults.Rows.Clear();
            grpReaderResults.Text = Loc.T("Reader.Results");
            SetReaderPreview(null);
            SetReaderStatus(Loc.T("Common.Ready"));
        }

        private void btnReaderClose_Click(object sender, EventArgs e) => Close();

        private void ReaderForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                e.SuppressKeyPress = true;
                PasteFromClipboard();
            }
            else if (e.Control && e.KeyCode == Keys.O)
            {
                e.SuppressKeyPress = true;
                btnOpenImage.PerformClick();
            }
        }

        private void ReaderForm_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data is not null && e.Data.GetDataPresent(DataFormats.FileDrop)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void ReaderForm_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0)
            {
                SetReaderStatus(Loc.T("Reader.NoFileInDrop"), isWarning: true);
                return;
            }

            var imageFile = files.FirstOrDefault(IsSupportedImageFile);
            if (imageFile is null)
            {
                SetReaderStatus(Loc.T("Reader.UnsupportedDrop"), isWarning: true);
                return;
            }

            LoadImageFile(imageFile);
        }

        private void LoadImageFile(string path)
        {
            if (!IsSupportedImageFile(path))
            {
                SetReaderStatus(Loc.T("Reader.UnsupportedFormat"), isWarning: true);
                return;
            }

            try
            {
                LoadImageBytes(File.ReadAllBytes(path), Path.GetFileName(path));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                SetReaderStatus(
                    Loc.T("Error.OpenImagePrefix") + UiHelpers.FriendlyMessage(ex),
                    isWarning: true);
            }
        }

        private void LoadImageBytes(byte[] imageBytes, string sourceLabel)
        {
            try
            {
                var results = qrReader.Read(imageBytes);

                ShowPreview(imageBytes);
                ShowResults(results);

                SetReaderStatus(results.Count == 0
                    ? Loc.Format("Reader.NoQrFound", sourceLabel)
                    : Loc.Format("Reader.CodesRead", results.Count, sourceLabel),
                    isWarning: results.Count == 0);
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine(ex);
                SetReaderStatus(Loc.T("Error.InvalidImage"), isWarning: true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowReaderError(Loc.T("Error.ReadImagePrefix") + UiHelpers.FriendlyMessage(ex));
            }
        }

        private void PasteFromClipboard()
        {
            try
            {
                if (!Clipboard.ContainsImage())
                {
                    SetReaderStatus(Loc.T("Reader.ClipboardNoImage"), isWarning: true);
                    return;
                }

                using var image = Clipboard.GetImage();
                if (image is null)
                {
                    SetReaderStatus(Loc.T("Reader.ClipboardImageFailed"), isWarning: true);
                    return;
                }

                using var stream = new MemoryStream();
                image.Save(stream, ImageFormat.Png);
                LoadImageBytes(stream.ToArray(), Loc.T("Reader.ClipboardSource"));
            }
            catch (ExternalException ex)
            {
                Debug.WriteLine(ex);
                ShowReaderError(Loc.T("Error.ClipboardBusy"));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowReaderError(Loc.T("Error.PasteImagePrefix") + UiHelpers.FriendlyMessage(ex));
            }
        }

        private void ShowPreview(byte[] imageBytes)
        {
            try
            {
                SetReaderPreview(UiHelpers.CreateBitmap(imageBytes));
            }
            catch (Exception ex)
            {
                // Some decodable formats have no GDI+ preview; reading still succeeded.
                Debug.WriteLine(ex);
                SetReaderPreview(null);
            }
        }

        private void SetReaderPreview(Image image)
        {
            var previous = picReaderPreview.Image;
            picReaderPreview.Image = image;
            previous?.Dispose();

            picReaderPreview.Visible = image is not null;
            lblDropHint.Visible = image is null;
        }

        private void ShowResults(IReadOnlyList<QrReadResult> results)
        {
            dgvReaderResults.Rows.Clear();

            foreach (var result in results)
            {
                dgvReaderResults.Rows.Add(result.Text, result.Format);
            }

            grpReaderResults.Text = results.Count == 0
                ? Loc.T("Reader.Results")
                : Loc.Format("Reader.ResultsCount", results.Count);
        }

        private void dgvReaderResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colReaderCopy.Index)
            {
                return;
            }

            var text = dgvReaderResults.Rows[e.RowIndex].Cells[colReaderText.Index].Value?.ToString();
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            try
            {
                UiHelpers.CopyTextToClipboard(text);
                SetReaderStatus(Loc.T("Reader.TextCopied"));
            }
            catch (ExternalException ex)
            {
                Debug.WriteLine(ex);
                SetReaderStatus(Loc.T("Error.CopyText"), isWarning: true);
            }
        }

        private static bool IsSupportedImageFile(string path) =>
            SupportedImageExtensions.Contains(Path.GetExtension(path));

        private void SetReaderStatus(string message, bool isWarning = false)
        {
            lblReaderStatus.Text = message;
            lblReaderStatus.ForeColor = isWarning ? Color.Gold : Color.Gainsboro;
        }

        private void ShowReaderError(string message)
        {
            SetReaderStatus(message, isWarning: true);
            MessageBox.Show(this, message, Loc.T("Common.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
