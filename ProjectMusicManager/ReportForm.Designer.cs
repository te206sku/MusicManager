namespace ProjectMusicManager
{
    partial class ReportForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnTourReport = new System.Windows.Forms.Button();
            this.btnGroupReport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Группа";
            // 
            // cmbGroup
            // 
            this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup.FormattingEnabled = true;
            this.cmbGroup.Location = new System.Drawing.Point(60, 32);
            this.cmbGroup.Name = "cmbGroup";
            this.cmbGroup.Size = new System.Drawing.Size(121, 21);
            this.cmbGroup.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 75);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(472, 363);
            this.dataGridView1.TabIndex = 2;
            // 
            // btnTourReport
            // 
            this.btnTourReport.Location = new System.Drawing.Point(505, 383);
            this.btnTourReport.Name = "btnTourReport";
            this.btnTourReport.Size = new System.Drawing.Size(207, 55);
            this.btnTourReport.TabIndex = 3;
            this.btnTourReport.Text = "Последняя гастрольная поездка";
            this.btnTourReport.UseVisualStyleBackColor = true;
            this.btnTourReport.Click += new System.EventHandler(this.btnTourReport_Click);
            // 
            // btnGroupReport
            // 
            this.btnGroupReport.Location = new System.Drawing.Point(505, 322);
            this.btnGroupReport.Name = "btnGroupReport";
            this.btnGroupReport.Size = new System.Drawing.Size(207, 55);
            this.btnGroupReport.TabIndex = 4;
            this.btnGroupReport.Text = "Состав групп и репертуар";
            this.btnGroupReport.UseVisualStyleBackColor = true;
            this.btnGroupReport.Click += new System.EventHandler(this.btnGroupReport_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(714, 450);
            this.Controls.Add(this.btnGroupReport);
            this.Controls.Add(this.btnTourReport);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cmbGroup);
            this.Controls.Add(this.label1);
            this.Name = "ReportForm";
            this.Text = "ReportForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnTourReport;
        private System.Windows.Forms.Button btnGroupReport;
    }
}