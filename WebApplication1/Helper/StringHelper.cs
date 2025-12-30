using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.DatabaseTables;

namespace WebApplication1.Helper
{
    public class StringHelper
    {
        public static bool TryParseRobotCode(string input, out RobotCode result)
        {
            return Enum.TryParse(input, out result);
        }
    }

}
