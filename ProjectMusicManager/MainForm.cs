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
    }
}
