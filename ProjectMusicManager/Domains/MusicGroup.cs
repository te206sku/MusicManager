using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    

    public class MusicGroup
    {
        public long MusicGroupId { get; set; }

        public string Name { get; set; }

        public int CreationYear { get; set; }

        public string Country { get; set; }

        public int HitParadePlace { get; set; }

        public MusicGroup()
        {
            CreationYear = DateTime.Today.Year;
            HitParadePlace = 1;
        }

        public MusicGroup(DataRow row)
        {
            MusicGroupId = (long)row["MusicGroupId"];
            Name = row["Name"].ToString();
            CreationYear = (int)row["CreationYear"];
            Country = row["Country"].ToString();
            HitParadePlace = (int)row["HitParadePlace"];
        }
    }
}
