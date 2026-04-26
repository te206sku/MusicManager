using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class Role
    {
        public long RoleId { get; set; }
        public string Name { get; set; }

        public Role()
        {
        }

        public Role(DataRow row)
        {
            RoleId = (long)row["RoleId"];
            Name = row["Name"].ToString();
        }
    }
}
