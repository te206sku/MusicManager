using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class TourSong
    {
        public long TourSongId { get; set; }
        public long TourId { get; set; }
        public long SongId { get; set; }

        public TourSong()
        {
        }

        public TourSong(DataRow row)
        {
            TourSongId = (long)row["TourSongId"];

            long.TryParse(row["TourId"].ToString(), out long tourId);
            TourId = tourId;

            long.TryParse(row["SongId"].ToString(), out long songId);
            SongId = songId;
        }
    }
}
