namespace WinFormsApp2 //Земзем Амин Мурадович
{
    public partial class Form1 : Form 
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Обработчик кнопки button1
        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, final;

            // Проверка ввода числа в textBox1
            if (!double.TryParse(textBox1.Text, out x))
            {
                MessageBox.Show($"Неверный формат числа {textBox1.Text}!");
                return;
            }

            // Проверка ввода числа в textBox2
            if (!double.TryParse(textBox2.Text, out y))
            {
                MessageBox.Show($"Неверный формат числа {textBox2.Text}!");
                return;
            }


            final = (5 * Math.Sin(x) + 3 * y) * 2;

            label2.Text = final.ToString();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}