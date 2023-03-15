using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
    internal class User
    {
        
        public string Username { get; set; }
        public string Password { get; set; }
        public int Id;
        public bool IsAdmin = true;

        
    }
}
