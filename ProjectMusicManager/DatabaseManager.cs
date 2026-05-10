using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjectMusicManager.Domains;

namespace ProjectMusicManager
{
 
    public class DatabaseManager
    {
        private Dictionary<Type, SqlDbType> _mapTypes =
            new Dictionary<Type, SqlDbType>
            {
                { typeof(int), SqlDbType.Int },
                { typeof(string), SqlDbType.NVarChar },
                { typeof(bool), SqlDbType.Bit },
                { typeof(long), SqlDbType.BigInt },
                { typeof(float), SqlDbType.Real },
                { typeof(double), SqlDbType.Float },
                { typeof(DateTime), SqlDbType.DateTime }
            };

        private string _connectionString;
        private SqlConnection _connection;
        private SqlDataAdapter _adapter;
        private DataSet _dataSet;

        public DataTable GetLookupTable(string tableName)
        {
            var sourceTable = GetTable(tableName);

            if (tableName == Constants.Tables.Performer)
            {
                var table = sourceTable.Copy();

                if (!table.Columns.Contains("DisplayName"))
                {
                    table.Columns.Add("DisplayName", typeof(string));

                    foreach (DataRow row in table.Rows)
                    {
                        row["DisplayName"] = $"{row["Lastname"]} {row["Firstname"]}";
                    }
                }

                return table;
            }

            return sourceTable;
        }

        public string GetDisplayColumnName(string tableName)
        {
            if (tableName == Constants.Tables.MusicGroup) return "Name";
            if (tableName == Constants.Tables.Role) return "Name";
            if (tableName == Constants.Tables.Performer) return "DisplayName";
            if (tableName == Constants.Tables.Song) return "Title";
            if (tableName == Constants.Tables.Tour) return "ProgramName";
            if (tableName == Constants.Tables.City) return "Name";

            throw new Exception("Неизвестная таблица для отображения");
        }

        public DatabaseManager(string connectionString)
        {
            _connectionString = connectionString;
            _connection = new SqlConnection(_connectionString);
            _dataSet = new DataSet();
            _adapter = new SqlDataAdapter();
        }

        public void LoadTable(string tableName)
        {
            if (_dataSet.Tables.Contains(tableName))
            {
                return;
            }

            string queryString = $"select * from {tableName}";

            try
            {
                _connection.Open();

                var command = new SqlCommand(queryString, _connection);
                _adapter.SelectCommand = command;

                var table = new DataTable(tableName);
                _adapter.Fill(table);
                _dataSet.Tables.Add(table);

                _connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public DataTable GetTable(string tableName)
        {
            var table = _dataSet.Tables[tableName];
            if (table == null)
            {
                LoadTable(tableName);
            }

            return _dataSet.Tables[tableName];
        }

        private void CreateIdParameter(
            SqlCommand command, DataTable table, bool isIdOutput)
        {
            var p = new SqlParameter()
            {
                SqlDbType = SqlDbType.BigInt,
                ParameterName = $"@{table.TableName}Id",
                SourceColumn = $"{table.TableName}Id"
            };

            if (isIdOutput)
                p.Direction = ParameterDirection.Output;

            command.Parameters.Add(p);
        }

        private void CreateParameters(DataTable table, SqlCommand command)
        {
            var columns = table.Columns
                .Cast<DataColumn>()
                .ToList();

            columns = columns
                .Where(x => x.ColumnName != $"{table.TableName}Id")
                .ToList();

            foreach (DataColumn column in columns)
            {
                var p = new SqlParameter()
                {
                    ParameterName = "@" + column.ColumnName,
                    SourceColumn = column.ColumnName,
                    SqlDbType = _mapTypes[column.DataType]
                };

                command.Parameters.Add(p);
            }
        }

        private string GenerateUpdateSqlString(DataTable table)
        {
            string tableName = table.TableName;
            string sqlString = $"update dbo.[{tableName}] set ";

            var columns = table.Columns
                .Cast<DataColumn>()
                .ToList();

            List<string> columnNames = columns.Select(c => c.ColumnName).ToList();
            string columnId = $"{tableName}Id";
            columnNames.Remove(columnId);

            string sqlAssign =
                string.Join(", ",
                columnNames.Select(name => $"{name} = @{name}"));

            sqlString = sqlString + sqlAssign +
                $" where {columnId} = @{columnId}";

            return sqlString;
        }

        private string GenerateInsertSqlString(DataTable table)
        {
            string tableName = table.TableName;

            var columns = table.Columns
                .Cast<DataColumn>()
                .ToList();

            List<string> columnNames = columns.Select(c => c.ColumnName).ToList();
            string columnId = $"{tableName}Id";
            columnNames.Remove(columnId);

            string sqlColumnsInBrackets = "(" +
                string.Join(", ", columnNames) + ") ";

            string sqlParametersInBrackets = "( @" +
                string.Join(", @", columnNames) + ") ";

            string sqlString =
                $"insert into dbo.[{tableName}] " +
                sqlColumnsInBrackets +
                " values " +
                sqlParametersInBrackets + "; " +
                $"select @{columnId} = SCOPE_Identity()";

            return sqlString;
        }

        private string GenerateDeleteSqlString(DataTable table)
        {
            string tableName = table.TableName;

            string sqlString =
                $"delete from dbo.[{tableName}] " +
                $"where {tableName}Id = @{tableName}Id";

            return sqlString;
        }

        public bool UpdateDatabase(string tableName)
        {
            bool isSuccess = false;

            try
            {
                _connection.Open();

                var table = GetTable(tableName);

                string sqlUpdate = GenerateUpdateSqlString(table);
                string sqlInsert = GenerateInsertSqlString(table);
                string sqlDelete = GenerateDeleteSqlString(table);

                var commandUpdate = new SqlCommand(sqlUpdate, _connection);
                CreateParameters(table, commandUpdate);
                CreateIdParameter(commandUpdate, table, false);
                _adapter.UpdateCommand = commandUpdate;

                var commandInsert = new SqlCommand(sqlInsert, _connection);
                CreateParameters(table, commandInsert);
                CreateIdParameter(commandInsert, table, true);
                _adapter.InsertCommand = commandInsert;

                var commandDelete = new SqlCommand(sqlDelete, _connection);
                CreateIdParameter(commandDelete, table, false);
                _adapter.DeleteCommand = commandDelete;

                _adapter.Update(table);

                _connection.Close();
                isSuccess = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return isSuccess;
        }

        public DataRow CreateNewRow(string tableName)
        {
            DataTable table = GetTable(tableName);
            DataRow row = table.NewRow();
            return row;
        }

        public void AddNewRow(string tableName, DataRow row)
        {
            DataTable table = GetTable(tableName);
            table.Rows.Add(row);
        }

        public void DeleteRow(DataRow selectedRow)
        {
            selectedRow.Delete();
        }

        public List<MusicGroupAfisha> GetMusicGroupsForAfisha()
        {
            var list = new List<MusicGroupAfisha>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
            SELECT mg.MusicGroupId, mg.Name AS GroupName, mg.CreationYear,
                   p.Firstname, p.Lastname, s.Title AS SongTitle
            FROM MusicGroup mg
            LEFT JOIN GroupMembership gm ON mg.MusicGroupId = gm.MusicGroupId
            LEFT JOIN Performer p ON gm.PerformerId = p.PerformerId
            LEFT JOIN Song s ON mg.MusicGroupId = s.MusicGroupId
            ORDER BY mg.Name", conn);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new MusicGroupAfisha
                    {
                        GroupName = reader.GetString(1), 
                        CreationYear = reader.GetInt32(2),
                        PerformerName = reader.IsDBNull(3) ? "" : reader.GetString(3) + " " + reader.GetString(4),
                        SongTitle = reader.IsDBNull(5) ? "" : reader.GetString(5)
                    });
                }
            }

            return list;
        }
    }
}
