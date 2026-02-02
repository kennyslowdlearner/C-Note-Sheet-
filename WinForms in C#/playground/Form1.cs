namespace playground
{
    public partial class Form1 : Form
    {

        double num1, num2;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void value_Exchange (out double num1, out double num2)
        {
            num1 = double.Parse(integerOne.Text);
            num2 = double.Parse(integerTwo.Text);
        }
        private void addition_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToInt64(integerOne.Text);
            num2 = Convert.ToInt64(integerTwo.Text);

            double sum;
            //if (num1 == null || num2 == null)
            //    resultBox.Text = "No numbers entered";

            sum = num1 + num2;

            resultBox.Text = sum.ToString();
        }

        private void subtraction_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(integerOne.Text);
            num2 = double.Parse(integerTwo.Text);

            double difference;

            //if (num1 == null || num2 == null)
            //    resultBox.Text = "No numbers entered";

            if (num1 > num2)
            {
                difference = num1 - num2;
                resultBox.Text = difference.ToString();
            }
            else
            {
                difference = num2 - num1;
                resultBox.Text = difference.ToString();
            }
        }

        private void multiplication_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(integerOne.Text);
            num2 = double.Parse(integerTwo.Text);

            double product;

            //if (num1 == null || num2 == null)
            //    resultBox.Text = "No numbers entered";

            product = num1 * num2;
            resultBox.Text = product.ToString();
        }

        private void division_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(integerOne.Text);
            num2 = double.Parse(integerTwo.Text);

            double quotient;

            //if (num1 == null || num2 == null)
            //    resultBox.Text = "No numbers entered";
            if (num2 == 0)
                resultBox.Text = "Cannot be divided by 0!";
            else
            {
                quotient = num1 / num2;
                resultBox.Text = quotient.ToString();
            }
        }

        private void resultBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
