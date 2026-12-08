using Tyuiu.AbramenkoAS.Sprint6.Task6.V2.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.AbramenkoAS.Sprint6.Task6.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        string filePath = "";
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void buttonResult_AAS_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
                textBoxInput_AAS.Text = File.ReadAllText(filePath);
            }
        }

        private void buttonSave_AAS_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Сначала загрузите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataService ds = new DataService();

            textBoxOut_AAS.Text = ds.CollectTextFromFile(filePath);
        }

        private void buttonInfo_AAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнила студентка группы ИБКСб-26-1 Абраменко А.С.", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
