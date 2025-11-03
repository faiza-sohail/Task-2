namespace Task_2
{
    public partial class Form2 : Form
    {
        public Form2(string username)
        {
            InitializeComponent();
            label1.Text = $"Welcome, {username}!";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();

            MainPage mainPage = new MainPage();
            mainPage.Show();
            this.Hide();
        }
    }
}
