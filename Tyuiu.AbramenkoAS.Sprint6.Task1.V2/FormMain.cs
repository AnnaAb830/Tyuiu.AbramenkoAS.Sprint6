using Tyuiu.AbramenkoAS.Sprint6.Task1.V2.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.AbramenkoAS.Sprint6.Task1.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonInfo_AAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студентка группы ИБКСб-26-1 Абраменко Анна Сергеевна");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_AAS.Text);

                int stopStep = Convert.ToInt32(textBoxFinish_AAS.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxRes_AAS.Text = "";

                textBoxRes_AAS.AppendText("+" + new string('-', 10) + "+" + new string('-', 10) + "+" + Environment.NewLine);
                textBoxRes_AAS.AppendText("|    X     |   F(x)   |" + Environment.NewLine);
                textBoxRes_AAS.AppendText("+" + new string('-', 10) + "+" + new string('-', 10) + "+" + Environment.NewLine);

                for (int i = 0; i < valueArray.Length; i++)
                {
                    string strLine = String.Format("| {0,5:d}    | {1,6:f2}   |", startStep + i, valueArray[i]);
                    textBoxRes_AAS.AppendText(strLine + Environment.NewLine);
                }

                textBoxRes_AAS.AppendText("+" + new string('-', 10) + "+" + new string('-', 10) + "+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные! Введите целые числа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
