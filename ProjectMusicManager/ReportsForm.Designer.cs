namespace ProjectMusicManager
{
    partial class ReportsForm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnSongInfo = new System.Windows.Forms.Button();
            this.btnTopGroupRepertoire = new System.Windows.Forms.Button();
            this.btnLastConcertPrice = new System.Windows.Forms.Button();
            this.btnGroupMembers = new System.Windows.Forms.Button();
            this.btnTourInfo = new System.Windows.Forms.Button();
            this.btnAnniversaryGroups = new System.Windows.Forms.Button();
            this.btnYoungestVocalist = new System.Windows.Forms.Button();
            this.btnGroupsUnder20 = new System.Windows.Forms.Button();
            this.labelSong = new System.Windows.Forms.Label();
            this.cmbSong = new System.Windows.Forms.ComboBox();
            this.labelGroup = new System.Windows.Forms.Label();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 68);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(448, 351);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnSongInfo
            // 
            this.btnSongInfo.Location = new System.Drawing.Point(490, 12);
            this.btnSongInfo.Name = "btnSongInfo";
            this.btnSongInfo.Size = new System.Drawing.Size(189, 59);
            this.btnSongInfo.TabIndex = 1;
            this.btnSongInfo.Text = "Информация о песне";
            this.btnSongInfo.UseVisualStyleBackColor = true;
            this.btnSongInfo.Click += new System.EventHandler(this.btnSongInfo_Click);
            // 
            // btnTopGroupRepertoire
            // 
            this.btnTopGroupRepertoire.Location = new System.Drawing.Point(706, 12);
            this.btnTopGroupRepertoire.Name = "btnTopGroupRepertoire";
            this.btnTopGroupRepertoire.Size = new System.Drawing.Size(189, 59);
            this.btnTopGroupRepertoire.TabIndex = 2;
            this.btnTopGroupRepertoire.Text = "Репертуар популярной группы";
            this.btnTopGroupRepertoire.UseVisualStyleBackColor = true;
            this.btnTopGroupRepertoire.Click += new System.EventHandler(this.btnTopGroupRepertoire_Click);
            // 
            // btnLastConcertPrice
            // 
            this.btnLastConcertPrice.Location = new System.Drawing.Point(490, 77);
            this.btnLastConcertPrice.Name = "btnLastConcertPrice";
            this.btnLastConcertPrice.Size = new System.Drawing.Size(189, 59);
            this.btnLastConcertPrice.TabIndex = 3;
            this.btnLastConcertPrice.Text = "Цена билета на последний концерт";
            this.btnLastConcertPrice.UseVisualStyleBackColor = true;
            this.btnLastConcertPrice.Click += new System.EventHandler(this.btnLastConcertPrice_Click);
            // 
            // btnGroupMembers
            // 
            this.btnGroupMembers.Location = new System.Drawing.Point(706, 77);
            this.btnGroupMembers.Name = "btnGroupMembers";
            this.btnGroupMembers.Size = new System.Drawing.Size(189, 59);
            this.btnGroupMembers.TabIndex = 4;
            this.btnGroupMembers.Text = "Состав группы";
            this.btnGroupMembers.UseVisualStyleBackColor = true;
            this.btnGroupMembers.Click += new System.EventHandler(this.btnGroupMembers_Click);
            // 
            // btnTourInfo
            // 
            this.btnTourInfo.Location = new System.Drawing.Point(490, 142);
            this.btnTourInfo.Name = "btnTourInfo";
            this.btnTourInfo.Size = new System.Drawing.Size(189, 59);
            this.btnTourInfo.TabIndex = 5;
            this.btnTourInfo.Text = "Гастроли группы";
            this.btnTourInfo.UseVisualStyleBackColor = true;
            this.btnTourInfo.Click += new System.EventHandler(this.btnTourInfo_Click);
            // 
            // btnAnniversaryGroups
            // 
            this.btnAnniversaryGroups.Location = new System.Drawing.Point(706, 142);
            this.btnAnniversaryGroups.Name = "btnAnniversaryGroups";
            this.btnAnniversaryGroups.Size = new System.Drawing.Size(189, 59);
            this.btnAnniversaryGroups.TabIndex = 6;
            this.btnAnniversaryGroups.Text = "Юбиляры года";
            this.btnAnniversaryGroups.UseVisualStyleBackColor = true;
            this.btnAnniversaryGroups.Click += new System.EventHandler(this.btnAnniversaryGroups_Click);
            // 
            // btnYoungestVocalist
            // 
            this.btnYoungestVocalist.Location = new System.Drawing.Point(490, 207);
            this.btnYoungestVocalist.Name = "btnYoungestVocalist";
            this.btnYoungestVocalist.Size = new System.Drawing.Size(189, 59);
            this.btnYoungestVocalist.TabIndex = 7;
            this.btnYoungestVocalist.Text = "Самый молодой вокалист";
            this.btnYoungestVocalist.UseVisualStyleBackColor = true;
            this.btnYoungestVocalist.Click += new System.EventHandler(this.btnYoungestVocalist_Click);
            // 
            // btnGroupsUnder20
            // 
            this.btnGroupsUnder20.Location = new System.Drawing.Point(706, 207);
            this.btnGroupsUnder20.Name = "btnGroupsUnder20";
            this.btnGroupsUnder20.Size = new System.Drawing.Size(189, 59);
            this.btnGroupsUnder20.TabIndex = 8;
            this.btnGroupsUnder20.Text = "Группы со средним возрастом до 20";
            this.btnGroupsUnder20.UseVisualStyleBackColor = true;
            this.btnGroupsUnder20.Click += new System.EventHandler(this.btnGroupsUnder20_Click);
            // 
            // labelSong
            // 
            this.labelSong.AutoSize = true;
            this.labelSong.Location = new System.Drawing.Point(12, 8);
            this.labelSong.Name = "labelSong";
            this.labelSong.Size = new System.Drawing.Size(39, 13);
            this.labelSong.TabIndex = 9;
            this.labelSong.Text = "Песня";
            // 
            // cmbSong
            // 
            this.cmbSong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSong.FormattingEnabled = true;
            this.cmbSong.Location = new System.Drawing.Point(70, 8);
            this.cmbSong.Name = "cmbSong";
            this.cmbSong.Size = new System.Drawing.Size(121, 21);
            this.cmbSong.TabIndex = 10;
            // 
            // labelGroup
            // 
            this.labelGroup.AutoSize = true;
            this.labelGroup.Location = new System.Drawing.Point(9, 35);
            this.labelGroup.Name = "labelGroup";
            this.labelGroup.Size = new System.Drawing.Size(42, 13);
            this.labelGroup.TabIndex = 11;
            this.labelGroup.Text = "Группа";
            // 
            // cmbGroup
            // 
            this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup.FormattingEnabled = true;
            this.cmbGroup.Location = new System.Drawing.Point(70, 35);
            this.cmbGroup.Name = "cmbGroup";
            this.cmbGroup.Size = new System.Drawing.Size(121, 21);
            this.cmbGroup.TabIndex = 12;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(898, 483);
            this.Controls.Add(this.cmbGroup);
            this.Controls.Add(this.labelGroup);
            this.Controls.Add(this.cmbSong);
            this.Controls.Add(this.labelSong);
            this.Controls.Add(this.btnGroupsUnder20);
            this.Controls.Add(this.btnYoungestVocalist);
            this.Controls.Add(this.btnAnniversaryGroups);
            this.Controls.Add(this.btnTourInfo);
            this.Controls.Add(this.btnGroupMembers);
            this.Controls.Add(this.btnLastConcertPrice);
            this.Controls.Add(this.btnTopGroupRepertoire);
            this.Controls.Add(this.btnSongInfo);
            this.Controls.Add(this.dataGridView1);
            this.Name = "ReportsForm";
            this.Text = "ReportsForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnSongInfo;
        private System.Windows.Forms.Button btnTopGroupRepertoire;
        private System.Windows.Forms.Button btnLastConcertPrice;
        private System.Windows.Forms.Button btnGroupMembers;
        private System.Windows.Forms.Button btnTourInfo;
        private System.Windows.Forms.Button btnAnniversaryGroups;
        private System.Windows.Forms.Button btnYoungestVocalist;
        private System.Windows.Forms.Button btnGroupsUnder20;
        private System.Windows.Forms.Label labelSong;
        private System.Windows.Forms.ComboBox cmbSong;
        private System.Windows.Forms.Label labelGroup;
        private System.Windows.Forms.ComboBox cmbGroup;
    }
}