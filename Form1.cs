namespace Task_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string uname, pwd;
            uname = textBox1.Text;
            pwd = textBox2.Text;
            if (uname == "admin" & pwd == "1234")
            {
                MessageBox.Show("Login Successful");
                Form2 home = new Form2(uname);
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Crediantals");
            }

            

        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
