using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class TourStop
    {
        public long TourStopId { get; set; }
        public long TourId { get; set; }
        public long CityId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int AverageTicketPrice { get; set; }
        public int SoldTicketsCount { get; set; }

        public TourStop()
        {
            StartDate = DateTime.Today;
            EndDate = DateTime.Today;
            AverageTicketPrice = 0;
            SoldTicketsCount = 0;
        }

        public TourStop(DataRow row)
        {
            TourStopId = (long)row["TourStopId"];

            long.TryParse(row["TourId"].ToString(), out long tourId);
            TourId = tourId;

            long.TryParse(row["CityId"].ToString(), out long cityId);
            CityId = cityId;

            DateTime.TryParse(row["StartDate"].ToString(), out DateTime startDate);
            StartDate = startDate;

            DateTime.TryParse(row["EndDate"].ToString(), out DateTime endDate);
            EndDate = endDate;

            int.TryParse(row["AverageTicketPrice"].ToString(), out int averageTicketPrice);
            AverageTicketPrice = averageTicketPrice;

            int.TryParse(row["SoldTicketsCount"].ToString(), out int soldTicketsCount);
            SoldTicketsCount = soldTicketsCount;
        }
    }
}
