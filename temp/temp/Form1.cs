using System;
using System.Windows.Forms;

namespace temp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9.0 / 5.0) + 32.0;
        }

        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32.0) * 5.0 / 9.0;
        }
        private void btnCtoF_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtCelsius.Text, out double cValue))
            {
                double result = CelsiusToFahrenheit(cValue);
                lblResultF.Text = $"Результат: {result:F2} °F";
                lblResultF.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblResultF.Text = "Ошибка ввода";
                lblResultF.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void btnFtoC_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtFahrenheit.Text, out double fValue))
            {
                double result = FahrenheitToCelsius(fValue);
                lblResultC.Text = $"Результат: {result:F2} °C";
                lblResultC.ForeColor = System.Drawing.Color.DarkGreen;
            }
            else
            {
                lblResultC.Text = "Ошибка ввода";
                lblResultC.ForeColor = System.Drawing.Color.Red;
            }
        }

        

        private void txtFahrenheit_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}