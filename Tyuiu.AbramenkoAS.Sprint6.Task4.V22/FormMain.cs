using Tyuiu.AbramenkoAS.Sprint6.Task4.V22.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task4.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonResult_AAS_Click(object sender, EventArgs e)
        {
            try
            {

                int startStep = Convert.ToInt32(textBoxStart_AAS.Text);
                int stopStep = Convert.ToInt32(textBoxFinish_AAS.Text);

                DataService ds = new DataService();
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxRes_AAS.Text = "";
                chartFx_AAS.Series[0].Points.Clear();

                for (int i = 0; i < valueArray.Length; i++)
                {
                    textBoxRes_AAS.AppendText(valueArray[i].ToString() + Environment.NewLine);

                    chartFx_AAS.Series[0].Points.AddXY(startStep + i, valueArray[i]);
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_AAS_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $"{Directory.GetCurrentDirectory()}\\OutPutFileTask4V22.txt";

                File.WriteAllText(path, textBoxRes_AAS.Text);

                DialogResult dialogResult = MessageBox.Show($"Файл {path} сохранен успешно!\nОткрыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonInfo_AAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студентка группы ИБКСб-26-1 Абраменко А.С.");
        }
    }
}
