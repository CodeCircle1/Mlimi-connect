using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Mlimi_connect
{
        public class Navigation
        {
            public void ShowMessage(string message)
            {
                MessageBox.Show(
                    message,
                    "Mlimi Connect",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }