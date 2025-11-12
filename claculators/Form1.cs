using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace claculators
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double x, y;
            double result;

            bool isXValid = double.TryParse(textBoxX.Text, out x);
            if (!isXValid)
            {
                MessageBox.Show("Неверное значание x: " + textBoxX.Text);
                return;
            }

            bool isYValid = double.TryParse(textBoxY.Text, out y);
            if (!isYValid)
            {
                MessageBox.Show("Неверное значение y:" + textBoxY.Text);
                return;
            }

            result = (3 * Math.Sin(x) + 6 * y) / 4;

            labelResult.Text = result.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }

        private void textBoxY_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}