using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_
{
    internal class ReportGenerator
    {
        public string Generate(List<SecurityAlert> alerts)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("========== SECURITY REPORT ==========");

            if (alerts == null || alerts.Count == 0)
            {
                sb.AppendLine("No suspicious activity was identified.");
                sb.AppendLine("(Run 'Analyse login activity' first if you have not already.)");
                return sb.ToString();
            }

            sb.AppendLine("Total alerts: " + alerts.Count);
            sb.AppendLine();

            int number = 1;
            foreach (SecurityAlert alert in alerts)
            {
                sb.AppendLine(number + ". " + alert.Type + " - " + alert.Subject);
                sb.AppendLine("   Why flagged: " + alert.Reason);
                sb.AppendLine("   Related attempts:");

                foreach (LoginAttempt a in alert.Evidence)
                {
                    string result = a.Successful ? "SUCCESS" : "FAILED";
                    sb.AppendLine("     - " + a.Username + " | " +
                                  a.Timestamp.ToString("yyyy-MM-dd HH:mm:ss") + " | " +
                                  a.IpAddress + " | " + result);
                }
                sb.AppendLine();
                number++;
            }

            return sb.ToString();
        }
    }
}
