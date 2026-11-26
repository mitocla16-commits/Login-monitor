using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_
{
    internal class SecurityAnalyser
    {
        private const int Fails = 3;
        private const int Ip = 10;

        private readonly EventLogger _eventLogger;

        public SecurityAnalyser(EventLogger eventLogger)
        {
            _eventLogger = eventLogger;
        }
        public List <SecurityAlert> Analyse(List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();

            if(attempts==null || attempts.Count==0)
                return alerts;

            alerts.AddRange(CheckRepeatedFailures(attempts));
            alerts.AddRange(CheckSuccessAfterFailures(attempts));
            alerts.AddRange(CheckHighIpAct(attempts));

            _eventLogger.Log(alerts);
            return alerts;
        }
        private List <SecurityAlert> CheckRepeatedFailures(List<LoginAttempt> attempts) 
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();

            var failuresByUser = from a in attempts
                                 where !a.Successful
                                 group a by a.Username.ToLower();

            foreach (var userG in failuresByUser)
            {
                int count = userG.Count();
                if (count >= Fails)
                {
                    string reason = count + " failed login attempts for user '" + userG.Key +
                        "' (flagged at " + Fails + " or more).";
                    alerts.Add(new SecurityAlert("Repeated failures", userG.Key, reason, userG.ToList()));
                }
            }
            return alerts;
        }
        private List <SecurityAlert>CheckSuccessAfterFailures(List<LoginAttempt>attempts)
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();
            foreach (var UserG in attempts.GroupBy(a => a.Username, StringComparer.OrdinalIgnoreCase))
            {
                List<LoginAttempt> streak = new List<LoginAttempt>();

                foreach (LoginAttempt attempt in UserG.OrderBy(a => a.Timestamp)) 
                {
                    if(!attempt.Successful)
                    {
                        streak.Add (attempt);
                    }
                    else 
                    {
                        if(streak.Count >= Fails)
                        {
                            List<LoginAttempt> evidence = new List<LoginAttempt>(streak);
                            evidence.Add (attempt);

                            string reason = "User '" + UserG.Key + "' logged in successfully at " +
                                        attempt.Timestamp + " after " + streak.Count +
                                        " failed attempts in a row.";
                            alerts.Add(new SecurityAlert("Success after failures", UserG.Key, reason, evidence));
                        }
                        streak.Clear ();
                    }
                }
            }
            return alerts;
        }

        private List<SecurityAlert> CheckHighIpAct(List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();

            foreach (var ipGroup in attempts.GroupBy(a => a.IpAddress))
            {
                int count = ipGroup.Count();
                if (count > Ip)
                {
                    string reason = "IP address " + ipGroup.Key + " made " + count +
                                    " login attempts (flagged above " + Ip + ").";
                    alerts.Add(new SecurityAlert("High IP activity", ipGroup.Key, reason, ipGroup.ToList()));
                }
            }
            return alerts;
        }
    }
}
