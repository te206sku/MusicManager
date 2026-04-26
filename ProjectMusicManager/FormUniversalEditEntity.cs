using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectMusicManager
{
    public partial class FormUniversalEditEntity : Form
    {
        private DataRow _row;
        private DatabaseManager _manager;
        private int _topEdge = 20;

        public DataRow EditDataRow
        {
            get { return _row; }
            set
            {
                _row = value;
                GenerateControls();
            }
        }

        public FormUniversalEditEntity(DatabaseManager manager)
        {
            _manager = manager;
            InitializeComponent();
        }

        private void GenerateControls()
        {
            groupBox1.Controls.Clear();
            _topEdge = 20;

            string columnIdName = GetIdColumnName(_row.Table.TableName);

            var columnNames = _row.Table
                .Columns
                .Cast<DataColumn>()
                .Select(x => x.ColumnName)
                .ToList();

            columnNames.Remove(columnIdName);

            var localization = TableLocalization.Load(_row.Table.TableName);

            foreach (var columnName in columnNames)
            {
                Control control = GetControlForColumn(columnName);

                Label label = new Label();
                label.AutoSize = true;
                label.Text = localization == null
                    ? columnName
                    : localization.GetLocale(columnName);

                PlaceControl(groupBox1, control, label);
                SetControlValue(control, columnName);
            }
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

        private string GetRelatedTableName(string columnName)
        {
            if (columnName == "MusicGroupId") return Constants.Tables.MusicGroup;
            if (columnName == "RoleId") return Constants.Tables.Role;
            if (columnName == "PerformerId") return Constants.Tables.Performer;
            if (columnName == "TourId") return Constants.Tables.Tour;
            if (columnName == "CityId") return Constants.Tables.City;
            if (columnName == "SongId") return Constants.Tables.Song;

            throw new Exception("Неизвестная связь");
        }

        private void SetControlValue(Control control, string columnName)
        {
            if (columnName.EndsWith("Id"))
            {
                var comboBox = (ComboBox)control;

                string tableName = GetRelatedTableName(columnName);
                var table = _manager.GetLookupTable(tableName);

                comboBox.DisplayMember = _manager.GetDisplayColumnName(tableName);
                comboBox.ValueMember = GetIdColumnName(tableName);
                comboBox.DataSource = table;

                string valueString = _row[columnName].ToString();
                long.TryParse(valueString, out var longValue);

                if (longValue > 0)
                    comboBox.SelectedValue = longValue;

                return;
            }

            if (control is TextBox textBox)
            {
                textBox.Text = _row[columnName].ToString();
            }
            else if (control is NumericUpDown numeric)
            {
                int.TryParse(_row[columnName].ToString(), out int valueInt);
                numeric.Value = valueInt;
            }
            else if (control is DateTimePicker dateTimePicker)
            {
                DateTime.TryParse(_row[columnName].ToString(), out DateTime dateValue);
                if (dateValue != DateTime.MinValue)
                    dateTimePicker.Value = dateValue;
            }
        }

        private void PlaceControl(GroupBox groupBox, Control control, Label label)
        {
            int leftEdge = 10;
            int marginTop = 15;

            label.Location = new Point(leftEdge, _topEdge);
            groupBox.Controls.Add(label);

            _topEdge += label.Height + 3;

            control.Location = new Point(leftEdge, _topEdge);
            control.Width = 220;
            groupBox.Controls.Add(control);

            _topEdge += control.Height + marginTop;
        }

        private Control GetControlForColumn(string columnName)
        {
            Control control = null;
            DataColumn column = _row.Table.Columns[columnName];

            if (columnName.EndsWith("Id"))
            {
                var comboBox = new ComboBox();
                comboBox.Tag = columnName;
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                return comboBox;
            }

            Type type = column.DataType;

            if (type == typeof(string))
            {
                control = new TextBox();
            }
            else if (type == typeof(int))
            {
                control = new NumericUpDown();
                ((NumericUpDown)control).Maximum = int.MaxValue;
            }
            else if (type == typeof(DateTime))
            {
                control = new DateTimePicker();
                ((DateTimePicker)control).Format = DateTimePickerFormat.Short;
            }
            else
            {
                throw new NotSupportedException(
                    $"Type not supported '{type.Name}', column '{columnName}'");
            }

            control.Tag = columnName;
            return control;
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            foreach (Control control in groupBox1.Controls)
            {
                if (control is Label) continue;

                string columnName = control.Tag.ToString();

                if (control is TextBox textBox)
                {
                    _row[columnName] = textBox.Text;
                }
                else if (control is NumericUpDown numeric)
                {
                    _row[columnName] = (int)numeric.Value;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    _row[columnName] = dateTimePicker.Value;
                }
                else if (control is ComboBox comboBox)
                {
                    _row[columnName] = comboBox.SelectedValue;
                }
            }
        }
    }
}

