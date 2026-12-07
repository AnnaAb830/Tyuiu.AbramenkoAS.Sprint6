using Tyuiu.AbramenkoAS.Sprint6.Task5.V4.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task5.V4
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

        private void buttonResult_AAS_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"C:\DataSprint6\InPutDataFileTask5V4.txt";

                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл не найден по указанному пути!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataService ds = new DataService();
                double[] numsMass = ds.LoadFromDataFile(path);

                dataGridViewResult_AAS.Rows.Clear();
                chartFunction_AAS.Series[0].Points.Clear();

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewResult_AAS.Rows.Add(Convert.ToString(i + 1), Convert.ToString(numsMass[i]));

                    chartFunction_AAS.Series[0].Points.AddXY(i + 1, numsMass[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonFile_AAS_Click(object sender, EventArgs e)
        {
            string path = @"C:\DataSprint6\InPutDataFileTask5V4.txt";

            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonInfo_AAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студентка группы ИБКСб-26-1 Абраменко А.С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
