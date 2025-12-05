namespace MobileShop
{
    partial class Frmstock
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
            if (disposing && (components != null))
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmstock));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnshowData = new Guna.UI.WinForms.GunaButton();
            this.gunaDataGridView1 = new Guna.UI.WinForms.GunaDataGridView();
            this.txtCompany = new Guna.UI.WinForms.GunaLabel();
            this.label2 = new Guna.UI.WinForms.GunaLabel();
            this.txtRAM = new Guna.UI.WinForms.GunaLabel();
            this.txtInternalStorage = new Guna.UI.WinForms.GunaLabel();
            this.txtExpandableMemory = new Guna.UI.WinForms.GunaLabel();
            this.txtDisplay = new Guna.UI.WinForms.GunaLabel();
            this.txtRearCamera = new Guna.UI.WinForms.GunaLabel();
            this.txtFrontCamera = new Guna.UI.WinForms.GunaLabel();
            this.txtCn = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtModelName = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtRM = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtIS = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtEM = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtDy = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtRC = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtFC = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtST = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtFS = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtFingerprintSensor = new Guna.UI.WinForms.GunaLabel();
            this.txtSimType = new Guna.UI.WinForms.GunaLabel();
            this.txtType = new Guna.UI.WinForms.GunaLabel();
            this.txtPrice = new Guna.UI.WinForms.GunaLabel();
            this.txtPP = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtN = new Guna.UI.WinForms.GunaLineTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gunaDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnshowData
            // 
            this.btnshowData.AnimationHoverSpeed = 0.07F;
            this.btnshowData.AnimationSpeed = 0.03F;
            this.btnshowData.BackColor = System.Drawing.Color.Transparent;
            this.btnshowData.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(221)))));
            this.btnshowData.BorderColor = System.Drawing.Color.Black;
            this.btnshowData.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnshowData.FocusedColor = System.Drawing.Color.Empty;
            this.btnshowData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnshowData.ForeColor = System.Drawing.Color.White;
            this.btnshowData.Image = ((System.Drawing.Image)(resources.GetObject("btnshowData.Image")));
            this.btnshowData.ImageSize = new System.Drawing.Size(30, 30);
            this.btnshowData.Location = new System.Drawing.Point(12, 12);
            this.btnshowData.Name = "btnshowData";
            this.btnshowData.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.btnshowData.OnHoverBorderColor = System.Drawing.Color.Black;
            this.btnshowData.OnHoverForeColor = System.Drawing.Color.White;
            this.btnshowData.OnHoverImage = null;
            this.btnshowData.OnPressedColor = System.Drawing.Color.Black;
            this.btnshowData.Radius = 29;
            this.btnshowData.Size = new System.Drawing.Size(188, 54);
            this.btnshowData.TabIndex = 0;
            this.btnshowData.Text = "ShowData";
            this.btnshowData.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // gunaDataGridView1
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.gunaDataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gunaDataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gunaDataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.gunaDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gunaDataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gunaDataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gunaDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gunaDataGridView1.ColumnHeadersHeight = 4;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gunaDataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.gunaDataGridView1.EnableHeadersVisualStyles = false;
            this.gunaDataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.gunaDataGridView1.Location = new System.Drawing.Point(0, 72);
            this.gunaDataGridView1.Name = "gunaDataGridView1";
            this.gunaDataGridView1.RowHeadersVisible = false;
            this.gunaDataGridView1.RowHeadersWidth = 62;
            this.gunaDataGridView1.RowTemplate.Height = 28;
            this.gunaDataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gunaDataGridView1.Size = new System.Drawing.Size(1015, 278);
            this.gunaDataGridView1.TabIndex = 1;
            this.gunaDataGridView1.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.Guna;
            this.gunaDataGridView1.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.gunaDataGridView1.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.gunaDataGridView1.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.gunaDataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.gunaDataGridView1.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.gunaDataGridView1.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.gunaDataGridView1.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.gunaDataGridView1.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.gunaDataGridView1.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gunaDataGridView1.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.gunaDataGridView1.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.gunaDataGridView1.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.gunaDataGridView1.ThemeStyle.HeaderStyle.Height = 4;
            this.gunaDataGridView1.ThemeStyle.ReadOnly = false;
            this.gunaDataGridView1.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.gunaDataGridView1.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gunaDataGridView1.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.gunaDataGridView1.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.gunaDataGridView1.ThemeStyle.RowsStyle.Height = 28;
            this.gunaDataGridView1.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.gunaDataGridView1.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.gunaDataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gunaDataGridView1_CellContentClick);
            // 
            // txtCompany
            // 
            this.txtCompany.AutoSize = true;
            this.txtCompany.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCompany.Location = new System.Drawing.Point(7, 394);
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.Size = new System.Drawing.Size(86, 22);
            this.txtCompany.TabIndex = 2;
            this.txtCompany.Text = "Company";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(7, 444);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "ModelName";
            // 
            // txtRAM
            // 
            this.txtRAM.AutoSize = true;
            this.txtRAM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRAM.Location = new System.Drawing.Point(7, 502);
            this.txtRAM.Name = "txtRAM";
            this.txtRAM.Size = new System.Drawing.Size(49, 22);
            this.txtRAM.TabIndex = 4;
            this.txtRAM.Text = "RAM";
            // 
            // txtInternalStorage
            // 
            this.txtInternalStorage.AutoSize = true;
            this.txtInternalStorage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInternalStorage.Location = new System.Drawing.Point(-5, 547);
            this.txtInternalStorage.Name = "txtInternalStorage";
            this.txtInternalStorage.Size = new System.Drawing.Size(132, 22);
            this.txtInternalStorage.TabIndex = 5;
            this.txtInternalStorage.Text = "InternalStorage";
            // 
            // txtExpandableMemory
            // 
            this.txtExpandableMemory.AutoSize = true;
            this.txtExpandableMemory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExpandableMemory.Location = new System.Drawing.Point(-5, 610);
            this.txtExpandableMemory.Name = "txtExpandableMemory";
            this.txtExpandableMemory.Size = new System.Drawing.Size(168, 22);
            this.txtExpandableMemory.TabIndex = 6;
            this.txtExpandableMemory.Text = "ExpandableMemory";
            // 
            // txtDisplay
            // 
            this.txtDisplay.AutoSize = true;
            this.txtDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDisplay.Location = new System.Drawing.Point(369, 394);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.Size = new System.Drawing.Size(69, 22);
            this.txtDisplay.TabIndex = 7;
            this.txtDisplay.Text = "Display";
            // 
            // txtRearCamera
            // 
            this.txtRearCamera.AutoSize = true;
            this.txtRearCamera.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRearCamera.Location = new System.Drawing.Point(368, 444);
            this.txtRearCamera.Name = "txtRearCamera";
            this.txtRearCamera.Size = new System.Drawing.Size(112, 22);
            this.txtRearCamera.TabIndex = 8;
            this.txtRearCamera.Text = "RearCamera";
            // 
            // txtFrontCamera
            // 
            this.txtFrontCamera.AutoSize = true;
            this.txtFrontCamera.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFrontCamera.Location = new System.Drawing.Point(365, 490);
            this.txtFrontCamera.Name = "txtFrontCamera";
            this.txtFrontCamera.Size = new System.Drawing.Size(115, 22);
            this.txtFrontCamera.TabIndex = 9;
            this.txtFrontCamera.Text = "FrontCamera";
            // 
            // txtCn
            // 
            this.txtCn.BackColor = System.Drawing.Color.White;
            this.txtCn.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCn.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtCn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCn.LineColor = System.Drawing.Color.Gainsboro;
            this.txtCn.Location = new System.Drawing.Point(159, 385);
            this.txtCn.Name = "txtCn";
            this.txtCn.PasswordChar = '\0';
            this.txtCn.SelectedText = "";
            this.txtCn.Size = new System.Drawing.Size(160, 34);
            this.txtCn.TabIndex = 10;
            // 
            // txtModelName
            // 
            this.txtModelName.BackColor = System.Drawing.Color.White;
            this.txtModelName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtModelName.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtModelName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtModelName.LineColor = System.Drawing.Color.Gainsboro;
            this.txtModelName.Location = new System.Drawing.Point(159, 435);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.PasswordChar = '\0';
            this.txtModelName.SelectedText = "";
            this.txtModelName.Size = new System.Drawing.Size(160, 34);
            this.txtModelName.TabIndex = 11;
            // 
            // txtRM
            // 
            this.txtRM.BackColor = System.Drawing.Color.White;
            this.txtRM.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRM.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtRM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRM.LineColor = System.Drawing.Color.Gainsboro;
            this.txtRM.Location = new System.Drawing.Point(159, 490);
            this.txtRM.Name = "txtRM";
            this.txtRM.PasswordChar = '\0';
            this.txtRM.SelectedText = "";
            this.txtRM.Size = new System.Drawing.Size(160, 34);
            this.txtRM.TabIndex = 12;
            // 
            // txtIS
            // 
            this.txtIS.BackColor = System.Drawing.Color.White;
            this.txtIS.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIS.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtIS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIS.LineColor = System.Drawing.Color.Gainsboro;
            this.txtIS.Location = new System.Drawing.Point(159, 544);
            this.txtIS.Name = "txtIS";
            this.txtIS.PasswordChar = '\0';
            this.txtIS.SelectedText = "";
            this.txtIS.Size = new System.Drawing.Size(160, 34);
            this.txtIS.TabIndex = 13;
            // 
            // txtEM
            // 
            this.txtEM.BackColor = System.Drawing.Color.White;
            this.txtEM.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEM.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtEM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEM.LineColor = System.Drawing.Color.Gainsboro;
            this.txtEM.Location = new System.Drawing.Point(159, 598);
            this.txtEM.Name = "txtEM";
            this.txtEM.PasswordChar = '\0';
            this.txtEM.SelectedText = "";
            this.txtEM.Size = new System.Drawing.Size(160, 34);
            this.txtEM.TabIndex = 14;
            // 
            // txtDy
            // 
            this.txtDy.BackColor = System.Drawing.Color.White;
            this.txtDy.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDy.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtDy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDy.LineColor = System.Drawing.Color.Gainsboro;
            this.txtDy.Location = new System.Drawing.Point(503, 385);
            this.txtDy.Name = "txtDy";
            this.txtDy.PasswordChar = '\0';
            this.txtDy.SelectedText = "";
            this.txtDy.Size = new System.Drawing.Size(160, 34);
            this.txtDy.TabIndex = 15;
            // 
            // txtRC
            // 
            this.txtRC.BackColor = System.Drawing.Color.White;
            this.txtRC.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRC.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtRC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRC.LineColor = System.Drawing.Color.Gainsboro;
            this.txtRC.Location = new System.Drawing.Point(503, 435);
            this.txtRC.Name = "txtRC";
            this.txtRC.PasswordChar = '\0';
            this.txtRC.SelectedText = "";
            this.txtRC.Size = new System.Drawing.Size(160, 34);
            this.txtRC.TabIndex = 16;
            // 
            // txtFC
            // 
            this.txtFC.BackColor = System.Drawing.Color.White;
            this.txtFC.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFC.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtFC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFC.LineColor = System.Drawing.Color.Gainsboro;
            this.txtFC.Location = new System.Drawing.Point(503, 490);
            this.txtFC.Name = "txtFC";
            this.txtFC.PasswordChar = '\0';
            this.txtFC.SelectedText = "";
            this.txtFC.Size = new System.Drawing.Size(160, 34);
            this.txtFC.TabIndex = 17;
            // 
            // txtST
            // 
            this.txtST.BackColor = System.Drawing.Color.White;
            this.txtST.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtST.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtST.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtST.LineColor = System.Drawing.Color.Gainsboro;
            this.txtST.Location = new System.Drawing.Point(503, 544);
            this.txtST.Name = "txtST";
            this.txtST.PasswordChar = '\0';
            this.txtST.SelectedText = "";
            this.txtST.Size = new System.Drawing.Size(160, 34);
            this.txtST.TabIndex = 19;
            // 
            // txtFS
            // 
            this.txtFS.BackColor = System.Drawing.Color.White;
            this.txtFS.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFS.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtFS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFS.LineColor = System.Drawing.Color.Gainsboro;
            this.txtFS.Location = new System.Drawing.Point(503, 598);
            this.txtFS.Name = "txtFS";
            this.txtFS.PasswordChar = '\0';
            this.txtFS.SelectedText = "";
            this.txtFS.Size = new System.Drawing.Size(160, 34);
            this.txtFS.TabIndex = 20;
            // 
            // txtFingerprintSensor
            // 
            this.txtFingerprintSensor.AutoSize = true;
            this.txtFingerprintSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFingerprintSensor.Location = new System.Drawing.Point(344, 601);
            this.txtFingerprintSensor.Name = "txtFingerprintSensor";
            this.txtFingerprintSensor.Size = new System.Drawing.Size(153, 22);
            this.txtFingerprintSensor.TabIndex = 21;
            this.txtFingerprintSensor.Text = "FingerprintSensor";
            // 
            // txtSimType
            // 
            this.txtSimType.AutoSize = true;
            this.txtSimType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSimType.Location = new System.Drawing.Point(368, 547);
            this.txtSimType.Name = "txtSimType";
            this.txtSimType.Size = new System.Drawing.Size(81, 22);
            this.txtSimType.TabIndex = 22;
            this.txtSimType.Text = "SimType";
            // 
            // txtType
            // 
            this.txtType.AutoSize = true;
            this.txtType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtType.Location = new System.Drawing.Point(695, 385);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(117, 22);
            this.txtType.TabIndex = 23;
            this.txtType.Text = "NetworkType";
            // 
            // txtPrice
            // 
            this.txtPrice.AutoSize = true;
            this.txtPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrice.Location = new System.Drawing.Point(720, 435);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(56, 22);
            this.txtPrice.TabIndex = 24;
            this.txtPrice.Text = "Price";
            // 
            // txtPP
            // 
            this.txtPP.BackColor = System.Drawing.Color.White;
            this.txtPP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPP.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtPP.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPP.LineColor = System.Drawing.Color.Gainsboro;
            this.txtPP.Location = new System.Drawing.Point(835, 435);
            this.txtPP.Name = "txtPP";
            this.txtPP.PasswordChar = '\0';
            this.txtPP.SelectedText = "";
            this.txtPP.Size = new System.Drawing.Size(160, 34);
            this.txtPP.TabIndex = 25;
            // 
            // txtN
            // 
            this.txtN.BackColor = System.Drawing.Color.White;
            this.txtN.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtN.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtN.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtN.LineColor = System.Drawing.Color.Gainsboro;
            this.txtN.Location = new System.Drawing.Point(835, 376);
            this.txtN.Name = "txtN";
            this.txtN.PasswordChar = '\0';
            this.txtN.SelectedText = "";
            this.txtN.Size = new System.Drawing.Size(160, 34);
            this.txtN.TabIndex = 26;
            // 
            // Frmstock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 647);
            this.Controls.Add(this.txtN);
            this.Controls.Add(this.txtPP);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.txtSimType);
            this.Controls.Add(this.txtFingerprintSensor);
            this.Controls.Add(this.txtFS);
            this.Controls.Add(this.txtST);
            this.Controls.Add(this.txtFC);
            this.Controls.Add(this.txtRC);
            this.Controls.Add(this.txtDy);
            this.Controls.Add(this.txtEM);
            this.Controls.Add(this.txtIS);
            this.Controls.Add(this.txtRM);
            this.Controls.Add(this.txtModelName);
            this.Controls.Add(this.txtCn);
            this.Controls.Add(this.txtFrontCamera);
            this.Controls.Add(this.txtRearCamera);
            this.Controls.Add(this.txtDisplay);
            this.Controls.Add(this.txtExpandableMemory);
            this.Controls.Add(this.txtInternalStorage);
            this.Controls.Add(this.txtRAM);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtCompany);
            this.Controls.Add(this.gunaDataGridView1);
            this.Controls.Add(this.btnshowData);
            this.Name = "Frmstock";
            this.Text = "Frmstock";
            ((System.ComponentModel.ISupportInitialize)(this.gunaDataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI.WinForms.GunaButton btnshowData;
        private Guna.UI.WinForms.GunaDataGridView gunaDataGridView1;
        private Guna.UI.WinForms.GunaLabel txtCompany;
        private Guna.UI.WinForms.GunaLabel label2;
        private Guna.UI.WinForms.GunaLabel txtRAM;
        private Guna.UI.WinForms.GunaLabel txtInternalStorage;
        private Guna.UI.WinForms.GunaLabel txtExpandableMemory;
        private Guna.UI.WinForms.GunaLabel txtDisplay;
        private Guna.UI.WinForms.GunaLabel txtRearCamera;
        private Guna.UI.WinForms.GunaLabel txtFrontCamera;
        private Guna.UI.WinForms.GunaLineTextBox txtCn;
        private Guna.UI.WinForms.GunaLineTextBox txtModelName;
        private Guna.UI.WinForms.GunaLineTextBox txtRM;
        private Guna.UI.WinForms.GunaLineTextBox txtIS;
        private Guna.UI.WinForms.GunaLineTextBox txtEM;
        private Guna.UI.WinForms.GunaLineTextBox txtDy;
        private Guna.UI.WinForms.GunaLineTextBox txtRC;
        private Guna.UI.WinForms.GunaLineTextBox txtFC;
        private Guna.UI.WinForms.GunaLineTextBox txtST;
        private Guna.UI.WinForms.GunaLineTextBox txtFS;
        private Guna.UI.WinForms.GunaLabel txtFingerprintSensor;
        private Guna.UI.WinForms.GunaLabel txtSimType;
        private Guna.UI.WinForms.GunaLabel txtType;
        private Guna.UI.WinForms.GunaLabel txtPrice;
        private Guna.UI.WinForms.GunaLineTextBox txtPP;
        private Guna.UI.WinForms.GunaLineTextBox txtN;
    }
}