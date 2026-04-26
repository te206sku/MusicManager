using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class Song
    {
        public long SongId { get; set; }

        public long MusicGroupId { get; set; }

        public string Title { get; set; }

        public string Composer { get; set; }

        public string TextAuthor { get; set; }

        public DateTime CreationDate { get; set; }

        public Song()
        {
            CreationDate = DateTime.Today;
        }

        public Song(DataRow row)
        {
            SongId = (long)row["SongId"];

            Title = row["Title"].ToString();
            Composer = row["Composer"].ToString();
            TextAuthor = row["TextAuthor"].ToString();

            string musicGroupIdString = row["MusicGroupId"].ToString();
            long.TryParse(musicGroupIdString, out long musicGroupId);
            MusicGroupId = musicGroupId;

            DateTime.TryParse(row["CreationDate"].ToString(), out DateTime creationDate);
            CreationDate = creationDate;
        }
    }
}
