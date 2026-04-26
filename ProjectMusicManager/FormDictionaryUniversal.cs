using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ProjectMusicManager
{
    public partial class FormDictionaryUniversal : Form
    {
        private DatabaseManager _databaseManager;
        private string _tableName;

        public FormDictionaryUniversal(
            DatabaseManager databaseManager,
            string tableName)
        {
            InitializeComponent();

            _databaseManager = databaseManager;
            _tableName = tableName;

            this.Text = $"Справочник '{tableName}'";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            _databaseManager.LoadTable(_tableName);

            dataGridView1.DataSource = _databaseManager.GetTable(_tableName);

            DataVisualHelper.DataGridViewReadOnly(dataGridView1);
            DataVisualHelper.LocalizeTable(_tableName, dataGridView1);
            ApplyLookupColumns();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            var formUniversal = new FormUniversalEditEntity(_databaseManager);

            var row = _databaseManager.CreateNewRow(_tableName);
            formUniversal.EditDataRow = row;

            if (formUniversal.ShowDialog() == DialogResult.OK)
            {
                _databaseManager.AddNewRow(_tableName, formUniversal.EditDataRow);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var gridRow = dataGridView1
                .SelectedRows
                .Cast<DataGridViewRow>()
                .FirstOrDefault();

            if (gridRow == null)
            {
                MessageBox.Show("Выберите строку таблицы!");
                return;
            }

            var selectedRow = ((DataRowView)gridRow.DataBoundItem).Row;

            var formUniversal = new FormUniversalEditEntity(_databaseManager);
            formUniversal.EditDataRow = selectedRow;
            formUniversal.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var gridRow = dataGridView1
                .SelectedRows
                .Cast<DataGridViewRow>()
                .FirstOrDefault();

            if (gridRow == null)
            {
                MessageBox.Show("Выберите строку таблицы!");
                return;
            }

            var dialogResult = MessageBox.Show(
                "Вы уверены, что хотите удалить запись?",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.No)
                return;

            var selectedRow = ((DataRowView)gridRow.DataBoundItem).Row;
            _databaseManager.DeleteRow(selectedRow);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_databaseManager.UpdateDatabase(_tableName))
            {
                MessageBox.Show("Изменения сохранены!");
            }
        }
        private void ApplyLookupColumns()
        {
            string idColumnName = GetIdColumnName(_tableName);

            if (idColumnName != "RoleId")
                ReplaceIdWithText("RoleId", Constants.Tables.Role, "Амплуа");

            if (idColumnName != "MusicGroupId")
                ReplaceIdWithText("MusicGroupId", Constants.Tables.MusicGroup, "Группа");

            if (idColumnName != "PerformerId")
                ReplaceIdWithText("PerformerId", Constants.Tables.Performer, "Исполнитель");

            if (idColumnName != "TourId")
                ReplaceIdWithText("TourId", Constants.Tables.Tour, "Гастрольная программа");

            if (idColumnName != "CityId")
                ReplaceIdWithText("CityId", Constants.Tables.City, "Город");

            if (idColumnName != "SongId")
                ReplaceIdWithText("SongId", Constants.Tables.Song, "Песня");
        }

        private void ReplaceIdWithText(string columnName, string lookupTableName, string headerText)
        {
            if (!dataGridView1.Columns.Contains(columnName))
                return;

            int columnIndex = dataGridView1.Columns[columnName].Index;
            string dataPropertyName = dataGridView1.Columns[columnName].DataPropertyName;

            dataGridView1.Columns.Remove(columnName);

            var comboColumn = new DataGridViewComboBoxColumn();
            comboColumn.Name = columnName;
            comboColumn.DataPropertyName = dataPropertyName;
            comboColumn.HeaderText = headerText;
            comboColumn.DataSource = _databaseManager.GetLookupTable(lookupTableName);
            comboColumn.DisplayMember = _databaseManager.GetDisplayColumnName(lookupTableName);
            comboColumn.ValueMember = GetIdColumnName(lookupTableName);
            comboColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            comboColumn.ReadOnly = true;

            dataGridView1.Columns.Insert(columnIndex, comboColumn);
        }

        private string GetIdColumnName(string tableName)
        {
            if (tableName == Constants.Tables.MusicGroup) return "MusicGroupId";
            if (tableName == Constants.Tables.Role) return "RoleId";
            if (tableName == Constants.Tables.Performer) return "PerformerId";
            if (tableName == Constants.Tables.GroupMembership) return "GroupMembershipId";
            if (tableName == Constants.Tables.Song) return "SongId";
            if (tableName == Constants.Tables.Tour) return "TourId";
            if (tableName == Constants.Tables.City) return "CityId";
            if (tableName == Constants.Tables.TourStop) return "TourStopId";
            if (tableName == Constants.Tables.TourSong) return "TourSongId";

            throw new Exception("Неизвестная таблица");
        }
    }
}