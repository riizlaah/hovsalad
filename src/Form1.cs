using PC_25.Forms;
using PC_25.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_25
{
    public partial class Form1 : Form
    {

        private readonly HovSalad dbc;
        private readonly Timer timer;
        public Form1()
        {
            dbc = new HovSalad();
            timer = new Timer();
            InitializeComponent();
            dateLb.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
            timer.Interval = 1000;
            timer.Tick += (s, e) =>
            {
                dateLb.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
            };
            timer.Start();
        }

        private void onOrder(object sender, EventArgs e)
        {
            var window = new Order(dbc, this);
            Hide();
            window.Show();
        }
    }
}
