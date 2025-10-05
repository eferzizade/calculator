namespace Complex_Calculator
{
    public partial class Form1 : Form
    {
        double firstnb = 0;
        string operation = "";
        bool result = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void richBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void equals_Click(object sender, EventArgs e)
        {
            double secondnb = double.Parse(txtDisplay.Text);
            double n = 0;

            if (operation == "+")
                n = firstnb + secondnb;
            else if (operation == "-")
                n = firstnb - secondnb;
            else if (operation == "*")
                n = firstnb * secondnb;
            else if (operation == "/")
            {
                if (secondnb != 0)
                    n = firstnb / secondnb;
                else
                {
                    MessageBox.Show("0-a bölmək olmaz!");
                    return;
                }
            }

            txtDisplay.Text = n.ToString();
            result = true;
        }

        private void one_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "1";
        }

        private void two_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "2";
        }

        private void three_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "3";
        }

        private void four_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "4";
        }

        private void five_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "5";
        }

        private void six_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "6";
        }

        private void seven_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "7";
        }

        private void eight_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "8";
        }

        private void nine_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "9";
        }

        private void zero_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "0";
        }

        private void dot_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        private void c_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
            firstnb = 0;
            operation = "";
            result = false;
        }

        private void ce_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
        }

        private void percent_Click(object sender, EventArgs e)
        {
            try
            {
                double e = double.Parse(txtDisplay.Text);
                txtDisplay.Text = (e / 100).ToString();
            }
            catch
            {
                MessageBox.Show("Əvvəl ədəd daxil et!");
            }
        }

        private void sort_Click(object sender, EventArgs e)
        {
            string text = txtDisplay.Text;
            char[] digits = text.ToCharArray();
            Array.Sort(digits);
            txtDisplay.Text = new string(digits);
        }


    }
}
