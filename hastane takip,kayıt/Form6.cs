using System;
using System.Windows.Forms;

namespace hastane_takip_kayit
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            btnKapat.Click += (s, e) => this.Close();
        }
    }
}
