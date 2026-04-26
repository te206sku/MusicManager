using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class Performer
    {
        public long PerformerId { get; set; }
        public string Lastname { get; set; }
        public string Firstname { get; set; }
        public DateTime BirthDate { get; set; }
        public long RoleId { get; set; }

        public Performer()
        {
            BirthDate = DateTime.Today;
        }

        public Performer(DataRow row)
        {
            PerformerId = (long)row["PerformerId"];
            Lastname = row["Lastname"].ToString();
            Firstname = row["Firstname"].ToString();

            DateTime.TryParse(row["BirthDate"].ToString(), out DateTime birthDate);
            BirthDate = birthDate;

            long.TryParse(row["RoleId"].ToString(), out long roleId);
            RoleId = roleId;
        }
    }
}
