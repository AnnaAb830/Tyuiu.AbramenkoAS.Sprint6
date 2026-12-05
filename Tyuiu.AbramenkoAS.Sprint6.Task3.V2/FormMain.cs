using Tyuiu.AbramenkoAS.Sprint6.Task3.V2.Lib;

namespace Tyuiu.AbramenkoAS.Sprint6.Task3.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        int[,] mtrx = new int[,] {
            { -12, -4, -20, 5, -5 },
            { 2, 15, 1, -20, 7 },
            { 15, -15, 2, 11, 5 },
            { -19, -9, 16, 0, 1 },
            { 17, 16, 5, 12, -8 }
        };
        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewInput_AAS.RowCount = 5;
            dataGridViewInput_AAS.ColumnCount = 5;

            for (int i = 0; i < 5; i++)
            {
                dataGridViewInput_AAS.Columns[i].Width = 40;
            }

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    dataGridViewInput_AAS.Rows[i].Cells[j].Value = mtrx[i, j].ToString();
                }
            }
        }

        private void buttonRes_AAS_Click(object sender, EventArgs e)
        {
            int[,] resultMatrix = ds.Calculate(mtrx);

            dataGridViewRes_AAS.RowCount = 5;
            dataGridViewRes_AAS.ColumnCount = 5;
            for (int i = 0; i < 5; i++)
            {
                dataGridViewRes_AAS.Columns[i].Width = 40;
            }

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    dataGridViewRes_AAS.Rows[i].Cells[j].Value = resultMatrix[i, j].ToString();
                }
            }
        }

        private void buttonInfo_AAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студентка группы ИБКСб-26-1 Абраменко А.С.");
        }
    }
}
