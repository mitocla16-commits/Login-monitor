using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment_
{
    internal class SuccessAfterFailuresRule : ISecurityRule
    {
        private const int Threshold = 3;

        public List<SecurityAlert> Evaluate(List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();

            foreach (var userGroup in attempts.GroupBy(a => a.Username, StringComparer.OrdinalIgnoreCase))
            {
                List<LoginAttempt> streak = new List<LoginAttempt>();

                foreach (LoginAttempt attempt in userGroup.OrderBy(a => a.Timestamp))
                {
                    if (!attempt.Successful)
                    {
                        streak.Add(attempt);
                    }
                    else
                    {
                        if (streak.Count >= Threshold)
                        {
                            List<LoginAttempt> evidence = new List<LoginAttempt>(streak);
                            evidence.Add(attempt);

                            string reason = "User '" + userGroup.Key + "' logged in successfully at " +
                                            attempt.Timestamp + " after " + streak.Count +
                                            " failed attempts in a row.";
                            alerts.Add(new SecurityAlert("Success after failures", userGroup.Key, reason, evidence));
                        }
                        streak.Clear();
                    }
                }
            }
            return alerts;
        }
    }
}
