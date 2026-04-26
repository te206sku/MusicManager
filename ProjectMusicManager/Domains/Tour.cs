using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class Tour
    {
        public long TourId { get; set; }
        public string ProgramName { get; set; }
        public long MusicGroupId { get; set; }

        public Tour()
        {
        }

        public Tour(DataRow row)
        {
            TourId = (long)row["TourId"];
            ProgramName = row["ProgramName"].ToString();

            long.TryParse(row["MusicGroupId"].ToString(), out long musicGroupId);
            MusicGroupId = musicGroupId;
        }
    }
}
