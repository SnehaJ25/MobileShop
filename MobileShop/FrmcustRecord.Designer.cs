namespace MobileShop
{
    partial class FrmcustRecord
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmcustRecord));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBoxCR = new System.Windows.Forms.PictureBox();
            this.txtSearch = new Guna.UI.WinForms.GunaLabel();
            this.txtSearchBy = new Guna.UI.WinForms.GunaComboBox();
            this.btnSearch = new Guna.UI.WinForms.GunaImageButton();
            this.DataGridView1CR = new Guna.UI.WinForms.GunaDataGridView();
            this.txtCMsearch = new Guna.UI.WinForms.GunaLineTextBox();
            this.txtCM = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1CR)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(110, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(217, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Customer Record";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBoxCR
            // 
            this.pictureBoxCR.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxCR.Image")));
            this.pictureBoxCR.Location = new System.Drawing.Point(47, 12);
            this.pictureBoxCR.Name = "pictureBoxCR";
            this.pictureBoxCR.Size = new System.Drawing.Size(57, 50);
            this.pictureBoxCR.TabIndex = 2;
            this.pictureBoxCR.TabStop = false;
            // 
            // txtSearch
            // 
            this.txtSearch.AutoSize = true;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(352, 90);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(113, 26);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.Text = "Search By";
            // 
            // txtSearchBy
            // 
            this.txtSearchBy.BackColor = System.Drawing.Color.Transparent;
            this.txtSearchBy.BaseColor = System.Drawing.Color.White;
            this.txtSearchBy.BorderColor = System.Drawing.Color.Silver;
            this.txtSearchBy.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.txtSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtSearchBy.FocusedColor = System.Drawing.Color.Empty;
            this.txtSearchBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchBy.ForeColor = System.Drawing.Color.Black;
            this.txtSearchBy.FormattingEnabled = true;
            this.txtSearchBy.Items.AddRange(new object[] {
            "Name",
            "Mobile No"});
            this.txtSearchBy.Location = new System.Drawing.Point(311, 132);
            this.txtSearchBy.Name = "txtSearchBy";
            this.txtSearchBy.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtSearchBy.OnHoverItemForeColor = System.Drawing.Color.White;
            this.txtSearchBy.Size = new System.Drawing.Size(244, 35);
            this.txtSearchBy.TabIndex = 4;
            this.txtSearchBy.SelectedIndexChanged += new System.EventHandler(this.txtSearchBy_SelectedIndexChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnSearch.Image")));
            this.btnSearch.ImageSize = new System.Drawing.Size(40, 40);
            this.btnSearch.Location = new System.Drawing.Point(561, 191);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.OnHoverImage = null;
            this.btnSearch.OnHoverImageOffset = new System.Drawing.Point(0, 0);
            this.btnSearch.Size = new System.Drawing.Size(64, 64);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // DataGridView1CR
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.DataGridView1CR.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DataGridView1CR.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DataGridView1CR.BackgroundColor = System.Drawing.Color.White;
            this.DataGridView1CR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DataGridView1CR.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DataGridView1CR.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGridView1CR.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DataGridView1CR.ColumnHeadersHeight = 4;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DataGridView1CR.DefaultCellStyle = dataGridViewCellStyle3;
            this.DataGridView1CR.EnableHeadersVisualStyles = false;
            this.DataGridView1CR.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView1CR.Location = new System.Drawing.Point(-1, 335);
            this.DataGridView1CR.Name = "DataGridView1CR";
            this.DataGridView1CR.RowHeadersVisible = false;
            this.DataGridView1CR.RowHeadersWidth = 62;
            this.DataGridView1CR.RowTemplate.Height = 28;
            this.DataGridView1CR.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DataGridView1CR.Size = new System.Drawing.Size(1114, 317);
            this.DataGridView1CR.TabIndex = 8;
            this.DataGridView1CR.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.Guna;
            this.DataGridView1CR.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView1CR.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DataGridView1CR.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DataGridView1CR.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DataGridView1CR.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DataGridView1CR.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView1CR.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView1CR.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DataGridView1CR.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DataGridView1CR.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.DataGridView1CR.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DataGridView1CR.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.DataGridView1CR.ThemeStyle.HeaderStyle.Height = 4;
            this.DataGridView1CR.ThemeStyle.ReadOnly = false;
            this.DataGridView1CR.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView1CR.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DataGridView1CR.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.DataGridView1CR.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DataGridView1CR.ThemeStyle.RowsStyle.Height = 28;
            this.DataGridView1CR.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView1CR.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DataGridView1CR.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView1CR_CellContentClick);
            // 
            // txtCMsearch
            // 
            this.txtCMsearch.BackColor = System.Drawing.Color.White;
            this.txtCMsearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCMsearch.FocusedLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtCMsearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCMsearch.LineColor = System.Drawing.Color.Gainsboro;
            this.txtCMsearch.Location = new System.Drawing.Point(311, 208);
      
            this.txtCMsearch.PasswordChar = '\0';
            this.txtCMsearch.SelectedText = "";
            this.txtCMsearch.Size = new System.Drawing.Size(233, 34);
            this.txtCMsearch.TabIndex = 9;
           
            // 
            // txtCM
            // 
            this.txtCM.AutoSize = true;
            this.txtCM.Location = new System.Drawing.Point(330, 185);
            this.txtCM.Name = "txtCM";
            this.txtCM.Size = new System.Drawing.Size(0, 20);
            this.txtCM.TabIndex = 10;
            // 
            // FrmcustRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1115, 733);
            this.Controls.Add(this.txtCM);
            this.Controls.Add(this.txtCMsearch);
            this.Controls.Add(this.DataGridView1CR);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearchBy);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.pictureBoxCR);
            this.Controls.Add(this.label1);
            this.Name = "FrmcustRecord";
            this.Text = "FrmcustRecord";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1CR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBoxCR;
        private Guna.UI.WinForms.GunaLabel txtSearch;
        private Guna.UI.WinForms.GunaComboBox txtSearchBy;
        private Guna.UI.WinForms.GunaImageButton btnSearch;
        private Guna.UI.WinForms.GunaDataGridView DataGridView1CR;
        private Guna.UI.WinForms.GunaLineTextBox txtCMsearch;
        private System.Windows.Forms.Label txtCM;
    }
}