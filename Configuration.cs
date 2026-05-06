using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libb
{
    internal class Configuration
    {
        public static SqlConnection con =
           new SqlConnection(

               "Data Source=DESKTOP-FIK5SPH" +

               "Initial Catalog= LibraryManagement" +

               "Integrated Security=True"

           );
    }
}
