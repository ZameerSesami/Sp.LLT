using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sp.LLT.Common
{
    public class LLTHelperClass
    {
        public static string GetInterfaceStatus(string validationErrors)
        {
            return string.IsNullOrEmpty(validationErrors) ? "NEW" : "ValidationFailed";
        }

        public static string GetInterfaceMessage(string validationErrors)
        {
            return string.IsNullOrEmpty(validationErrors) ? "NEW" : validationErrors;
        }
    }
}
