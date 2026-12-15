namespace barcode_Form
{
    partial class ReaderForm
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
            if (disposing)
            {
                components?.Dispose();
                picReaderPreview?.Image?.Dispose();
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
            this.tlpReaderRoot = new System.Windows.Forms.TableLayoutPanel();
            this.lblReaderTitle = new System.Windows.Forms.Label();
            this.lblReaderHint = new System.Windows.Forms.Label();
            this.flpReaderActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOpenImage = new System.Windows.Forms.Button();
            this.btnPasteImage = new System.Windows.Forms.Button();
            this.btnClearResults = new System.Windows.Forms.Button();
            this.btnReaderClose = new System.Windows.Forms.Button();
            this.tlpReaderContent = new System.Windows.Forms.TableLayoutPanel();
            this.grpReaderImage = new System.Windows.Forms.GroupBox();
            this.pnlReaderImage = new System.Windows.Forms.Panel();
            this.lblDropHint = new System.Windows.Forms.Label();
            this.picReaderPreview = new System.Windows.Forms.PictureBox();
            this.grpReaderResults = new System.Windows.Forms.GroupBox();
            this.dgvReaderResults = new System.Windows.Forms.DataGridView();
            this.colReaderText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReaderFormat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReaderCopy = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblReaderStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picReaderPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaderResults)).BeginInit();
            this.tlpReaderRoot.SuspendLayout();
            this.flpReaderActions.SuspendLayout();
            this.tlpReaderContent.SuspendLayout();
            this.grpReaderImage.SuspendLayout();
            this.pnlReaderImage.SuspendLayout();
            this.grpReaderResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpReaderRoot
            // 
            this.tlpReaderRoot.ColumnCount = 1;
            this.tlpReaderRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReaderRoot.Controls.Add(this.lblReaderTitle, 0, 0);
            this.tlpReaderRoot.Controls.Add(this.lblReaderHint, 0, 1);
            this.tlpReaderRoot.Controls.Add(this.flpReaderActions, 0, 2);
            this.tlpReaderRoot.Controls.Add(this.tlpReaderContent, 0, 3);
            this.tlpReaderRoot.Controls.Add(this.lblReaderStatus, 0, 4);
            this.tlpReaderRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReaderRoot.Location = new System.Drawing.Point(12, 12);
            this.tlpReaderRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpReaderRoot.Name = "tlpReaderRoot";
            this.tlpReaderRoot.RowCount = 5;
            this.tlpReaderRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpReaderRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpReaderRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpReaderRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReaderRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpReaderRoot.Size = new System.Drawing.Size(896, 596);
            this.tlpReaderRoot.TabIndex = 0;
            // 
            // lblReaderTitle
            // 
            this.lblReaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReaderTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblReaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblReaderTitle.Location = new System.Drawing.Point(0, 0);
            this.lblReaderTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblReaderTitle.Name = "lblReaderTitle";
            this.lblReaderTitle.Size = new System.Drawing.Size(896, 48);
            this.lblReaderTitle.TabIndex = 0;
            this.lblReaderTitle.Text = Loc.T("Reader.Title");
            this.lblReaderTitle.TextAlign = Loc.HeaderAlignment;
            // 
            // lblReaderHint
            // 
            this.lblReaderHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReaderHint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblReaderHint.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblReaderHint.Location = new System.Drawing.Point(0, 48);
            this.lblReaderHint.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblReaderHint.Name = "lblReaderHint";
            this.lblReaderHint.Size = new System.Drawing.Size(896, 24);
            this.lblReaderHint.TabIndex = 1;
            this.lblReaderHint.Text = Loc.T("Reader.Hint");
            this.lblReaderHint.TextAlign = Loc.HeaderAlignment;
            // 
            // flpReaderActions
            // 
            this.flpReaderActions.Controls.Add(this.btnOpenImage);
            this.flpReaderActions.Controls.Add(this.btnPasteImage);
            this.flpReaderActions.Controls.Add(this.btnClearResults);
            this.flpReaderActions.Controls.Add(this.btnReaderClose);
            this.flpReaderActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpReaderActions.FlowDirection = Loc.ContentFlowDirection;
            this.flpReaderActions.Location = new System.Drawing.Point(0, 80);
            this.flpReaderActions.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flpReaderActions.Name = "flpReaderActions";
            this.flpReaderActions.Size = new System.Drawing.Size(896, 46);
            this.flpReaderActions.TabIndex = 2;
            this.flpReaderActions.WrapContents = false;
            // 
            // btnOpenImage
            // 
            this.btnOpenImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOpenImage.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnOpenImage.Location = new System.Drawing.Point(752, 4);
            this.btnOpenImage.Margin = new System.Windows.Forms.Padding(4);
            this.btnOpenImage.Name = "btnOpenImage";
            this.btnOpenImage.Size = new System.Drawing.Size(140, 36);
            this.btnOpenImage.TabIndex = 0;
            this.btnOpenImage.Text = Loc.T("Reader.Open");
            this.btnOpenImage.UseVisualStyleBackColor = true;
            this.btnOpenImage.Click += new System.EventHandler(this.btnOpenImage_Click);
            // 
            // btnPasteImage
            // 
            this.btnPasteImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPasteImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPasteImage.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnPasteImage.Location = new System.Drawing.Point(604, 4);
            this.btnPasteImage.Margin = new System.Windows.Forms.Padding(4);
            this.btnPasteImage.Name = "btnPasteImage";
            this.btnPasteImage.Size = new System.Drawing.Size(140, 36);
            this.btnPasteImage.TabIndex = 1;
            this.btnPasteImage.Text = Loc.T("Reader.Paste");
            this.btnPasteImage.UseVisualStyleBackColor = true;
            this.btnPasteImage.Click += new System.EventHandler(this.btnPasteImage_Click);
            // 
            // btnClearResults
            // 
            this.btnClearResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearResults.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearResults.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnClearResults.Location = new System.Drawing.Point(496, 4);
            this.btnClearResults.Margin = new System.Windows.Forms.Padding(4);
            this.btnClearResults.Name = "btnClearResults";
            this.btnClearResults.Size = new System.Drawing.Size(100, 36);
            this.btnClearResults.TabIndex = 2;
            this.btnClearResults.Text = Loc.T("Common.Clear");
            this.btnClearResults.UseVisualStyleBackColor = true;
            this.btnClearResults.Click += new System.EventHandler(this.btnClearResults_Click);
            // 
            // btnReaderClose
            // 
            this.btnReaderClose.BackColor = System.Drawing.Color.DimGray;
            this.btnReaderClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReaderClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReaderClose.ForeColor = System.Drawing.Color.White;
            this.btnReaderClose.Location = new System.Drawing.Point(398, 4);
            this.btnReaderClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnReaderClose.Name = "btnReaderClose";
            this.btnReaderClose.Size = new System.Drawing.Size(90, 36);
            this.btnReaderClose.TabIndex = 3;
            this.btnReaderClose.Text = Loc.T("Common.Close");
            this.btnReaderClose.UseVisualStyleBackColor = false;
            this.btnReaderClose.Click += new System.EventHandler(this.btnReaderClose_Click);
            // 
            // tlpReaderContent
            // 
            this.tlpReaderContent.ColumnCount = 2;
            this.tlpReaderContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpReaderContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpReaderContent.Controls.Add(this.grpReaderImage, 0, 0);
            this.tlpReaderContent.Controls.Add(this.grpReaderResults, 1, 0);
            this.tlpReaderContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReaderContent.Location = new System.Drawing.Point(0, 134);
            this.tlpReaderContent.Margin = new System.Windows.Forms.Padding(0);
            this.tlpReaderContent.Name = "tlpReaderContent";
            this.tlpReaderContent.RowCount = 1;
            this.tlpReaderContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReaderContent.Size = new System.Drawing.Size(896, 426);
            this.tlpReaderContent.TabIndex = 3;
            // 
            // grpReaderImage
            // 
            this.grpReaderImage.Controls.Add(this.pnlReaderImage);
            this.grpReaderImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReaderImage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpReaderImage.ForeColor = System.Drawing.Color.Gainsboro;
            this.grpReaderImage.Location = new System.Drawing.Point(0, 0);
            this.grpReaderImage.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.grpReaderImage.Name = "grpReaderImage";
            this.grpReaderImage.Size = new System.Drawing.Size(332, 426);
            this.grpReaderImage.TabIndex = 0;
            this.grpReaderImage.TabStop = false;
            this.grpReaderImage.Text = Loc.T("Reader.ImageGroup");
            // 
            // pnlReaderImage
            // 
            this.pnlReaderImage.AllowDrop = true;
            this.pnlReaderImage.BackColor = System.Drawing.Color.White;
            this.pnlReaderImage.Controls.Add(this.lblDropHint);
            this.pnlReaderImage.Controls.Add(this.picReaderPreview);
            this.pnlReaderImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReaderImage.Location = new System.Drawing.Point(3, 21);
            this.pnlReaderImage.Margin = new System.Windows.Forms.Padding(6);
            this.pnlReaderImage.Name = "pnlReaderImage";
            this.pnlReaderImage.Size = new System.Drawing.Size(326, 402);
            this.pnlReaderImage.TabIndex = 0;
            this.pnlReaderImage.DragDrop += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragDrop);
            this.pnlReaderImage.DragEnter += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragEnter);
            // 
            // lblDropHint
            // 
            this.lblDropHint.AllowDrop = true;
            this.lblDropHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDropHint.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDropHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblDropHint.Location = new System.Drawing.Point(0, 0);
            this.lblDropHint.Name = "lblDropHint";
            this.lblDropHint.Size = new System.Drawing.Size(326, 402);
            this.lblDropHint.TabIndex = 0;
            this.lblDropHint.Text = Loc.T("Reader.DropHint");
            this.lblDropHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDropHint.DragDrop += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragDrop);
            this.lblDropHint.DragEnter += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragEnter);
            // 
            // picReaderPreview
            // 
            this.picReaderPreview.AccessibleName = Loc.T("Accessible.ReaderPreview");
            this.picReaderPreview.AccessibleDescription = Loc.T("Accessible.ControlDescription");
            this.picReaderPreview.AllowDrop = true;
            this.picReaderPreview.BackColor = System.Drawing.Color.White;
            this.picReaderPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picReaderPreview.Location = new System.Drawing.Point(0, 0);
            this.picReaderPreview.Name = "picReaderPreview";
            this.picReaderPreview.Size = new System.Drawing.Size(326, 402);
            this.picReaderPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picReaderPreview.TabIndex = 1;
            this.picReaderPreview.TabStop = false;
            this.picReaderPreview.Visible = false;
            this.picReaderPreview.DragDrop += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragDrop);
            this.picReaderPreview.DragEnter += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragEnter);
            // 
            // grpReaderResults
            // 
            this.grpReaderResults.Controls.Add(this.dgvReaderResults);
            this.grpReaderResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReaderResults.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpReaderResults.ForeColor = System.Drawing.Color.Gainsboro;
            this.grpReaderResults.Location = new System.Drawing.Point(348, 0);
            this.grpReaderResults.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.grpReaderResults.Name = "grpReaderResults";
            this.grpReaderResults.Size = new System.Drawing.Size(545, 426);
            this.grpReaderResults.TabIndex = 1;
            this.grpReaderResults.TabStop = false;
            this.grpReaderResults.Text = Loc.T("Reader.Results");
            // 
            // dgvReaderResults
            // 
            this.dgvReaderResults.AllowUserToAddRows = false;
            this.dgvReaderResults.AllowUserToDeleteRows = false;
            this.dgvReaderResults.AllowUserToResizeRows = false;
            this.dgvReaderResults.AccessibleName = Loc.T("Accessible.ResultsGrid");
            this.dgvReaderResults.AccessibleDescription = Loc.T("Accessible.ControlDescription");
            this.dgvReaderResults.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvReaderResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvReaderResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReaderResults.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReaderResults.ColumnHeadersHeight = 34;
            this.dgvReaderResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReaderResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReaderText,
            this.colReaderFormat,
            this.colReaderCopy});
            this.dgvReaderResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReaderResults.EnableHeadersVisualStyles = false;
            this.dgvReaderResults.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvReaderResults.Location = new System.Drawing.Point(3, 21);
            this.dgvReaderResults.Margin = new System.Windows.Forms.Padding(6);
            this.dgvReaderResults.MultiSelect = false;
            this.dgvReaderResults.Name = "dgvReaderResults";
            this.dgvReaderResults.ReadOnly = true;
            this.dgvReaderResults.RowHeadersVisible = false;
            this.dgvReaderResults.RowTemplate.Height = 34;
            this.dgvReaderResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReaderResults.Size = new System.Drawing.Size(539, 402);
            this.dgvReaderResults.TabIndex = 0;
            this.dgvReaderResults.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReaderResults_CellContentClick);
            // 
            // colReaderText
            // 
            this.colReaderText.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colReaderText.HeaderText = Loc.T("Reader.ColumnText");
            this.colReaderText.MinimumWidth = 160;
            this.colReaderText.Name = "colReaderText";
            this.colReaderText.ReadOnly = true;
            // 
            // colReaderFormat
            // 
            this.colReaderFormat.HeaderText = Loc.T("Reader.ColumnFormat");
            this.colReaderFormat.Name = "colReaderFormat";
            this.colReaderFormat.ReadOnly = true;
            this.colReaderFormat.Width = 90;
            // 
            // colReaderCopy
            // 
            this.colReaderCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colReaderCopy.HeaderText = Loc.T("Common.Copy");
            this.colReaderCopy.Name = "colReaderCopy";
            this.colReaderCopy.ReadOnly = true;
            this.colReaderCopy.Text = Loc.T("Common.Copy");
            this.colReaderCopy.UseColumnTextForButtonValue = true;
            this.colReaderCopy.Width = 80;
            // 
            // lblReaderStatus
            // 
            this.lblReaderStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReaderStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReaderStatus.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblReaderStatus.Location = new System.Drawing.Point(0, 568);
            this.lblReaderStatus.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblReaderStatus.Name = "lblReaderStatus";
            this.lblReaderStatus.Size = new System.Drawing.Size(896, 28);
            this.lblReaderStatus.TabIndex = 4;
            this.lblReaderStatus.Text = Loc.T("Common.Ready");
            this.lblReaderStatus.TextAlign = Loc.HeaderAlignment;
            // 
            // ReaderForm
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.CancelButton = this.btnReaderClose;
            this.ClientSize = new System.Drawing.Size(920, 620);
            this.Controls.Add(this.tlpReaderRoot);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(820, 580);
            this.Name = "ReaderForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.RightToLeft = Loc.FormRightToLeft;
            this.RightToLeftLayout = Loc.IsRightToLeft;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = Loc.T("Reader.Title");
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.ReaderForm_DragEnter);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ReaderForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.picReaderPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaderResults)).EndInit();
            this.tlpReaderRoot.ResumeLayout(false);
            this.tlpReaderRoot.PerformLayout();
            this.flpReaderActions.ResumeLayout(false);
            this.flpReaderActions.PerformLayout();
            this.tlpReaderContent.ResumeLayout(false);
            this.grpReaderImage.ResumeLayout(false);
            this.pnlReaderImage.ResumeLayout(false);
            this.grpReaderResults.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpReaderRoot;
        private System.Windows.Forms.Label lblReaderTitle;
        private System.Windows.Forms.Label lblReaderHint;
        private System.Windows.Forms.FlowLayoutPanel flpReaderActions;
        private System.Windows.Forms.Button btnOpenImage;
        private System.Windows.Forms.Button btnPasteImage;
        private System.Windows.Forms.Button btnClearResults;
        private System.Windows.Forms.Button btnReaderClose;
        private System.Windows.Forms.TableLayoutPanel tlpReaderContent;
        private System.Windows.Forms.GroupBox grpReaderImage;
        private System.Windows.Forms.Panel pnlReaderImage;
        private System.Windows.Forms.Label lblDropHint;
        private System.Windows.Forms.PictureBox picReaderPreview;
        private System.Windows.Forms.GroupBox grpReaderResults;
        private System.Windows.Forms.DataGridView dgvReaderResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReaderText;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReaderFormat;
        private System.Windows.Forms.DataGridViewButtonColumn colReaderCopy;
        private System.Windows.Forms.Label lblReaderStatus;
    }
}
