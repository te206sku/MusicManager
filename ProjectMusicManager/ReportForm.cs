using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectMusicManager
{
    public partial class ReportForm : Form
    {
        private string _connectionString = "";

        public ReportForm()
        {
            InitializeComponent();
            ReadConnectionString();
            LoadGroups();
        }

        private void ReadConnectionString()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["MusicManagerString"]
                .ConnectionString;
        }

        private void LoadGroups()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(
                        "SELECT MusicGroupId, Name FROM MusicGroup ORDER BY Name",
                        connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cmbGroup.DataSource = table;
                    cmbGroup.DisplayMember = "Name";
                    cmbGroup.ValueMember = "MusicGroupId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void LoadQuery(string query)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                    DataVisualHelper.DataGridViewReadOnly(dataGridView1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnGroupReport_Click(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedValue == null) return;

            string query = $@"
SELECT
    mg.Name AS [Группа],
    p.Lastname AS [Фамилия],
    p.Firstname AS [Имя],
    r.Name AS [Амплуа],
    s.Title AS [Песня],
    s.Composer AS [Композитор],
    s.TextAuthor AS [Автор текста]
FROM MusicGroup mg
LEFT JOIN GroupMembership gm ON mg.MusicGroupId = gm.MusicGroupId
LEFT JOIN Performer p ON gm.PerformerId = p.PerformerId
LEFT JOIN Role r ON p.RoleId = r.RoleId
LEFT JOIN Song s ON mg.MusicGroupId = s.MusicGroupId
WHERE mg.MusicGroupId = {cmbGroup.SelectedValue}
  AND gm.LeaveDate > GETDATE()
ORDER BY p.Lastname, s.Title";

            LoadQuery(query);
        }

        private void btnTourReport_Click(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedValue == null) return;

            string query = $@"
SELECT
    mg.Name AS [Группа],
    t.ProgramName AS [Гастрольная программа],
    c.Name AS [Город],
    ts.StartDate AS [Дата начала],
    ts.EndDate AS [Дата окончания],
    ts.AverageTicketPrice AS [Средняя цена билета],
    ts.SoldTicketsCount AS [Продано билетов],
    (ts.AverageTicketPrice * ts.SoldTicketsCount) AS [Выручка],
    s.Title AS [Песня],
    s.Composer AS [Композитор],
    s.TextAuthor AS [Автор текста]
FROM MusicGroup mg
INNER JOIN Tour t ON mg.MusicGroupId = t.MusicGroupId
INNER JOIN TourStop ts ON t.TourId = ts.TourId
INNER JOIN City c ON ts.CityId = c.CityId
LEFT JOIN TourSong tsg ON t.TourId = tsg.TourId
LEFT JOIN Song s ON tsg.SongId = s.SongId
WHERE mg.MusicGroupId = {cmbGroup.SelectedValue}
ORDER BY ts.StartDate, c.Name, s.Title";

            LoadQuery(query);
        }
    }
}