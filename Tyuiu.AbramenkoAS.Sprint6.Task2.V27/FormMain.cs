using Tyuiu.AbramenkoAS.Sprint6.Task2.V27.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task2.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void ButtonRes_AAS_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Red;
        }


        private void ButtonRes_AAS_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Green;
        }

        private void buttonInfo_AAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студентка группы ИБКСб-26-1 Абраменко Анна Сергеевна");
        }

        private void buttonRes_AAS_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_AAS.Text);
                int stopStep = Convert.ToInt32(textBoxEnd_AAS.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                this.dataGridViewFx_AAS.Rows.Clear();
                this.chartFx_AAS.Series[0].Points.Clear();
                this.chartFx_AAS.Titles.Clear();

                this.chartFx_AAS.Titles.Add("График функции F(x)");
                this.chartFx_AAS.ChartAreas[0].AxisX.Title = "x";
                this.chartFx_AAS.ChartAreas[0].AxisY.Title = "y";

                for (int i = 0; i < valueArray.Length; i++)
                {
                    this.dataGridViewFx_AAS.Rows.Add(startStep.ToString(), valueArray[i].ToString());

                    this.chartFx_AAS.Series[0].Points.AddXY(startStep, valueArray[i]);

                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные! Введите целые числа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
