namespace Task_2
{
    public partial class MainPage : Form
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Lg = new Form1();
            Lg.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StudentLogIn SLg = new StudentLogIn();
            SLg.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LibLogin libLogin = new LibLogin();
            libLogin.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CalLogin calLogin = new CalLogin();
            calLogin.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ETLoginForm eTLogin = new ETLoginForm();    
            eTLogin.Show();
            this.Hide();
            
        }
    }
}
