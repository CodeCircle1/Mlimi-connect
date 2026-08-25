using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Mlimi_connect
{
        public class Account
        {
            public string Name { get; set; }

            public string Surname { get; set; }

            public string Email { get; set; }

            public string Mobile { get; set; }

            public string Password { get; set; }

            public Account()
            {
                Name = "";
                Surname = "";
                Email = "";
                Mobile = "";
                Password = "";
            }
        }
    }