using Tyuiu.AbramenkoAS.Sprint6.Task0.V18.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task0.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void textBoxVarX_AAS_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != 8) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void buttonRes_AAS_Click(object sender, EventArgs e)
        {
            try
            {
                Tyuiu.AbramenkoAS.Sprint6.Task0.V18.Lib.DataService ds = new Tyuiu.AbramenkoAS.Sprint6.Task0.V18.Lib.DataService();

                int x = Convert.ToInt32(textBoxVarX_AAS.Text);

                textBoxResult_AAS.Text = Convert.ToString(ds.Calculate(x));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_ASS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнила студентка группы ИБКСб-26-1 Абраменко Анна Сергеевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
