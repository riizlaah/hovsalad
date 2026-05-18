using HovSalad2.Forms;
using HovSalad2.Models;

namespace HovSalad2
{
    public partial class Main : Form
    {
        private readonly HovSaladContext dbc;
        private System.Windows.Forms.Timer timer;
        public Main()
        {
            timer = new System.Windows.Forms.Timer();
            dbc = new HovSaladContext();
            InitializeComponent();
            Helper.SetupWindow(this);
            timeLb.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
            timer.Interval = 1000;
            timer.Tick += (s, e) =>
            {
                timeLb.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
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
