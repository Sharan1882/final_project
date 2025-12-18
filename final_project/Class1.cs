using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace final_project
{
    class path
    {
        public static class loc
        {
            static RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Application\Sharan");
            static Object o = key.GetValue("Path");
            public static string pathstring = o.ToString();
        }
    }
}
