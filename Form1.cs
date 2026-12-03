namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtA.Text);
                double num2 = double.Parse(txtB.Text);
                double sum = num1 + num2;

                Result.Text = sum.ToString();
            }
            catch
            {
                Result.Text = "Invalid input. Please enter valid numbers.";
            }
        }

        private void Subtract_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtA.Text);
                double num2 = double.Parse(txtB.Text);
                double difference = num1 - num2;

                Result.Text = difference.ToString();
            }
            catch
            {
                Result.Text = "Invalid input. Please enter valid numbers.";
            }
        }

        private void Multiply_Click(object sender, EventArgs e)
        {

            try
            {
                double num1 = double.Parse(txtA.Text);
                double num2 = double.Parse(txtB.Text);
                double Product = num1 * num2;

                Result.Text = Product.ToString();
            }
            catch
            {
                Result.Text = "Invalid input. Please enter valid numbers.";
            }
        }

        private void Divide_Click(object sender, EventArgs e)
        {

            try
            {
                double num1 = double.Parse(txtA.Text);
                double num2 = double.Parse(txtB.Text);
                double Quotient = num1 / num2;

                if (num1 > 0 && num2 > 0) 
                {
                    Result.Text = Quotient.ToString();
                }
                else
                {
                    Result.Text = "Invalid input. Please enter valid numbers.";
                }
            }
            catch
            {
                Result.Text = "Invalid input. Please enter valid numbers.";
            }
        }
    }
}
