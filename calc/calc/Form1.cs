using System;
using System.Windows.Forms;

namespace calc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Метод для расчета итоговой суммы
        // Принимает сумму, возвращает массив: [0] = итоговая сумма, [1] = процент скидки
        private double[] CalculateDiscountLogic(double amount)
        {
            double discountPercent = 0;
            double finalAmount = amount;

            if (amount < 1000)
            {
                discountPercent = 0;
                finalAmount = amount;
            }
            else if (amount >= 1000 && amount <= 5000)
            {
                discountPercent = 5;
                finalAmount = amount - (amount * 0.05);
            }
            else if (amount > 5000)
            {
                discountPercent = 10;
                finalAmount = amount - (amount * 0.10);
            }

            return new double[] { finalAmount, discountPercent };
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1. Получаем текст из TextBox
            string inputText = txtAmount.Text;

            // 2. Пытаемся преобразовать текст в число (защита от ошибок)
            if (double.TryParse(inputText, out double purchaseAmount))
            {
                if (purchaseAmount < 0)
                {
                    MessageBox.Show("Сумма не может быть отрицательной!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Вызываем наш метод расчета
                double[] result = CalculateDiscountLogic(purchaseAmount);
                double finalPrice = result[0];
                double discount = result[1];

                // 4. Выводим результат на экран (форматируем до 2 знаков после запятой)
                lblResult.Text = $"Итоговая сумма к оплате: {finalPrice:F2} руб.";
                lblDiscount.Text = $"Ваша скидка: {discount}%";

                // Меняем цвет текста скидки для красоты
                if (discount > 0) lblDiscount.ForeColor = System.Drawing.Color.Green;
                else lblDiscount.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите корректное число.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmount.Clear();
                txtAmount.Focus();
            }
        }
    }
}