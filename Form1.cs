using System;
using System.Windows.Forms;

namespace WindowsForms_Praktika8_V3
{
    public partial class Form1 : Form
    {
        double[,] B = new double[10, 10];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Программно создаем 10 столбцов и 10 строк для первого DataGridView
            dataGridViewOriginal.ColumnCount = 10;
            dataGridViewOriginal.RowCount = 10;

            // Настраиваем заголовки столбцов (1,2,3...10)
            for (int i = 0; i < 10; i++)
            {
                dataGridViewOriginal.Columns[i].HeaderText = (i + 1).ToString();
                dataGridViewOriginal.Columns[i].Width = 30;
            }

            // Настраиваем заголовки строк (1,2,3...10)
            for (int i = 0; i < 10; i++)
            {
                dataGridViewOriginal.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            dataGridViewOriginal.RowHeadersWidth = 40;

            // Программно создаем 10 столбцов и 10 строк для второго DataGridView
            dataGridViewTransformed.ColumnCount = 10;
            dataGridViewTransformed.RowCount = 10;

            for (int i = 0; i < 10; i++)
            {
                dataGridViewTransformed.Columns[i].HeaderText = (i + 1).ToString();
                dataGridViewTransformed.Columns[i].Width = 30;
            }

            for (int i = 0; i < 10; i++)
            {
                dataGridViewTransformed.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            dataGridViewTransformed.RowHeadersWidth = 40;

            textBoxSum.Text = "";
        }

        // Отображение матрицы в DataGridView
        private void DisplayMatrix(DataGridView grid, double[,] matrix)
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j].ToString("F2");
                }
            }
        }

        // Вычисление суммы главной диагонали
        private double CalculateDiagonalSum(double[,] matrix)
        {
            double sum = 0;
            for (int i = 0; i < 10; i++)
            {
                sum += matrix[i, i];
            }
            return sum;
        }

        // Заполнение матрицы случайными числами
        private void buttonFill_Click(object sender, EventArgs e)
        {
            Random rand = new Random();

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    B[i, j] = rand.Next(-50, 50);
                }
            }

            DisplayMatrix(dataGridViewOriginal, B);

            // Очищаем второй DataGridView
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    dataGridViewTransformed.Rows[i].Cells[j].Value = "";
                }
            }

            textBoxSum.Text = "";
        }

        // Вычисление и преобразование матрицы
        private void buttonCalc_Click(object sender, EventArgs e)
        {
            if (dataGridViewOriginal.Rows[0].Cells[0].Value == null)
            {
                MessageBox.Show("Сначала заполните матрицу!",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double S = CalculateDiagonalSum(B);
            textBoxSum.Text = S.ToString("F2");

            double[,] transformed = new double[10, 10];
            Array.Copy(B, transformed, B.Length);

            if (S > 10)
            {
                // b_ij = b_ij + 13.5
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        transformed[i, j] = transformed[i, j] + 13.5;
                    }
                }
            }
            else
            {
                // b_ij = b_ij^2 - 1.5
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        transformed[i, j] = Math.Pow(transformed[i, j], 2) - 1.5;
                    }
                }
            }

            DisplayMatrix(dataGridViewTransformed, transformed);
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Принудительно создаем столбцы и строки, если их нет
            if (dataGridViewOriginal.Columns.Count == 0)
            {
                dataGridViewOriginal.ColumnCount = 10;
            }
            if (dataGridViewOriginal.Rows.Count == 0)
            {
                dataGridViewOriginal.RowCount = 10;
            }

            // Настраиваем заголовки
            for (int i = 0; i < dataGridViewOriginal.Columns.Count && i < 10; i++)
            {
                dataGridViewOriginal.Columns[i].HeaderText = (i + 1).ToString();
                dataGridViewOriginal.Columns[i].Width = 40;
            }

            for (int i = 0; i < dataGridViewOriginal.Rows.Count && i < 10; i++)
            {
                dataGridViewOriginal.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
            dataGridViewOriginal.RowHeadersWidth = 50;

            // Для второго DataGridView
            if (dataGridViewTransformed.Columns.Count == 0)
            {
                dataGridViewTransformed.ColumnCount = 10;
            }
            if (dataGridViewTransformed.Rows.Count == 0)
            {
                dataGridViewTransformed.RowCount = 10;
            }

            for (int i = 0; i < dataGridViewTransformed.Columns.Count && i < 10; i++)
            {
                dataGridViewTransformed.Columns[i].HeaderText = (i + 1).ToString();
                dataGridViewTransformed.Columns[i].Width = 40;
            }

            for (int i = 0; i < dataGridViewTransformed.Rows.Count && i < 10; i++)
            {
                dataGridViewTransformed.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
            dataGridViewTransformed.RowHeadersWidth = 50;

            textBoxSum.Text = "";
        }
    }
}
