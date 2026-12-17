namespace WinBelajarGit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hello " + textBox1.Text + ", Kita Berada di Belajar Versi 1");
            button1.ForeColor = Color.Red;  
        }
    }
}
