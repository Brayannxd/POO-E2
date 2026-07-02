using System;
using System.Windows.Forms;
using Facturacion.Forms;

namespace Facturacion
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new FormMenu());
        }
    }
}
