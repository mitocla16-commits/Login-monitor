using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_
{
    internal class LoginDataService
    {
        public List<LoginAttempt> SearchByUsername(List<LoginAttempt> attempts,string username) 
        {
            if (attempts==null || string.IsNullOrEmpty(username)) 
            return new List<LoginAttempt>();

            return attempts
                .Where(x => x.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<LoginAttempt> SearchByIp(List<LoginAttempt> attempts, string ip) 
        { 
            if(attempts==null || string.IsNullOrEmpty(ip))
                return new List<LoginAttempt>(); 

            return attempts
                .Where(a=>a.IpAddress==ip.Trim())
                .ToList();
        }

        public List<LoginAttempt> Sort(List<LoginAttempt> attempts, SortCriteria criteria)
        {

            if(attempts==null)
                return new List<LoginAttempt>();

            switch(criteria)
            {
                case SortCriteria.Username:
                    return attempts
                        .OrderBy(a=>a.Username,StringComparer.OrdinalIgnoreCase)
                        .ThenBy(a=>a.Timestamp)
                        .ToList();

                case SortCriteria.DateTime:
                    return attempts
                        .OrderBy(a => a.Timestamp)
                        .ToList();

                case SortCriteria.FailedCount:
                    Dictionary<string, int> failedCounts = attempts
                        .Where(a => !a.Successful)
                        .GroupBy(a => a.Username, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

                    return attempts
                        .OrderByDescending(a => failedCounts.ContainsKey(a.Username) ? failedCounts[a.Username] : 0)
                        .ThenBy(a => a.Username, StringComparer.OrdinalIgnoreCase)
                        .ThenBy(a => a.Timestamp)
                        .ToList();

                default:
                    return new List<LoginAttempt>(attempts);
            }
        }
    }
}
