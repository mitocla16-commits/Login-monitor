using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_
{
    internal class LoginAttempt
    {
        public string Username { get; set; }
        public DateTime Timestamp { get; set; }
        public string IpAddress { get; set; }
        public bool Successful { get; set; }
    }
}
