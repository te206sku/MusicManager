namespace ProjectMusicManager
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnMusicGroup = new System.Windows.Forms.Button();
            this.btnGroupMembership = new System.Windows.Forms.Button();
            this.btnPerformer = new System.Windows.Forms.Button();
            this.btnTour = new System.Windows.Forms.Button();
            this.btnRole = new System.Windows.Forms.Button();
            this.btnCity = new System.Windows.Forms.Button();
            this.btnTourStop = new System.Windows.Forms.Button();
            this.btnTourSong = new System.Windows.Forms.Button();
            this.btnSong = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnReportsFinal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMusicGroup
            // 
            this.btnMusicGroup.Location = new System.Drawing.Point(626, 33);
            this.btnMusicGroup.Name = "btnMusicGroup";
            this.btnMusicGroup.Size = new System.Drawing.Size(162, 70);
            this.btnMusicGroup.TabIndex = 0;
            this.btnMusicGroup.Text = "Группы";
            this.btnMusicGroup.UseVisualStyleBackColor = true;
            this.btnMusicGroup.Click += new System.EventHandler(this.btnMusicGroup_Click);
            // 
            // btnGroupMembership
            // 
            this.btnGroupMembership.Location = new System.Drawing.Point(626, 185);
            this.btnGroupMembership.Name = "btnGroupMembership";
            this.btnGroupMembership.Size = new System.Drawing.Size(162, 70);
            this.btnGroupMembership.TabIndex = 1;
            this.btnGroupMembership.Text = "Состав группы";
            this.btnGroupMembership.UseVisualStyleBackColor = true;
            this.btnGroupMembership.Click += new System.EventHandler(this.btnGroupMembership_Click);
            // 
            // btnPerformer
            // 
            this.btnPerformer.Location = new System.Drawing.Point(626, 109);
            this.btnPerformer.Name = "btnPerformer";
            this.btnPerformer.Size = new System.Drawing.Size(162, 70);
            this.btnPerformer.TabIndex = 2;
            this.btnPerformer.Text = "Исполнители";
            this.btnPerformer.UseVisualStyleBackColor = true;
            this.btnPerformer.Click += new System.EventHandler(this.btnPerformer_Click);
            // 
            // btnTour
            // 
            this.btnTour.Location = new System.Drawing.Point(64, 121);
            this.btnTour.Name = "btnTour";
            this.btnTour.Size = new System.Drawing.Size(162, 70);
            this.btnTour.TabIndex = 3;
            this.btnTour.Text = "Гастроли";
            this.btnTour.UseVisualStyleBackColor = true;
            this.btnTour.Click += new System.EventHandler(this.btnTour_Click);
            // 
            // btnRole
            // 
            this.btnRole.Location = new System.Drawing.Point(626, 261);
            this.btnRole.Name = "btnRole";
            this.btnRole.Size = new System.Drawing.Size(162, 70);
            this.btnRole.TabIndex = 4;
            this.btnRole.Text = "Амплуа";
            this.btnRole.UseVisualStyleBackColor = true;
            this.btnRole.Click += new System.EventHandler(this.btnRole_Click);
            // 
            // btnCity
            // 
            this.btnCity.Location = new System.Drawing.Point(64, 33);
            this.btnCity.Name = "btnCity";
            this.btnCity.Size = new System.Drawing.Size(162, 70);
            this.btnCity.TabIndex = 5;
            this.btnCity.Text = "Города";
            this.btnCity.UseVisualStyleBackColor = true;
            this.btnCity.Click += new System.EventHandler(this.btnCity_Click);
            // 
            // btnTourStop
            // 
            this.btnTourStop.Location = new System.Drawing.Point(311, 185);
            this.btnTourStop.Name = "btnTourStop";
            this.btnTourStop.Size = new System.Drawing.Size(162, 70);
            this.btnTourStop.TabIndex = 6;
            this.btnTourStop.Text = "Выступления";
            this.btnTourStop.UseVisualStyleBackColor = true;
            this.btnTourStop.Click += new System.EventHandler(this.btnTourStop_Click);
            // 
            // btnTourSong
            // 
            this.btnTourSong.Location = new System.Drawing.Point(311, 109);
            this.btnTourSong.Name = "btnTourSong";
            this.btnTourSong.Size = new System.Drawing.Size(162, 70);
            this.btnTourSong.TabIndex = 7;
            this.btnTourSong.Text = "Песни тура";
            this.btnTourSong.UseVisualStyleBackColor = true;
            this.btnTourSong.Click += new System.EventHandler(this.btnTourSong_Click);
            // 
            // btnSong
            // 
            this.btnSong.Location = new System.Drawing.Point(311, 33);
            this.btnSong.Name = "btnSong";
            this.btnSong.Size = new System.Drawing.Size(162, 70);
            this.btnSong.TabIndex = 8;
            this.btnSong.Text = "Песни";
            this.btnSong.UseVisualStyleBackColor = true;
            this.btnSong.Click += new System.EventHandler(this.btnSong_Click);
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(626, 337);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(162, 70);
            this.btnReports.TabIndex = 9;
            this.btnReports.Text = "Запросы";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnReportsFinal
            // 
            this.btnReportsFinal.Location = new System.Drawing.Point(458, 337);
            this.btnReportsFinal.Name = "btnReportsFinal";
            this.btnReportsFinal.Size = new System.Drawing.Size(162, 70);
            this.btnReportsFinal.TabIndex = 10;
            this.btnReportsFinal.Text = "Отчёты";
            this.btnReportsFinal.UseVisualStyleBackColor = true;
            this.btnReportsFinal.Click += new System.EventHandler(this.btnReportsFinal_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReportsFinal);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnSong);
            this.Controls.Add(this.btnTourSong);
            this.Controls.Add(this.btnTourStop);
            this.Controls.Add(this.btnCity);
            this.Controls.Add(this.btnRole);
            this.Controls.Add(this.btnTour);
            this.Controls.Add(this.btnPerformer);
            this.Controls.Add(this.btnGroupMembership);
            this.Controls.Add(this.btnMusicGroup);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMusicGroup;
        private System.Windows.Forms.Button btnGroupMembership;
        private System.Windows.Forms.Button btnPerformer;
        private System.Windows.Forms.Button btnTour;
        private System.Windows.Forms.Button btnRole;
        private System.Windows.Forms.Button btnCity;
        private System.Windows.Forms.Button btnTourStop;
        private System.Windows.Forms.Button btnTourSong;
        private System.Windows.Forms.Button btnSong;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnReportsFinal;
    }
}

