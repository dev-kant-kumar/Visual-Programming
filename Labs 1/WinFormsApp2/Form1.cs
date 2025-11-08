namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //String msg = "Hello from Dev!";
            //MessageBox.Show(msg);

            int num1 = Int32.Parse(textBoxNum1.Text);
            int num2 = Int32.Parse(textBoxNum2.Text);
            int sum = num1 + num2;

            MessageBox.Show("The sum is " + sum);
            textBoxSum.Text = sum.ToString();
        }

        private void txtNum1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxNum1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSum_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
