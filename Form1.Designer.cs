namespace WindowsForms_Praktika8_V3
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridViewOriginal = new System.Windows.Forms.DataGridView();
            this.dataGridViewTransformed = new System.Windows.Forms.DataGridView();
            this.textBoxSum = new System.Windows.Forms.TextBox();
            this.buttonFill = new System.Windows.Forms.Button();
            this.buttonCalc = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransformed)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Исходная матрица B (10×10):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(410, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(202, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Преобразованная матрица B:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 280);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(258, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Сумма элементов главной диагонали:";
            // 
            // dataGridViewOriginal
            // 
            this.dataGridViewOriginal.AllowUserToAddRows = false;
            this.dataGridViewOriginal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOriginal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOriginal.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewOriginal.Name = "dataGridViewOriginal";
            this.dataGridViewOriginal.ReadOnly = true;
            this.dataGridViewOriginal.RowHeadersVisible = false;
            this.dataGridViewOriginal.RowHeadersWidth = 51;
            this.dataGridViewOriginal.RowTemplate.Height = 24;
            this.dataGridViewOriginal.Size = new System.Drawing.Size(350, 200);
            this.dataGridViewOriginal.TabIndex = 3;
            // 
            // dataGridViewTransformed
            // 
            this.dataGridViewTransformed.AllowUserToAddRows = false;
            this.dataGridViewTransformed.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTransformed.Location = new System.Drawing.Point(410, 50);
            this.dataGridViewTransformed.Name = "dataGridViewTransformed";
            this.dataGridViewTransformed.ReadOnly = true;
            this.dataGridViewTransformed.RowHeadersWidth = 51;
            this.dataGridViewTransformed.RowTemplate.Height = 24;
            this.dataGridViewTransformed.Size = new System.Drawing.Size(350, 200);
            this.dataGridViewTransformed.TabIndex = 4;
            // 
            // textBoxSum
            // 
            this.textBoxSum.BackColor = System.Drawing.Color.LightYellow;
            this.textBoxSum.Location = new System.Drawing.Point(295, 277);
            this.textBoxSum.Multiline = true;
            this.textBoxSum.Name = "textBoxSum";
            this.textBoxSum.ReadOnly = true;
            this.textBoxSum.Size = new System.Drawing.Size(150, 25);
            this.textBoxSum.TabIndex = 5;
            // 
            // buttonFill
            // 
            this.buttonFill.AutoSize = true;
            this.buttonFill.Location = new System.Drawing.Point(20, 310);
            this.buttonFill.Name = "buttonFill";
            this.buttonFill.Size = new System.Drawing.Size(150, 40);
            this.buttonFill.TabIndex = 6;
            this.buttonFill.Text = "Заполнить матрицу";
            this.buttonFill.UseVisualStyleBackColor = true;
            this.buttonFill.Click += new System.EventHandler(this.buttonFill_Click);
            // 
            // buttonCalc
            // 
            this.buttonCalc.AutoSize = true;
            this.buttonCalc.Location = new System.Drawing.Point(180, 310);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(204, 40);
            this.buttonCalc.TabIndex = 7;
            this.buttonCalc.Text = "Вычислить и преобразовать";
            this.buttonCalc.UseVisualStyleBackColor = true;
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.buttonFill);
            this.Controls.Add(this.textBoxSum);
            this.Controls.Add(this.dataGridViewTransformed);
            this.Controls.Add(this.dataGridViewOriginal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Лаб. раб. №8. Ст. гр. 7А62 Булавинцев А.А. Вариант 3";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransformed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridViewOriginal;
        private System.Windows.Forms.DataGridView dataGridViewTransformed;
        private System.Windows.Forms.TextBox textBoxSum;
        private System.Windows.Forms.Button buttonFill;
        private System.Windows.Forms.Button buttonCalc;
    }
}

