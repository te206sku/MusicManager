using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMusicManager.Domains
{
    public class GroupMembership
    {
        public long GroupMembershipId { get; set; }
        public long MusicGroupId { get; set; }
        public long PerformerId { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime LeaveDate { get; set; }

        public GroupMembership()
        {
            JoinDate = DateTime.Today;
            LeaveDate = DateTime.Today;
        }

        public GroupMembership(DataRow row)
        {
            GroupMembershipId = (long)row["GroupMembershipId"];

            long.TryParse(row["MusicGroupId"].ToString(), out long musicGroupId);
            MusicGroupId = musicGroupId;

            long.TryParse(row["PerformerId"].ToString(), out long performerId);
            PerformerId = performerId;

            DateTime.TryParse(row["JoinDate"].ToString(), out DateTime joinDate);
            JoinDate = joinDate;

            DateTime.TryParse(row["LeaveDate"].ToString(), out DateTime leaveDate);
            LeaveDate = leaveDate;
        }
    }
}
