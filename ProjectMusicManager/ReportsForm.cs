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
    public partial class ReportsForm : Form
    {
        private string _connectionString = "";

        public ReportsForm()
        {
            InitializeComponent();
            ReadConnectionString();
            LoadComboBoxes();
        }

        private void ReadConnectionString()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["MusicManagerString"]
                .ConnectionString;
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    SqlDataAdapter songAdapter = new SqlDataAdapter(
                        "SELECT SongId, Title FROM Song ORDER BY Title", connection);
                    DataTable songTable = new DataTable();
                    songAdapter.Fill(songTable);

                    cmbSong.DataSource = songTable;
                    cmbSong.DisplayMember = "Title";
                    cmbSong.ValueMember = "SongId";

                    SqlDataAdapter groupAdapter = new SqlDataAdapter(
                        "SELECT MusicGroupId, Name FROM MusicGroup ORDER BY Name", connection);
                    DataTable groupTable = new DataTable();
                    groupAdapter.Fill(groupTable);

                    cmbGroup.DataSource = groupTable;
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

        private void btnSongInfo_Click(object sender, EventArgs e)
        {
            if (cmbSong.SelectedValue == null) return;

            string query = $@"
SELECT
    s.Title AS [Название песни],
    s.Composer AS [Композитор],
    s.TextAuthor AS [Автор текста],
    s.CreationDate AS [Дата создания],
    mg.Name AS [Группа]
FROM Song s
INNER JOIN MusicGroup mg ON s.MusicGroupId = mg.MusicGroupId
WHERE s.SongId = {cmbSong.SelectedValue}";

            LoadQuery(query);
        }

        private void btnTopGroupRepertoire_Click(object sender, EventArgs e)
        {
            string query = @"
SELECT
    mg.Name AS [Группа],
    s.Title AS [Песня],
    s.Composer AS [Композитор],
    s.TextAuthor AS [Автор текста]
FROM Song s
INNER JOIN MusicGroup mg ON s.MusicGroupId = mg.MusicGroupId
WHERE mg.HitParadePlace = (
    SELECT MIN(HitParadePlace) FROM MusicGroup
)
ORDER BY s.Title";

            LoadQuery(query);
        }

        private void btnLastConcertPrice_Click(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedValue == null) return;

            string query = $@"
SELECT TOP 1
    mg.Name AS [Группа],
    c.Name AS [Город],
    ts.StartDate AS [Дата начала],
    ts.EndDate AS [Дата окончания],
    ts.AverageTicketPrice AS [Средняя цена билета]
FROM TourStop ts
INNER JOIN Tour t ON ts.TourId = t.TourId
INNER JOIN MusicGroup mg ON t.MusicGroupId = mg.MusicGroupId
INNER JOIN City c ON ts.CityId = c.CityId
WHERE mg.MusicGroupId = {cmbGroup.SelectedValue}
ORDER BY ts.EndDate DESC, ts.StartDate DESC";

            LoadQuery(query);
        }

        private void btnGroupMembers_Click(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedValue == null) return;

            string query = $@"
SELECT
    mg.Name AS [Группа],
    p.Lastname AS [Фамилия],
    p.Firstname AS [Имя],
    DATEDIFF(YEAR, p.BirthDate, GETDATE()) AS [Возраст],
    r.Name AS [Амплуа]
FROM GroupMembership gm
INNER JOIN MusicGroup mg ON gm.MusicGroupId = mg.MusicGroupId
INNER JOIN Performer p ON gm.PerformerId = p.PerformerId
INNER JOIN Role r ON p.RoleId = r.RoleId
WHERE mg.MusicGroupId = {cmbGroup.SelectedValue}
  AND gm.LeaveDate > GETDATE()
ORDER BY p.Lastname, p.Firstname";

            LoadQuery(query);
        }

        private void btnTourInfo_Click(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedValue == null) return;

            string query = $@"
SELECT
    mg.Name AS [Группа],
    t.ProgramName AS [Гастрольная программа],
    c.Name AS [Город],
    ts.StartDate AS [Дата начала],
    ts.EndDate AS [Дата окончания],
    DATEDIFF(DAY, ts.StartDate, ts.EndDate) + 1 AS [Длительность (дней)]
FROM TourStop ts
INNER JOIN Tour t ON ts.TourId = t.TourId
INNER JOIN MusicGroup mg ON t.MusicGroupId = mg.MusicGroupId
INNER JOIN City c ON ts.CityId = c.CityId
WHERE mg.MusicGroupId = {cmbGroup.SelectedValue}
ORDER BY ts.StartDate";

            LoadQuery(query);
        }

        private void btnAnniversaryGroups_Click(object sender, EventArgs e)
        {
            string query = @"
SELECT
    Name AS [Группа],
    CreationYear AS [Год образования],
    YEAR(GETDATE()) - CreationYear AS [Возраст группы]
FROM MusicGroup
WHERE (YEAR(GETDATE()) - CreationYear) % 5 = 0
ORDER BY [Возраст группы]";

            LoadQuery(query);
        }

        private void btnYoungestVocalist_Click(object sender, EventArgs e)
        {
            string query = @"
SELECT TOP 1
    p.Lastname AS [Фамилия],
    p.Firstname AS [Имя],
    DATEDIFF(YEAR, p.BirthDate, GETDATE()) AS [Возраст],
    mg.Name AS [Группа]
FROM GroupMembership gm
INNER JOIN Performer p ON gm.PerformerId = p.PerformerId
INNER JOIN Role r ON p.RoleId = r.RoleId
INNER JOIN MusicGroup mg ON gm.MusicGroupId = mg.MusicGroupId
WHERE r.Name = N'Вокалист'
  AND gm.LeaveDate > GETDATE()
ORDER BY p.BirthDate DESC";

            LoadQuery(query);
        }

        private void btnGroupsUnder20_Click(object sender, EventArgs e)
        {
            string query = @"
SELECT
    mg.Name AS [Группа],
    AVG(CAST(DATEDIFF(YEAR, p.BirthDate, GETDATE()) AS FLOAT)) AS [Средний возраст]
FROM GroupMembership gm
INNER JOIN MusicGroup mg ON gm.MusicGroupId = mg.MusicGroupId
INNER JOIN Performer p ON gm.PerformerId = p.PerformerId
WHERE gm.LeaveDate > GETDATE()
GROUP BY mg.Name
HAVING AVG(CAST(DATEDIFF(YEAR, p.BirthDate, GETDATE()) AS FLOAT)) <= 20
ORDER BY mg.Name";

            LoadQuery(query);
        }
    }
}
