using System.Collections.Generic;
using System.Linq;

namespace Assignment_
{
    internal class HighIpActivityRule : ISecurityRule
    {
        private const int Threshold = 10;

        public List<SecurityAlert> Evaluate(List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();

            foreach (var ipGroup in attempts.GroupBy(a => a.IpAddress))
            {
                int count = ipGroup.Count();
                if (count > Threshold)
                {
                    string reason = "IP address " + ipGroup.Key + " made " + count +
                                    " login attempts (flagged above " + Threshold + ").";
                    alerts.Add(new SecurityAlert("High IP activity", ipGroup.Key, reason, ipGroup.ToList()));
                }
            }
            return alerts;
        }
    }
}
