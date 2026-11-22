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
            return new List<LoginAttempt>(); 
        }

        public List<LoginAttempt> SearchByIp(List<LoginAttempt> attempts, string ip) 
        { 
            return new List<LoginAttempt>(); 
        }

        public List<LoginAttempt> Sort(List<LoginAttempt> attempts, SortCriteria criteria)
        {
            return new List<LoginAttempt>();
        }
    }
}
