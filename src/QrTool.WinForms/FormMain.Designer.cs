using System.Drawing;
using System.Windows.Forms;

namespace barcode_Form
{
    partial class FormMain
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
                picQrPreview?.Image?.Dispose();
                picLogoPreview?.Image?.Dispose();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.flpLanguage = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.btnReadQr = new System.Windows.Forms.Button();
            this.tlpLeft = new System.Windows.Forms.TableLayoutPanel();
            this.lblContent = new System.Windows.Forms.Label();
            this.contentEditor = new barcode_Form.ContentEditor();
            this.grpErrorCorrection = new System.Windows.Forms.GroupBox();
            this.flpErrorCorrection = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoEccL = new System.Windows.Forms.RadioButton();
            this.rdoEccM = new System.Windows.Forms.RadioButton();
            this.rdoEccQ = new System.Windows.Forms.RadioButton();
            this.rdoEccH = new System.Windows.Forms.RadioButton();
            this.grpForeground = new System.Windows.Forms.GroupBox();
            this.flpForeground = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoForegroundBlack = new System.Windows.Forms.RadioButton();
            this.rdoForegroundWhite = new System.Windows.Forms.RadioButton();
            this.rdoForegroundCustom = new System.Windows.Forms.RadioButton();
            this.grpBackground = new System.Windows.Forms.GroupBox();
            this.flpBackground = new System.Windows.Forms.FlowLayoutPanel();
            this.rdoBackgroundWhite = new System.Windows.Forms.RadioButton();
            this.rdoBackgroundBlack = new System.Windows.Forms.RadioButton();
            this.rdoBackgroundCustom = new System.Windows.Forms.RadioButton();
            this.grpLogo = new System.Windows.Forms.GroupBox();
            this.tlpLogo = new System.Windows.Forms.TableLayoutPanel();
            this.flpLogoTop = new System.Windows.Forms.FlowLayoutPanel();
            this.picLogoPreview = new System.Windows.Forms.PictureBox();
            this.btnChooseLogo = new System.Windows.Forms.Button();
            this.btnRemoveLogo = new System.Windows.Forms.Button();
            this.tlpLogoSize = new System.Windows.Forms.TableLayoutPanel();
            this.lblLogoSize = new System.Windows.Forms.Label();
            this.trkLogoSize = new System.Windows.Forms.TrackBar();
            this.lblLogoHint = new System.Windows.Forms.Label();
            this.tlpRight = new System.Windows.Forms.TableLayoutPanel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.picQrPreview = new System.Windows.Forms.PictureBox();
            this.flpExport = new System.Windows.Forms.FlowLayoutPanel();
            this.lblExportSize = new System.Windows.Forms.Label();
            this.cmbExportSize = new System.Windows.Forms.ComboBox();
            this.btnExportSvg = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picQrPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkLogoSize)).BeginInit();
            this.tlpRoot.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.flpLanguage.SuspendLayout();
            this.tlpLeft.SuspendLayout();
            this.grpErrorCorrection.SuspendLayout();
            this.flpErrorCorrection.SuspendLayout();
            this.grpForeground.SuspendLayout();
            this.flpForeground.SuspendLayout();
            this.grpBackground.SuspendLayout();
            this.flpBackground.SuspendLayout();
            this.grpLogo.SuspendLayout();
            this.tlpLogo.SuspendLayout();
            this.flpLogoTop.SuspendLayout();
            this.tlpLogoSize.SuspendLayout();
            this.tlpRight.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 2;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpRoot.Controls.Add(this.tlpHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpLeft, 0, 1);
            this.tlpRoot.Controls.Add(this.tlpRight, 1, 1);
            this.tlpRoot.Controls.Add(this.lblStatus, 0, 2);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(12, 12);
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpRoot.SetColumnSpan(this.tlpHeader, 2);
            this.tlpRoot.SetColumnSpan(this.lblStatus, 2);
            this.tlpRoot.Size = new System.Drawing.Size(956, 656);
            this.tlpRoot.TabIndex = 0;
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 3;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpHeader.Controls.Add(this.lblTitle, 0, 0);
            this.tlpHeader.Controls.Add(this.flpLanguage, 1, 0);
            this.tlpHeader.Controls.Add(this.btnReadQr, 2, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpHeader.Size = new System.Drawing.Size(956, 44);
            this.tlpHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(150, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(806, 44);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = Loc.T("Main.Title");
            this.lblTitle.TextAlign = Loc.HeaderAlignment;
            // 
            // flpLanguage
            // 
            this.flpLanguage.Controls.Add(this.lblLanguage);
            this.flpLanguage.Controls.Add(this.cmbLanguage);
            this.flpLanguage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpLanguage.FlowDirection = Loc.ContentFlowDirection;
            this.flpLanguage.Location = new System.Drawing.Point(586, 0);
            this.flpLanguage.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.flpLanguage.Name = "flpLanguage";
            this.flpLanguage.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flpLanguage.Size = new System.Drawing.Size(212, 44);
            this.flpLanguage.TabIndex = 1;
            this.flpLanguage.WrapContents = false;
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLanguage.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblLanguage.Location = new System.Drawing.Point(113, 10);
            this.lblLanguage.Margin = new System.Windows.Forms.Padding(3, 6, 6, 3);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(69, 19);
            this.lblLanguage.TabIndex = 0;
            this.lblLanguage.Text = Loc.T("Main.LanguageLabel");
            // 
            // cmbLanguage
            // 
            this.cmbLanguage.AccessibleName = Loc.T("Accessible.LanguageSelector");
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Items.AddRange(new object[] {
            Loc.T("Language.English"),
            Loc.T("Language.Arabic")});
            this.cmbLanguage.Location = new System.Drawing.Point(3, 10);
            this.cmbLanguage.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(101, 25);
            this.cmbLanguage.TabIndex = 1;
            this.cmbLanguage.SelectedIndexChanged += new System.EventHandler(this.cmbLanguage_SelectedIndexChanged);
            // 
            // btnReadQr
            // 
            this.btnReadQr.BackColor = System.Drawing.Color.DimGray;
            this.btnReadQr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReadQr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadQr.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReadQr.ForeColor = System.Drawing.Color.White;
            this.btnReadQr.Location = new System.Drawing.Point(0, 0);
            this.btnReadQr.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnReadQr.Name = "btnReadQr";
            this.btnReadQr.Size = new System.Drawing.Size(142, 44);
            this.btnReadQr.TabIndex = 2;
            this.btnReadQr.Text = Loc.T("Main.ReadQr");
            this.btnReadQr.UseVisualStyleBackColor = false;
            this.btnReadQr.Click += new System.EventHandler(this.btnReadQr_Click);
            // 
            // tlpLeft
            // 
            this.tlpLeft.ColumnCount = 1;
            this.tlpLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeft.Controls.Add(this.lblContent, 0, 0);
            this.tlpLeft.Controls.Add(this.contentEditor, 0, 1);
            this.tlpLeft.Controls.Add(this.grpErrorCorrection, 0, 2);
            this.tlpLeft.Controls.Add(this.grpForeground, 0, 3);
            this.tlpLeft.Controls.Add(this.grpBackground, 0, 4);
            this.tlpLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeft.Location = new System.Drawing.Point(0, 56);
            this.tlpLeft.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tlpLeft.Name = "tlpLeft";
            this.tlpLeft.RowCount = 5;
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tlpLeft.Size = new System.Drawing.Size(450, 644);
            this.tlpLeft.TabIndex = 1;
            // 
            // lblContent
            // 
            this.lblContent.AutoSize = true;
            this.lblContent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblContent.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblContent.Location = new System.Drawing.Point(0, 0);
            this.lblContent.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(108, 21);
            this.lblContent.TabIndex = 0;
            this.lblContent.Text = Loc.T("Main.ContentLabel");
            // 
            // contentEditor
            // 
            this.contentEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentEditor.Location = new System.Drawing.Point(0, 29);
            this.contentEditor.Margin = new System.Windows.Forms.Padding(0, 4, 0, 12);
            this.contentEditor.Name = "contentEditor";
            this.contentEditor.AccessibleName = Loc.T("Main.ContentLabel");
            this.contentEditor.AccessibleDescription = Loc.T("Accessible.ControlDescription");
            this.contentEditor.Size = new System.Drawing.Size(427, 215);
            this.contentEditor.TabIndex = 1;
            // 
            // grpErrorCorrection
            // 
            this.grpErrorCorrection.Controls.Add(this.flpErrorCorrection);
            this.grpErrorCorrection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpErrorCorrection.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpErrorCorrection.ForeColor = System.Drawing.Color.Gainsboro;
            this.grpErrorCorrection.Location = new System.Drawing.Point(0, 256);
            this.grpErrorCorrection.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.grpErrorCorrection.Name = "grpErrorCorrection";
            this.grpErrorCorrection.Size = new System.Drawing.Size(427, 68);
            this.grpErrorCorrection.TabIndex = 2;
            this.grpErrorCorrection.TabStop = false;
            this.grpErrorCorrection.Text = Loc.T("Main.ErrorCorrectionGroup");
            // 
            // flpErrorCorrection
            // 
            this.flpErrorCorrection.Controls.Add(this.rdoEccL);
            this.flpErrorCorrection.Controls.Add(this.rdoEccM);
            this.flpErrorCorrection.Controls.Add(this.rdoEccQ);
            this.flpErrorCorrection.Controls.Add(this.rdoEccH);
            this.flpErrorCorrection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpErrorCorrection.FlowDirection = Loc.ContentFlowDirection;
            this.flpErrorCorrection.Location = new System.Drawing.Point(3, 21);
            this.flpErrorCorrection.Name = "flpErrorCorrection";
            this.flpErrorCorrection.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.flpErrorCorrection.Size = new System.Drawing.Size(421, 44);
            this.flpErrorCorrection.TabIndex = 0;
            this.flpErrorCorrection.WrapContents = false;
            // 
            // rdoEccL
            // 
            this.rdoEccL.AutoSize = true;
            this.rdoEccL.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoEccL.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoEccL.Location = new System.Drawing.Point(327, 8);
            this.rdoEccL.Margin = new System.Windows.Forms.Padding(6);
            this.rdoEccL.Name = "rdoEccL";
            this.rdoEccL.Size = new System.Drawing.Size(38, 25);
            this.rdoEccL.TabIndex = 0;
            this.rdoEccL.Text = "L";
            this.rdoEccL.UseVisualStyleBackColor = true;
            // 
            // rdoEccM
            // 
            this.rdoEccM.AutoSize = true;
            this.rdoEccM.Checked = true;
            this.rdoEccM.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoEccM.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoEccM.Location = new System.Drawing.Point(277, 8);
            this.rdoEccM.Margin = new System.Windows.Forms.Padding(6);
            this.rdoEccM.Name = "rdoEccM";
            this.rdoEccM.Size = new System.Drawing.Size(42, 25);
            this.rdoEccM.TabIndex = 1;
            this.rdoEccM.TabStop = true;
            this.rdoEccM.Text = "M";
            this.rdoEccM.UseVisualStyleBackColor = true;
            // 
            // rdoEccQ
            // 
            this.rdoEccQ.AutoSize = true;
            this.rdoEccQ.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoEccQ.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoEccQ.Location = new System.Drawing.Point(227, 8);
            this.rdoEccQ.Margin = new System.Windows.Forms.Padding(6);
            this.rdoEccQ.Name = "rdoEccQ";
            this.rdoEccQ.Size = new System.Drawing.Size(38, 25);
            this.rdoEccQ.TabIndex = 2;
            this.rdoEccQ.Text = "Q";
            this.rdoEccQ.UseVisualStyleBackColor = true;
            // 
            // rdoEccH
            // 
            this.rdoEccH.AutoSize = true;
            this.rdoEccH.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoEccH.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoEccH.Location = new System.Drawing.Point(177, 8);
            this.rdoEccH.Margin = new System.Windows.Forms.Padding(6);
            this.rdoEccH.Name = "rdoEccH";
            this.rdoEccH.Size = new System.Drawing.Size(38, 25);
            this.rdoEccH.TabIndex = 3;
            this.rdoEccH.Text = "H";
            this.rdoEccH.UseVisualStyleBackColor = true;
            // 
            // grpForeground
            // 
            this.grpForeground.Controls.Add(this.flpForeground);
            this.grpForeground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpForeground.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpForeground.ForeColor = System.Drawing.Color.Gainsboro;
            this.grpForeground.Location = new System.Drawing.Point(0, 332);
            this.grpForeground.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.grpForeground.Name = "grpForeground";
            this.grpForeground.Size = new System.Drawing.Size(427, 68);
            this.grpForeground.TabIndex = 3;
            this.grpForeground.TabStop = false;
            this.grpForeground.Text = Loc.T("Main.ForegroundGroup");
            // 
            // flpForeground
            // 
            this.flpForeground.Controls.Add(this.rdoForegroundBlack);
            this.flpForeground.Controls.Add(this.rdoForegroundWhite);
            this.flpForeground.Controls.Add(this.rdoForegroundCustom);
            this.flpForeground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpForeground.FlowDirection = Loc.ContentFlowDirection;
            this.flpForeground.Location = new System.Drawing.Point(3, 21);
            this.flpForeground.Name = "flpForeground";
            this.flpForeground.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.flpForeground.Size = new System.Drawing.Size(421, 44);
            this.flpForeground.TabIndex = 0;
            this.flpForeground.WrapContents = false;
            // 
            // rdoForegroundBlack
            // 
            this.rdoForegroundBlack.AutoSize = true;
            this.rdoForegroundBlack.Checked = true;
            this.rdoForegroundBlack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoForegroundBlack.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoForegroundBlack.Location = new System.Drawing.Point(300, 8);
            this.rdoForegroundBlack.Margin = new System.Windows.Forms.Padding(6);
            this.rdoForegroundBlack.Name = "rdoForegroundBlack";
            this.rdoForegroundBlack.Size = new System.Drawing.Size(63, 25);
            this.rdoForegroundBlack.TabIndex = 0;
            this.rdoForegroundBlack.TabStop = true;
            this.rdoForegroundBlack.Text = Loc.T("Color.Black");
            this.rdoForegroundBlack.UseVisualStyleBackColor = true;
            // 
            // rdoForegroundWhite
            // 
            this.rdoForegroundWhite.AutoSize = true;
            this.rdoForegroundWhite.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoForegroundWhite.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoForegroundWhite.Location = new System.Drawing.Point(207, 8);
            this.rdoForegroundWhite.Margin = new System.Windows.Forms.Padding(6);
            this.rdoForegroundWhite.Name = "rdoForegroundWhite";
            this.rdoForegroundWhite.Size = new System.Drawing.Size(66, 25);
            this.rdoForegroundWhite.TabIndex = 1;
            this.rdoForegroundWhite.Text = Loc.T("Color.White");
            this.rdoForegroundWhite.UseVisualStyleBackColor = true;
            // 
            // rdoForegroundCustom
            // 
            this.rdoForegroundCustom.AutoSize = true;
            this.rdoForegroundCustom.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoForegroundCustom.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoForegroundCustom.Location = new System.Drawing.Point(101, 8);
            this.rdoForegroundCustom.Margin = new System.Windows.Forms.Padding(6);
            this.rdoForegroundCustom.Name = "rdoForegroundCustom";
            this.rdoForegroundCustom.Size = new System.Drawing.Size(79, 25);
            this.rdoForegroundCustom.TabIndex = 2;
            this.rdoForegroundCustom.Text = Loc.T("Color.Custom");
            this.rdoForegroundCustom.UseVisualStyleBackColor = true;
            this.rdoForegroundCustom.CheckedChanged += new System.EventHandler(this.rdoForegroundCustom_CheckedChanged);
            // 
            // grpBackground
            // 
            this.grpBackground.Controls.Add(this.flpBackground);
            this.grpBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBackground.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBackground.ForeColor = System.Drawing.Color.Gainsboro;
            this.grpBackground.Location = new System.Drawing.Point(0, 408);
            this.grpBackground.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.grpBackground.Name = "grpBackground";
            this.grpBackground.Size = new System.Drawing.Size(427, 68);
            this.grpBackground.TabIndex = 4;
            this.grpBackground.TabStop = false;
            this.grpBackground.Text = Loc.T("Main.BackgroundGroup");
            // 
            // flpBackground
            // 
            this.flpBackground.Controls.Add(this.rdoBackgroundWhite);
            this.flpBackground.Controls.Add(this.rdoBackgroundBlack);
            this.flpBackground.Controls.Add(this.rdoBackgroundCustom);
            this.flpBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBackground.FlowDirection = Loc.ContentFlowDirection;
            this.flpBackground.Location = new System.Drawing.Point(3, 21);
            this.flpBackground.Name = "flpBackground";
            this.flpBackground.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.flpBackground.Size = new System.Drawing.Size(421, 44);
            this.flpBackground.TabIndex = 0;
            this.flpBackground.WrapContents = false;
            // 
            // rdoBackgroundWhite
            // 
            this.rdoBackgroundWhite.AutoSize = true;
            this.rdoBackgroundWhite.Checked = true;
            this.rdoBackgroundWhite.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoBackgroundWhite.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoBackgroundWhite.Location = new System.Drawing.Point(300, 8);
            this.rdoBackgroundWhite.Margin = new System.Windows.Forms.Padding(6);
            this.rdoBackgroundWhite.Name = "rdoBackgroundWhite";
            this.rdoBackgroundWhite.Size = new System.Drawing.Size(66, 25);
            this.rdoBackgroundWhite.TabIndex = 0;
            this.rdoBackgroundWhite.TabStop = true;
            this.rdoBackgroundWhite.Text = Loc.T("Color.White");
            this.rdoBackgroundWhite.UseVisualStyleBackColor = true;
            // 
            // rdoBackgroundBlack
            // 
            this.rdoBackgroundBlack.AutoSize = true;
            this.rdoBackgroundBlack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoBackgroundBlack.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoBackgroundBlack.Location = new System.Drawing.Point(207, 8);
            this.rdoBackgroundBlack.Margin = new System.Windows.Forms.Padding(6);
            this.rdoBackgroundBlack.Name = "rdoBackgroundBlack";
            this.rdoBackgroundBlack.Size = new System.Drawing.Size(63, 25);
            this.rdoBackgroundBlack.TabIndex = 1;
            this.rdoBackgroundBlack.Text = Loc.T("Color.Black");
            this.rdoBackgroundBlack.UseVisualStyleBackColor = true;
            // 
            // rdoBackgroundCustom
            // 
            this.rdoBackgroundCustom.AutoSize = true;
            this.rdoBackgroundCustom.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rdoBackgroundCustom.ForeColor = System.Drawing.Color.Gainsboro;
            this.rdoBackgroundCustom.Location = new System.Drawing.Point(101, 8);
            this.rdoBackgroundCustom.Margin = new System.Windows.Forms.Padding(6);
            this.rdoBackgroundCustom.Name = "rdoBackgroundCustom";
            this.rdoBackgroundCustom.Size = new System.Drawing.Size(79, 25);
            this.rdoBackgroundCustom.TabIndex = 2;
            this.rdoBackgroundCustom.Text = Loc.T("Color.Custom");
            this.rdoBackgroundCustom.UseVisualStyleBackColor = true;
            this.rdoBackgroundCustom.CheckedChanged += new System.EventHandler(this.rdoBackgroundCustom_CheckedChanged);
            // 
            // grpLogo
            // 
            this.grpLogo.Controls.Add(this.tlpLogo);
            this.grpLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLogo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpLogo.ForeColor = System.Drawing.Color.Gainsboro;
            this.grpLogo.Location = new System.Drawing.Point(0, 390);
            this.grpLogo.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.grpLogo.Name = "grpLogo";
            this.grpLogo.Size = new System.Drawing.Size(505, 144);
            this.grpLogo.TabIndex = 2;
            this.grpLogo.TabStop = false;
            this.grpLogo.Text = Loc.T("Main.LogoGroup");
            // 
            // tlpLogo
            // 
            this.tlpLogo.ColumnCount = 1;
            this.tlpLogo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLogo.Controls.Add(this.flpLogoTop, 0, 0);
            this.tlpLogo.Controls.Add(this.tlpLogoSize, 0, 1);
            this.tlpLogo.Controls.Add(this.lblLogoHint, 0, 2);
            this.tlpLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLogo.Location = new System.Drawing.Point(3, 21);
            this.tlpLogo.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLogo.Name = "tlpLogo";
            this.tlpLogo.RowCount = 3;
            this.tlpLogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpLogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpLogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpLogo.Size = new System.Drawing.Size(499, 120);
            this.tlpLogo.TabIndex = 0;
            // 
            // flpLogoTop
            // 
            this.flpLogoTop.AutoSize = true;
            this.flpLogoTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpLogoTop.Controls.Add(this.picLogoPreview);
            this.flpLogoTop.Controls.Add(this.btnChooseLogo);
            this.flpLogoTop.Controls.Add(this.btnRemoveLogo);
            this.flpLogoTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpLogoTop.FlowDirection = Loc.ContentFlowDirection;
            this.flpLogoTop.Location = new System.Drawing.Point(0, 0);
            this.flpLogoTop.Margin = new System.Windows.Forms.Padding(0);
            this.flpLogoTop.Name = "flpLogoTop";
            this.flpLogoTop.Size = new System.Drawing.Size(499, 60);
            this.flpLogoTop.TabIndex = 0;
            this.flpLogoTop.WrapContents = false;
            // 
            // picLogoPreview
            // 
            this.picLogoPreview.AccessibleName = Loc.T("Accessible.LogoPreview");
            this.picLogoPreview.AccessibleDescription = Loc.T("Accessible.ControlDescription");
            this.picLogoPreview.BackColor = System.Drawing.Color.White;
            this.picLogoPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogoPreview.Location = new System.Drawing.Point(384, 4);
            this.picLogoPreview.Margin = new System.Windows.Forms.Padding(4);
            this.picLogoPreview.Name = "picLogoPreview";
            this.picLogoPreview.Size = new System.Drawing.Size(52, 52);
            this.picLogoPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoPreview.TabIndex = 0;
            this.picLogoPreview.TabStop = false;
            // 
            // btnChooseLogo
            // 
            this.btnChooseLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChooseLogo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChooseLogo.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnChooseLogo.Location = new System.Drawing.Point(254, 4);
            this.btnChooseLogo.Margin = new System.Windows.Forms.Padding(4);
            this.btnChooseLogo.Name = "btnChooseLogo";
            this.btnChooseLogo.Size = new System.Drawing.Size(122, 36);
            this.btnChooseLogo.TabIndex = 1;
            this.btnChooseLogo.Text = Loc.T("Logo.Choose");
            this.btnChooseLogo.UseVisualStyleBackColor = true;
            this.btnChooseLogo.Click += new System.EventHandler(this.btnChooseLogo_Click);
            // 
            // btnRemoveLogo
            // 
            this.btnRemoveLogo.Enabled = false;
            this.btnRemoveLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveLogo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveLogo.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnRemoveLogo.Location = new System.Drawing.Point(142, 4);
            this.btnRemoveLogo.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemoveLogo.Name = "btnRemoveLogo";
            this.btnRemoveLogo.Size = new System.Drawing.Size(104, 36);
            this.btnRemoveLogo.TabIndex = 2;
            this.btnRemoveLogo.Text = Loc.T("Logo.Remove");
            this.btnRemoveLogo.UseVisualStyleBackColor = true;
            this.btnRemoveLogo.Click += new System.EventHandler(this.btnRemoveLogo_Click);
            // 
            // tlpLogoSize
            // 
            this.tlpLogoSize.ColumnCount = 2;
            this.tlpLogoSize.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpLogoSize.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLogoSize.Controls.Add(this.lblLogoSize, 0, 0);
            this.tlpLogoSize.Controls.Add(this.trkLogoSize, 1, 0);
            this.tlpLogoSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLogoSize.Location = new System.Drawing.Point(0, 60);
            this.tlpLogoSize.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLogoSize.Name = "tlpLogoSize";
            this.tlpLogoSize.RowCount = 1;
            this.tlpLogoSize.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLogoSize.Size = new System.Drawing.Size(499, 46);
            this.tlpLogoSize.TabIndex = 1;
            // 
            // lblLogoSize
            // 
            this.lblLogoSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogoSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLogoSize.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblLogoSize.Location = new System.Drawing.Point(0, 0);
            this.lblLogoSize.Margin = new System.Windows.Forms.Padding(0);
            this.lblLogoSize.Name = "lblLogoSize";
            this.lblLogoSize.Size = new System.Drawing.Size(170, 40);
            this.lblLogoSize.TabIndex = 0;
            this.lblLogoSize.Text = Loc.Format("Logo.SizeFormat", 18);
            this.lblLogoSize.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // trkLogoSize
            // 
            this.trkLogoSize.AutoSize = false;
            this.trkLogoSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trkLogoSize.Enabled = false;
            this.trkLogoSize.LargeChange = 1;
            this.trkLogoSize.Location = new System.Drawing.Point(174, 4);
            this.trkLogoSize.Margin = new System.Windows.Forms.Padding(4);
            this.trkLogoSize.Maximum = 25;
            this.trkLogoSize.Minimum = 10;
            this.trkLogoSize.Name = "trkLogoSize";
            this.trkLogoSize.AccessibleName = Loc.T("Logo.Size");
            this.trkLogoSize.AccessibleDescription = Loc.T("Accessible.ControlDescription");
            this.trkLogoSize.Size = new System.Drawing.Size(321, 38);
            this.trkLogoSize.SmallChange = 1;
            this.trkLogoSize.TabIndex = 1;
            this.trkLogoSize.TickFrequency = 1;
            this.trkLogoSize.TickStyle = System.Windows.Forms.TickStyle.BottomRight;
            this.trkLogoSize.Value = 18;
            this.trkLogoSize.ValueChanged += new System.EventHandler(this.trkLogoSize_ValueChanged);
            // 
            // lblLogoHint
            // 
            this.lblLogoHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogoHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblLogoHint.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblLogoHint.Location = new System.Drawing.Point(0, 100);
            this.lblLogoHint.Margin = new System.Windows.Forms.Padding(0);
            this.lblLogoHint.Name = "lblLogoHint";
            this.lblLogoHint.Size = new System.Drawing.Size(499, 18);
            this.lblLogoHint.TabIndex = 2;
            this.lblLogoHint.Text = Loc.T("Logo.Hint");
            this.lblLogoHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlpRight
            // 
            this.tlpRight.ColumnCount = 1;
            this.tlpRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRight.Controls.Add(this.lblPreview, 0, 0);
            this.tlpRight.Controls.Add(this.picQrPreview, 0, 1);
            this.tlpRight.Controls.Add(this.grpLogo, 0, 2);
            this.tlpRight.Controls.Add(this.flpExport, 0, 3);
            this.tlpRight.Controls.Add(this.flpActions, 0, 4);
            this.tlpRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRight.Location = new System.Drawing.Point(451, 56);
            this.tlpRight.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.tlpRight.Name = "tlpRight";
            this.tlpRight.RowCount = 5;
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpRight.Size = new System.Drawing.Size(505, 564);
            this.tlpRight.TabIndex = 2;
            // 
            // lblPreview
            // 
            this.lblPreview.AutoSize = true;
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPreview.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblPreview.Location = new System.Drawing.Point(0, 0);
            this.lblPreview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(133, 21);
            this.lblPreview.TabIndex = 0;
            this.lblPreview.Text = Loc.T("Main.PreviewLabel");
            // 
            // picQrPreview
            // 
            this.picQrPreview.AccessibleName = Loc.T("Accessible.QrPreview");
            this.picQrPreview.AccessibleDescription = Loc.T("Accessible.ControlDescription");
            this.picQrPreview.BackColor = System.Drawing.Color.White;
            this.picQrPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQrPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picQrPreview.Image = global::barcode_Form.Properties.Resources.Layer_12;
            this.picQrPreview.Location = new System.Drawing.Point(0, 29);
            this.picQrPreview.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.picQrPreview.MinimumSize = new System.Drawing.Size(220, 220);
            this.picQrPreview.Name = "picQrPreview";
            this.picQrPreview.Size = new System.Drawing.Size(505, 463);
            this.picQrPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQrPreview.TabIndex = 1;
            this.picQrPreview.TabStop = false;
            // 
            // flpExport
            // 
            this.flpExport.Controls.Add(this.lblExportSize);
            this.flpExport.Controls.Add(this.cmbExportSize);
            this.flpExport.Controls.Add(this.btnExportSvg);
            this.flpExport.Controls.Add(this.btnCopy);
            this.flpExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpExport.FlowDirection = Loc.ContentFlowDirection;
            this.flpExport.Location = new System.Drawing.Point(0, 512);
            this.flpExport.Margin = new System.Windows.Forms.Padding(0);
            this.flpExport.Name = "flpExport";
            this.flpExport.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.flpExport.Size = new System.Drawing.Size(505, 44);
            this.flpExport.TabIndex = 3;
            this.flpExport.WrapContents = false;
            // 
            // lblExportSize
            // 
            this.lblExportSize.AutoSize = true;
            this.lblExportSize.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblExportSize.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblExportSize.Location = new System.Drawing.Point(344, 8);
            this.lblExportSize.Margin = new System.Windows.Forms.Padding(3, 6, 8, 3);
            this.lblExportSize.Name = "lblExportSize";
            this.lblExportSize.Size = new System.Drawing.Size(145, 19);
            this.lblExportSize.TabIndex = 0;
            this.lblExportSize.Text = Loc.T("Main.ExportSizeLabel");
            // 
            // cmbExportSize
            // 
            this.cmbExportSize.AccessibleName = Loc.T("Main.ExportSizeLabel");
            this.cmbExportSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExportSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbExportSize.FormattingEnabled = true;
            this.cmbExportSize.Items.AddRange(new object[] {
            256,
            512,
            1024,
            2048});
            this.cmbExportSize.Location = new System.Drawing.Point(238, 6);
            this.cmbExportSize.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            this.cmbExportSize.Name = "cmbExportSize";
            this.cmbExportSize.Size = new System.Drawing.Size(80, 25);
            this.cmbExportSize.TabIndex = 1;
            this.cmbExportSize.SelectedIndex = 2;
            // 
            // btnExportSvg
            // 
            this.btnExportSvg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportSvg.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportSvg.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnExportSvg.Location = new System.Drawing.Point(130, 5);
            this.btnExportSvg.Margin = new System.Windows.Forms.Padding(4);
            this.btnExportSvg.Name = "btnExportSvg";
            this.btnExportSvg.Size = new System.Drawing.Size(92, 32);
            this.btnExportSvg.TabIndex = 2;
            this.btnExportSvg.Text = Loc.T("Main.ExportSvg");
            this.btnExportSvg.UseVisualStyleBackColor = true;
            this.btnExportSvg.Click += new System.EventHandler(this.btnExportSvg_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopy.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnCopy.Location = new System.Drawing.Point(22, 5);
            this.btnCopy.Margin = new System.Windows.Forms.Padding(4);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(92, 32);
            this.btnCopy.TabIndex = 3;
            this.btnCopy.Text = Loc.T("Main.CopyImage");
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnGenerate);
            this.flpActions.Controls.Add(this.btnSave);
            this.flpActions.Controls.Add(this.btnClose);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.FlowDirection = Loc.ContentFlowDirection;
            this.flpActions.Location = new System.Drawing.Point(0, 556);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(505, 56);
            this.flpActions.TabIndex = 4;
            this.flpActions.WrapContents = false;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(345, 6);
            this.btnGenerate.Margin = new System.Windows.Forms.Padding(6);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(154, 44);
            this.btnGenerate.TabIndex = 0;
            this.btnGenerate.Text = Loc.T("Main.Generate");
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(179, 6);
            this.btnSave.Margin = new System.Windows.Forms.Padding(6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(154, 44);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = Loc.T("Main.ExportPng");
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.DimGray;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(57, 6);
            this.btnClose.Margin = new System.Windows.Forms.Padding(6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 44);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = Loc.T("Common.Close");
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblStatus.Location = new System.Drawing.Point(0, 628);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(956, 28);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = Loc.T("Common.Ready");
            this.lblStatus.TextAlign = Loc.HeaderAlignment;
            // 
            // FormMain
            // 
            this.AcceptButton = this.btnGenerate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1000, 760);
            this.Controls.Add(this.tlpRoot);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(940, 700);
            this.Name = "FormMain";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.RightToLeft = Loc.FormRightToLeft;
            this.RightToLeftLayout = Loc.IsRightToLeft;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = Loc.T("App.Title");
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormMain_FormClosed);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormMain_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.picQrPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkLogoSize)).EndInit();
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            this.flpLanguage.ResumeLayout(false);
            this.flpLanguage.PerformLayout();
            this.tlpLeft.ResumeLayout(false);
            this.tlpLeft.PerformLayout();
            this.grpErrorCorrection.ResumeLayout(false);
            this.flpErrorCorrection.ResumeLayout(false);
            this.flpErrorCorrection.PerformLayout();
            this.grpForeground.ResumeLayout(false);
            this.flpForeground.ResumeLayout(false);
            this.flpForeground.PerformLayout();
            this.grpBackground.ResumeLayout(false);
            this.flpBackground.ResumeLayout(false);
            this.flpBackground.PerformLayout();
            this.grpLogo.ResumeLayout(false);
            this.tlpLogo.ResumeLayout(false);
            this.tlpLogo.PerformLayout();
            this.flpLogoTop.ResumeLayout(false);
            this.flpLogoTop.PerformLayout();
            this.tlpLogoSize.ResumeLayout(false);
            this.tlpLogoSize.PerformLayout();
            this.tlpRight.ResumeLayout(false);
            this.tlpRight.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.flpActions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flpLanguage;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Button btnReadQr;
        private System.Windows.Forms.TableLayoutPanel tlpLeft;
        private System.Windows.Forms.Label lblContent;
        private barcode_Form.ContentEditor contentEditor;
        private System.Windows.Forms.GroupBox grpErrorCorrection;
        private System.Windows.Forms.FlowLayoutPanel flpErrorCorrection;
        private System.Windows.Forms.RadioButton rdoEccL;
        private System.Windows.Forms.RadioButton rdoEccM;
        private System.Windows.Forms.RadioButton rdoEccQ;
        private System.Windows.Forms.RadioButton rdoEccH;
        private System.Windows.Forms.GroupBox grpForeground;
        private System.Windows.Forms.FlowLayoutPanel flpForeground;
        private System.Windows.Forms.RadioButton rdoForegroundBlack;
        private System.Windows.Forms.RadioButton rdoForegroundWhite;
        private System.Windows.Forms.RadioButton rdoForegroundCustom;
        private System.Windows.Forms.GroupBox grpBackground;
        private System.Windows.Forms.FlowLayoutPanel flpBackground;
        private System.Windows.Forms.RadioButton rdoBackgroundWhite;
        private System.Windows.Forms.RadioButton rdoBackgroundBlack;
        private System.Windows.Forms.RadioButton rdoBackgroundCustom;
        private System.Windows.Forms.GroupBox grpLogo;
        private System.Windows.Forms.TableLayoutPanel tlpLogo;
        private System.Windows.Forms.FlowLayoutPanel flpLogoTop;
        private System.Windows.Forms.PictureBox picLogoPreview;
        private System.Windows.Forms.Button btnChooseLogo;
        private System.Windows.Forms.Button btnRemoveLogo;
        private System.Windows.Forms.TableLayoutPanel tlpLogoSize;
        private System.Windows.Forms.Label lblLogoSize;
        private System.Windows.Forms.TrackBar trkLogoSize;
        private System.Windows.Forms.Label lblLogoHint;
        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.PictureBox picQrPreview;
        private System.Windows.Forms.FlowLayoutPanel flpExport;
        private System.Windows.Forms.Label lblExportSize;
        private System.Windows.Forms.ComboBox cmbExportSize;
        private System.Windows.Forms.Button btnExportSvg;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStatus;
    }
}
