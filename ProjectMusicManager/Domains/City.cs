using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class City
    {
        public long CityId { get; set; }
        public string Name { get; set; }

        public City()
        {
        }

        public City(DataRow row)
        {
            CityId = (long)row["CityId"];
            Name = row["Name"].ToString();
        }
    }
}
