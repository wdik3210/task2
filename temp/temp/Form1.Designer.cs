namespace temp
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpCtoF = new System.Windows.Forms.GroupBox();
            this.lblResultF = new System.Windows.Forms.Label();
            this.btnCtoF = new System.Windows.Forms.Button();
            this.txtCelsius = new System.Windows.Forms.TextBox();
            this.lblCInput = new System.Windows.Forms.Label();
            this.grpFtoC = new System.Windows.Forms.GroupBox();
            this.lblResultC = new System.Windows.Forms.Label();
            this.btnFtoC = new System.Windows.Forms.Button();
            this.txtFahrenheit = new System.Windows.Forms.TextBox();
            this.lblFInput = new System.Windows.Forms.Label();
            this.grpCtoF.SuspendLayout();
            this.grpFtoC.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCtoF
            // 
            this.grpCtoF.Controls.Add(this.lblResultF);
            this.grpCtoF.Controls.Add(this.btnCtoF);
            this.grpCtoF.Controls.Add(this.txtCelsius);
            this.grpCtoF.Controls.Add(this.lblCInput);
            this.grpCtoF.Location = new System.Drawing.Point(12, 12);
            this.grpCtoF.Name = "grpCtoF";
            this.grpCtoF.Size = new System.Drawing.Size(293, 166);
            this.grpCtoF.TabIndex = 0;
            this.grpCtoF.TabStop = false;
            this.grpCtoF.Text = "Из Цельсия в Фаренгейт";
            // 
            // lblResultF
            // 
            this.lblResultF.AutoSize = true;
            this.lblResultF.Location = new System.Drawing.Point(22, 101);
            this.lblResultF.Name = "lblResultF";
            this.lblResultF.Size = new System.Drawing.Size(107, 16);
            this.lblResultF.TabIndex = 3;
            this.lblResultF.Text = "Результат: ... °F";
            // 
            // btnCtoF
            // 
            this.btnCtoF.Location = new System.Drawing.Point(24, 65);
            this.btnCtoF.Name = "btnCtoF";
            this.btnCtoF.Size = new System.Drawing.Size(181, 23);
            this.btnCtoF.TabIndex = 2;
            this.btnCtoF.Text = "Конвертировать";
            this.btnCtoF.UseVisualStyleBackColor = true;
            this.btnCtoF.Click += new System.EventHandler(this.btnCtoF_Click);
            // 
            // txtCelsius
            // 
            this.txtCelsius.Location = new System.Drawing.Point(25, 37);
            this.txtCelsius.Name = "txtCelsius";
            this.txtCelsius.Size = new System.Drawing.Size(180, 22);
            this.txtCelsius.TabIndex = 1;
            // 
            // lblCInput
            // 
            this.lblCInput.AutoSize = true;
            this.lblCInput.Location = new System.Drawing.Point(21, 18);
            this.lblCInput.Name = "lblCInput";
            this.lblCInput.Size = new System.Drawing.Size(23, 16);
            this.lblCInput.TabIndex = 0;
            this.lblCInput.Text = "°C:";
            // 
            // grpFtoC
            // 
            this.grpFtoC.Controls.Add(this.lblResultC);
            this.grpFtoC.Controls.Add(this.btnFtoC);
            this.grpFtoC.Controls.Add(this.txtFahrenheit);
            this.grpFtoC.Controls.Add(this.lblFInput);
            this.grpFtoC.Location = new System.Drawing.Point(12, 232);
            this.grpFtoC.Name = "grpFtoC";
            this.grpFtoC.Size = new System.Drawing.Size(293, 182);
            this.grpFtoC.TabIndex = 4;
            this.grpFtoC.TabStop = false;
            this.grpFtoC.Text = "Из Фаренгейта в Цельсий";
            // 
            // lblResultC
            // 
            this.lblResultC.AutoSize = true;
            this.lblResultC.Location = new System.Drawing.Point(22, 102);
            this.lblResultC.Name = "lblResultC";
            this.lblResultC.Size = new System.Drawing.Size(108, 16);
            this.lblResultC.TabIndex = 3;
            this.lblResultC.Text = "Результат: ... °C";
            // 
            // btnFtoC
            // 
            this.btnFtoC.Location = new System.Drawing.Point(24, 65);
            this.btnFtoC.Name = "btnFtoC";
            this.btnFtoC.Size = new System.Drawing.Size(181, 23);
            this.btnFtoC.TabIndex = 2;
            this.btnFtoC.Text = "Конвертировать";
            this.btnFtoC.UseVisualStyleBackColor = true;
            this.btnFtoC.Click += new System.EventHandler(this.btnFtoC_Click);
            // 
            // txtFahrenheit
            // 
            this.txtFahrenheit.Location = new System.Drawing.Point(24, 37);
            this.txtFahrenheit.Name = "txtFahrenheit";
            this.txtFahrenheit.Size = new System.Drawing.Size(181, 22);
            this.txtFahrenheit.TabIndex = 1;
            this.txtFahrenheit.TextChanged += new System.EventHandler(this.txtFahrenheit_TextChanged_1);
            // 
            // lblFInput
            // 
            this.lblFInput.AutoSize = true;
            this.lblFInput.Location = new System.Drawing.Point(21, 18);
            this.lblFInput.Name = "lblFInput";
            this.lblFInput.Size = new System.Drawing.Size(22, 16);
            this.lblFInput.TabIndex = 0;
            this.lblFInput.Text = "°F:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grpFtoC);
            this.Controls.Add(this.grpCtoF);
            this.Name = "Form1";
            this.Text = "Form1";
            this.grpCtoF.ResumeLayout(false);
            this.grpCtoF.PerformLayout();
            this.grpFtoC.ResumeLayout(false);
            this.grpFtoC.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCtoF;
        private System.Windows.Forms.Label lblResultF;
        private System.Windows.Forms.Button btnCtoF;
        private System.Windows.Forms.TextBox txtCelsius;
        private System.Windows.Forms.Label lblCInput;
        private System.Windows.Forms.GroupBox grpFtoC;
        private System.Windows.Forms.Label lblResultC;
        private System.Windows.Forms.Button btnFtoC;
        private System.Windows.Forms.TextBox txtFahrenheit;
        private System.Windows.Forms.Label lblFInput;
    }
}

