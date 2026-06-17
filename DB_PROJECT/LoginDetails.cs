using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_PROJECT
{
    static class LoginDetails
    {
        private static string ID;
        private static bool IsPatient;

        public static string id
        {
            get { return ID; }
            set { ID = value; }
        }

        public static bool isPatient
        {
            get { return IsPatient; }
            set
            {
                IsPatient = value;
            }
        }
    }
}
