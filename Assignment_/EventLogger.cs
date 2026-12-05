using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_
{
    internal class EventLogger
    {
        private readonly string _log;

        public EventLogger(string logPath = "monitoring_log.txt") 
        {
            _log= logPath;
        }
        public void Log(List<SecurityAlert> alerts)
        { 
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" --- Analysis run: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ---");

            if (alerts == null || alerts.Count == 0)
            {
                sb.AppendLine("No suspicious activities.");
            }
            else
            {
                sb.AppendLine(alerts.Count + " alert(s) found:");
                foreach (SecurityAlert alert in alerts)
                {
                    sb.AppendLine("[" + alert.Type + "] " + alert.Subject + " - " + alert.Reason);
                }
            }
            sb.AppendLine();

            try 
            {
                File.AppendAllText(_log, sb.ToString());
            }
            catch(Exception e) 
            {
                Console.WriteLine("Could not write to log file: "+e.Message);
            }
        }
    }
}
