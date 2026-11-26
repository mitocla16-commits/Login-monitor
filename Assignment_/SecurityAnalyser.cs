using System.Collections.Generic;

namespace Assignment_
{
    internal class SecurityAnalyser
    {
        private readonly List<ISecurityRule> _rules;
        private readonly EventLogger _eventLogger;

        public SecurityAnalyser(EventLogger eventLogger)
        {
            _eventLogger = eventLogger;
            _rules = new List<ISecurityRule>
            {
                new RepeatedFailureRule(),
                new SuccessAfterFailuresRule(),
                new HighIpActivityRule()
            };
        }

        public List<SecurityAlert> Analyse(List<LoginAttempt> attempts)
        {
            List<SecurityAlert> alerts = new List<SecurityAlert>();

            if (attempts == null || attempts.Count == 0)
                return alerts;

            foreach (ISecurityRule rule in _rules)
            {
                alerts.AddRange(rule.Evaluate(attempts));
            }

            _eventLogger.Log(alerts);
            return alerts;
        }
    }
}
