using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment_
{
    internal class RepeatedFailureRule : ISecurityRule
    {
        private const int Threshold = 3;

        public List<SecurityAlert> Evaluate(List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();

            var failuresByUser = attempts
                .Where(a => !a.Successful)
                .GroupBy(a => a.Username, StringComparer.OrdinalIgnoreCase);

            foreach (var userGroup in failuresByUser)
            {
                int count = userGroup.Count();
                if (count >= Threshold)
                {
                    string reason = count + " failed login attempts for user '" + userGroup.Key +
                                    "' (flagged at " + Threshold + " or more).";
                    alerts.Add(new SecurityAlert("Repeated failures", userGroup.Key, reason, userGroup.ToList()));
                }
            }
            return alerts;
        }
    }
}
