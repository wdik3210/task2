using System;
using System.Drawing;
using System.Linq; // Нужно для метода Any() при проверке цифр
using System.Windows.Forms;

namespace pass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Метод 1: Проверка длины (минимум 8 символов)
        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        // Метод 2: Проверка наличия хотя бы одной цифры
        private bool CheckPasswordDigits(string password)
        {
            // Проходим по каждому символу строки и проверяем, является ли он цифрой
            return password.Any(char.IsDigit);
        }

        // Метод 3: Определение и вывод оценки надежности
        private void ShowPasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                lblResult.Text = "Введите пароль!";
                lblResult.ForeColor = Color.Gray;
                lblDetails.Text = "";
                return;
            }

            bool hasLength = CheckPasswordLength(password);
            bool hasDigit = CheckPasswordDigits(password);

            string strengthText;
            Color strengthColor;
            string detailsText;

            // Логика оценки:
            // Надёжный: Длина >= 8 И есть цифры
            // Средний: Длина >= 8 ИЛИ есть цифры (но не оба условия сразу)
            // Слабый: Длина < 8 И нет цифр

            if (hasLength && hasDigit)
            {
                strengthText = "Надёжный";
                strengthColor = Color.Green;
                detailsText = "Пароль соответствует всем требованиям.";
            }
            else if (hasLength || hasDigit)
            {
                strengthText = "Средний";
                strengthColor = Color.Orange;

                // Формируем подсказку, чего не хватает
                if (!hasLength) detailsText = "Недостаточно символов (нужно мин. 8).";
                else detailsText = "Отсутствуют цифры.";
            }
            else
            {
                strengthText = "Слабый";
                strengthColor = Color.Red;
                detailsText = "Пароль слишком короткий и не содержит цифр.";
            }

            // Вывод результатов на форму
            lblResult.Text = $"Оценка: {strengthText}";
            lblResult.ForeColor = strengthColor;
            lblDetails.Text = detailsText;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            ShowPasswordStrength(password);
        }

        // Дополнительно: Пересчет при изменении текста (опционально)
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            // Если хотите, чтобы проверка шла автоматически при вводе, раскомментируйте строку ниже:
            // ShowPasswordStrength(txtPassword.Text);
        }
    }
}