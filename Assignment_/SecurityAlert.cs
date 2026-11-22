using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_
{
    internal class SecurityAlert
    {
        public string Type {  get; }
        public string Subject { get; }
        public string Reason {  get; }

        public List<LoginAttempt> Evidence { get; }

        public SecurityAlert (string type, string subject, string reason, List<LoginAttempt> evidence)
        {
            Type= type; 
            Subject = subject; 
            Reason= reason; 
            Evidence= evidence;
        }
    }
}
