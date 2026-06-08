using System;
using System.Windows.Forms;

namespace Lab11_ListBox_EvenNumbers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (listBoxNumbers.Items.Count > 0)
            {
                listBoxNumbers.SelectedIndex = 0;
            }
            labelResult.Text = "Оберіть рядок та натисніть кнопку";
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (listBoxNumbers.SelectedIndex == -1)
            {
                MessageBox.Show("Будь ласка, виберіть рядок зі списку!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedLine = listBoxNumbers.SelectedItem.ToString();

            string[] numbers = selectedLine.Split(new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            int evenCount = 0;

            foreach (string numStr in numbers)
            {
                if (int.TryParse(numStr, out int number))
                {
                    if (number % 2 == 0)
                    {
                        evenCount++;
                    }
                }
            }

            labelResult.Text = $"Кількість парних чисел: {evenCount}";
            labelResult.ForeColor = System.Drawing.Color.Green;

            labelInfo.Text = $"Всього чисел: {numbers.Length}, парних: {evenCount}";
            labelInfo.ForeColor = System.Drawing.Color.Blue;
        }

        private void listBoxNumbers_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonCalculate_Click(sender, e);
        }
    }
}