using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.Office.Interop.Word;
using ProjectMusicManager.Domains;

namespace ProjectMusicManager
{
    public partial class MainForm : Form
    {
        private string _connectionString = "";
        private DatabaseManager _databaseManager;

        private void ReadConnectionString()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["MusicManagerString"]
                .ConnectionString;
        }

        public MainForm()
        {
            InitializeComponent();
            ReadConnectionString();
            _databaseManager = new DatabaseManager(_connectionString);
        }

        private void btnMusicGroup_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.MusicGroup);

            form.ShowDialog();
        }

        private void btnRole_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.Role);

            form.ShowDialog();
        }

        private void btnPerformer_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.Performer);

            form.ShowDialog();
        }

        private void btnGroupMembership_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.GroupMembership);

            form.ShowDialog();
        }

        private void btnSong_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.Song);

            form.ShowDialog();
        }

        private void btnTour_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.Tour);

            form.ShowDialog();
        }

        private void btnCity_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.City);

            form.ShowDialog();
        }

        private void btnTourStop_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.TourStop);

            form.ShowDialog();
        }

        private void btnTourSong_Click(object sender, EventArgs e)
        {
            var form = new FormDictionaryUniversal(
                _databaseManager,
                Constants.Tables.TourSong);

            form.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var form = new ReportsForm();
            form.ShowDialog();
        }

        private void btnReportsFinal_Click(object sender, EventArgs e)
        {
            var form = new ReportForm();
            form.ShowDialog();
        }

        private void btnExportAfisha_Click(object sender, EventArgs e)
        {
            try
            {
                var wordApp = new Microsoft.Office.Interop.Word.Application();
                wordApp.Visible = true;
                var doc = wordApp.Documents.Add();

                var header = doc.Paragraphs.Add();
                header.Range.Text = "Афиша музыкального события";
                header.Range.Font.Size = 22;
                header.Range.Font.Bold = 1;
                header.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                header.Range.InsertParagraphAfter();

                var groups = _databaseManager.GetMusicGroupsForAfisha();

                if (groups.Count > 0)
                {
                    var table = doc.Tables.Add(doc.Paragraphs.Add().Range, groups.Count + 1, 4);
                    table.Borders.Enable = 1;

                    table.Cell(1, 1).Range.Text = "Группа";
                    table.Cell(1, 2).Range.Text = "Исполнитель";
                    table.Cell(1, 3).Range.Text = "Песня";
                    table.Cell(1, 4).Range.Text = "Год";

                    table.Rows[1].Range.Font.Bold = 1;
                    table.Rows[1].Range.Font.Size = 12;
                    table.Rows[1].Shading.BackgroundPatternColor = Microsoft.Office.Interop.Word.WdColor.wdColorGray25;

                    for (int i = 0; i < groups.Count; i++)
                    {
                        var g = groups[i];
                        table.Cell(i + 2, 1).Range.Text = g.GroupName;
                        table.Cell(i + 2, 2).Range.Text = g.PerformerName;
                        table.Cell(i + 2, 3).Range.Text = g.SongTitle;
                        table.Cell(i + 2, 4).Range.Text = g.CreationYear.ToString();
                    }
                }

                doc.Activate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании афиши: " + ex.Message);
            }
        }
    }
}
