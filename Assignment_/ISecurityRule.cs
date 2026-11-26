using System.Collections.Generic;

namespace Assignment_
{
    internal interface ISecurityRule
    {
        List<SecurityAlert> Evaluate(List<LoginAttempt> attempts);
    }
}
