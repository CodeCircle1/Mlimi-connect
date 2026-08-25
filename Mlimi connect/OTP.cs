using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace Mlimi_connect
    {
        public class OTP
        {
            public string GenerateOTP()
            {
                Random random = new Random();

                int number =
                    random.Next(100000, 1000000);

                return number.ToString();
            }
        }
    }