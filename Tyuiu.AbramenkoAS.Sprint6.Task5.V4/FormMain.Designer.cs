namespace Tyuiu.AbramenkoAS.Sprint6.Task5.V4
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxOne_AAS = new GroupBox();
            labelTask_AAS = new Label();
            labelLine_AAS = new Label();
            buttonResult_AAS = new Button();
            buttonFile_AAS = new Button();
            buttonInfo_AAS = new Button();
            dataGridViewResult_AAS = new DataGridView();
            groupBoxOut_AAS = new GroupBox();
            chartFunction_AAS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            groupBoxOne_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_AAS).BeginInit();
            groupBoxOut_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_AAS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxOne_AAS
            // 
            groupBoxOne_AAS.Controls.Add(labelTask_AAS);
            groupBoxOne_AAS.Controls.Add(labelLine_AAS);
            groupBoxOne_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxOne_AAS.Location = new Point(12, 12);
            groupBoxOne_AAS.Name = "groupBoxOne_AAS";
            groupBoxOne_AAS.Size = new Size(392, 114);
            groupBoxOne_AAS.TabIndex = 0;
            groupBoxOne_AAS.TabStop = false;
            groupBoxOne_AAS.Text = "Условие";
            // 
            // labelTask_AAS
            // 
            labelTask_AAS.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelTask_AAS.Location = new Point(6, 39);
            labelTask_AAS.Name = "labelTask_AAS";
            labelTask_AAS.Size = new Size(370, 68);
            labelTask_AAS.TabIndex = 1;
            labelTask_AAS.Text = "Прочитать данные из файла InPutFileTask5V4.txt. Вывести в dataGridView. Вывести все целые числа. \r\nПостроить диаграмму по этим значениям.\r\n";
            // 
            // labelLine_AAS
            // 
            labelLine_AAS.BorderStyle = BorderStyle.FixedSingle;
            labelLine_AAS.Location = new Point(6, 26);
            labelLine_AAS.Name = "labelLine_AAS";
            labelLine_AAS.Size = new Size(370, 2);
            labelLine_AAS.TabIndex = 0;
            // 
            // buttonResult_AAS
            // 
            buttonResult_AAS.BackColor = Color.PaleGreen;
            buttonResult_AAS.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonResult_AAS.Location = new Point(410, 24);
            buttonResult_AAS.Name = "buttonResult_AAS";
            buttonResult_AAS.Size = new Size(190, 95);
            buttonResult_AAS.TabIndex = 1;
            buttonResult_AAS.Text = "Выполнить";
            buttonResult_AAS.UseVisualStyleBackColor = false;
            buttonResult_AAS.Click += buttonResult_AAS_Click;
            // 
            // buttonFile_AAS
            // 
            buttonFile_AAS.BackColor = Color.PaleTurquoise;
            buttonFile_AAS.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonFile_AAS.Location = new Point(615, 24);
            buttonFile_AAS.Name = "buttonFile_AAS";
            buttonFile_AAS.Size = new Size(190, 95);
            buttonFile_AAS.TabIndex = 2;
            buttonFile_AAS.Text = "Открыть файл";
            buttonFile_AAS.UseVisualStyleBackColor = false;
            buttonFile_AAS.Click += buttonFile_AAS_Click;
            // 
            // buttonInfo_AAS
            // 
            buttonInfo_AAS.BackColor = Color.LightPink;
            buttonInfo_AAS.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonInfo_AAS.Location = new Point(811, 24);
            buttonInfo_AAS.Name = "buttonInfo_AAS";
            buttonInfo_AAS.Size = new Size(104, 95);
            buttonInfo_AAS.TabIndex = 3;
            buttonInfo_AAS.Text = "Справка";
            buttonInfo_AAS.UseVisualStyleBackColor = false;
            buttonInfo_AAS.Click += buttonInfo_AAS_Click;
            // 
            // dataGridViewResult_AAS
            // 
            dataGridViewResult_AAS.AllowUserToAddRows = false;
            dataGridViewResult_AAS.BackgroundColor = Color.LightGray;
            dataGridViewResult_AAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_AAS.ColumnHeadersVisible = false;
            dataGridViewResult_AAS.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewResult_AAS.Location = new Point(6, 26);
            dataGridViewResult_AAS.Name = "dataGridViewResult_AAS";
            dataGridViewResult_AAS.RowHeadersVisible = false;
            dataGridViewResult_AAS.RowHeadersWidth = 51;
            dataGridViewResult_AAS.ScrollBars = ScrollBars.Vertical;
            dataGridViewResult_AAS.Size = new Size(258, 410);
            dataGridViewResult_AAS.TabIndex = 4;
            // 
            // groupBoxOut_AAS
            // 
            groupBoxOut_AAS.Controls.Add(dataGridViewResult_AAS);
            groupBoxOut_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxOut_AAS.Location = new Point(12, 132);
            groupBoxOut_AAS.Name = "groupBoxOut_AAS";
            groupBoxOut_AAS.Size = new Size(270, 442);
            groupBoxOut_AAS.TabIndex = 5;
            groupBoxOut_AAS.TabStop = false;
            groupBoxOut_AAS.Text = "Вывод данных";
            // 
            // chartFunction_AAS
            // 
            chartArea2.Name = "ChartArea1";
            chartFunction_AAS.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartFunction_AAS.Legends.Add(legend2);
            chartFunction_AAS.Location = new Point(312, 145);
            chartFunction_AAS.Name = "chartFunction_AAS";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartFunction_AAS.Series.Add(series2);
            chartFunction_AAS.Size = new Size(603, 429);
            chartFunction_AAS.TabIndex = 6;
            chartFunction_AAS.Text = "chart1";
            // 
            // Column1
            // 
            Column1.HeaderText = "";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 50;
            // 
            // Column2
            // 
            Column2.HeaderText = "";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 50;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 586);
            Controls.Add(chartFunction_AAS);
            Controls.Add(groupBoxOut_AAS);
            Controls.Add(buttonInfo_AAS);
            Controls.Add(buttonFile_AAS);
            Controls.Add(buttonResult_AAS);
            Controls.Add(groupBoxOne_AAS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 4 | Абраменко А.С.";
            Load += Form1_Load;
            groupBoxOne_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_AAS).EndInit();
            groupBoxOut_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_AAS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxOne_AAS;
        private Label labelLine_AAS;
        private Label labelTask_AAS;
        private Button buttonResult_AAS;
        private Button buttonFile_AAS;
        private Button buttonInfo_AAS;
        private DataGridView dataGridViewResult_AAS;
        private GroupBox groupBoxOut_AAS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_AAS;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}
