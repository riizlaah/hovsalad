namespace HovSalad
{
    public partial class Main : Form
    {

        private readonly System.Windows.Forms.Timer timer;
        public Main()
        {
            timer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            InitializeComponent();
            Helper.LockWindow(this);
            timeLb.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
            timer.Tick += (s, e) =>
            {
                timeLb.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
            };
        }

        private void onOrder(object sender, EventArgs e)
        {
            var window = new OrderForm();
            Hide();
            window.Show();
            window.FormClosed += (s, e) =>
            {
                Show();
            };

        }
    }
}
