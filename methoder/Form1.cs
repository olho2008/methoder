using System.Diagnostics.Eventing.Reader;
using System.Runtime;

namespace methoder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int rekna = 0;
        bool bild = false;

        private void bannan()
        {
            rekna = rekna + 1;
            label1.Text = rekna.ToString();

            pictureBox1.Visible = !pictureBox1.Visible;
           
        }
        private void button1_Click(object sender, EventArgs e)
        {
            bannan();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bannan();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bannan();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bannan();
        }
    }
}
