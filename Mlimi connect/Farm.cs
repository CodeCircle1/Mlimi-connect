using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mlimi_connect
{
    public class Farm
        {
            public string FarmName { get; set; }

            public string Province { get; set; }

            public string FarmType { get; set; }

            public Farm()
            {
                FarmName = "";
                Province = "";
                FarmType = "Not selected";
            }
        }
    }