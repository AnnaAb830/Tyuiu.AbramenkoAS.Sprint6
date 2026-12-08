using Tyuiu.AbramenkoAS.Sprint6.Task7.V13.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task7.V13
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string filePath = "";
        int[,] matrix;

        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void buttonOpenFile_AAS_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
                matrix = ds.GetMatrix(filePath);

                dataGridViewIn_AAS.Rows.Clear();
                dataGridViewIn_AAS.Columns.Clear();

                int rows = matrix.GetLength(0);
                int cols = matrix.GetLength(1);

                for (int j = 0; j < cols; j++)
                {
                    dataGridViewIn_AAS.Columns.Add("col" + j, "");
                }

                for (int i = 0; i < rows; i++)
                {
                    dataGridViewIn_AAS.Rows.Add();
                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewIn_AAS.Rows[i].Cells[j].Value = matrix[i, j].ToString();
                    }
                }
            }
        }

        private void buttonDone_AAS_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Сначала загрузите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int[,] resultMatrix = ds.GetMatrix(filePath);

            dataGridViewOut_AAS.Rows.Clear();
            dataGridViewOut_AAS.Columns.Clear();

            int rows = resultMatrix.GetLength(0);
            int cols = resultMatrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                dataGridViewOut_AAS.Columns.Add("col" + j, "");
            }

            for (int i = 0; i < rows; i++)
            {
                dataGridViewOut_AAS.Rows.Add();
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewOut_AAS.Rows[i].Cells[j].Value = resultMatrix[i, j].ToString();
                }
            }
        }

        private void buttonSave_AAS_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialog.FileName = "OutPutFileTask7.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string outPath = saveFileDialog.FileName;

                int rows = dataGridViewOut_AAS.RowCount;
                int cols = dataGridViewOut_AAS.ColumnCount;

                using (StreamWriter writer = new StreamWriter(outPath))
                {
                    for (int i = 0; i < rows; i++)
                    {
                        if (dataGridViewOut_AAS.Rows[i].IsNewRow) continue;

                        string[] rowElements = new string[cols];
                        for (int j = 0; j < cols; j++)
                        {
                            rowElements[j] = dataGridViewOut_AAS.Rows[i].Cells[j].Value.ToString();
                        }
                        writer.WriteLine(string.Join(";", rowElements));
                    }
                }
                MessageBox.Show("Файл успешно сохранен!", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_AAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнила студентка группы ИБКСб-26-1 Абраменко А.С.", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
