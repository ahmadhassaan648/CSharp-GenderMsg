namespace Gender_Finder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (rbmale.Checked)
            {
                MessageBox.Show("HELLO BROTHER ! ", "Here It Is:");
            }
            else if (rbfemale.Checked)
            {
                MessageBox.Show("HELLO SISTER ! ", "Here It Is:");
            }
            if (!rbmale.Checked && !rbfemale.Checked)
            {
                MessageBox.Show("Please select gender");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void rbmale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbfemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
