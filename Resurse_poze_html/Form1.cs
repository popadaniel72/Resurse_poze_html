using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resurse_poze_html
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            /// pentru a incarca o imagine intr-un PictureBox, folosim Image.FromFile
            poza1.Image = Image.FromFile(@"Resurse\poze\muncitori.jpg");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /// pentru a incarca un fisier text in WebBrowser, folosim DocumentText
            wb.DocumentText = System.IO.File.ReadAllText(@"Resurse\indicatii.txt");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            /// navigarea are nevoie de cale completa, nu merge doar cu cale relativa
            /// deci combina Application.StartupPath cu calea relativa pentru a obtine calea completa
            wb.Navigate(System.IO.Path.Combine(Application.StartupPath,@"Resurse\quick_sort.html"));
        }
    }
}
