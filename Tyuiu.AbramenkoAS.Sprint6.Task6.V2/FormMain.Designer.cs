namespace Tyuiu.AbramenkoAS.Sprint6.Task6.V2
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxOne_AAS = new GroupBox();
            labelTask_AAS = new Label();
            buttonResult_AAS = new Button();
            buttonSave_AAS = new Button();
            buttonInfo_AAS = new Button();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            textBoxInput_AAS = new TextBox();
            groupBoxInput_AAS = new GroupBox();
            groupBoxOut_AAS = new GroupBox();
            textBoxOut_AAS = new TextBox();
            groupBoxOne_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            groupBoxInput_AAS.SuspendLayout();
            groupBoxOut_AAS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxOne_AAS
            // 
            groupBoxOne_AAS.Controls.Add(labelTask_AAS);
            groupBoxOne_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxOne_AAS.Location = new Point(12, 12);
            groupBoxOne_AAS.Name = "groupBoxOne_AAS";
            groupBoxOne_AAS.Size = new Size(455, 138);
            groupBoxOne_AAS.TabIndex = 0;
            groupBoxOne_AAS.TabStop = false;
            groupBoxOne_AAS.Text = "Условие";
            // 
            // labelTask_AAS
            // 
            labelTask_AAS.Location = new Point(6, 26);
            labelTask_AAS.Name = "labelTask_AAS";
            labelTask_AAS.Size = new Size(428, 105);
            labelTask_AAS.TabIndex = 0;
            labelTask_AAS.Text = "Дан файл InPutFileTask6V2.txt который может находится в любом месте на диске. \r\nВывести второе слово каждой строки в результирующею строку и вывести ее в textBoxOut.\r\n";
            // 
            // buttonResult_AAS
            // 
            buttonResult_AAS.BackColor = Color.PaleGreen;
            buttonResult_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonResult_AAS.Location = new Point(473, 28);
            buttonResult_AAS.Name = "buttonResult_AAS";
            buttonResult_AAS.Size = new Size(167, 77);
            buttonResult_AAS.TabIndex = 1;
            buttonResult_AAS.Text = "Загрузить файл";
            buttonResult_AAS.UseVisualStyleBackColor = false;
            buttonResult_AAS.Click += buttonResult_AAS_Click;
            // 
            // buttonSave_AAS
            // 
            buttonSave_AAS.BackColor = Color.PaleTurquoise;
            buttonSave_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSave_AAS.Location = new Point(646, 28);
            buttonSave_AAS.Name = "buttonSave_AAS";
            buttonSave_AAS.Size = new Size(167, 77);
            buttonSave_AAS.TabIndex = 2;
            buttonSave_AAS.Text = "Выполнить";
            buttonSave_AAS.UseVisualStyleBackColor = false;
            buttonSave_AAS.Click += buttonSave_AAS_Click;
            // 
            // buttonInfo_AAS
            // 
            buttonInfo_AAS.BackColor = Color.RosyBrown;
            buttonInfo_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonInfo_AAS.Location = new Point(819, 28);
            buttonInfo_AAS.Name = "buttonInfo_AAS";
            buttonInfo_AAS.Size = new Size(95, 77);
            buttonInfo_AAS.TabIndex = 3;
            buttonInfo_AAS.Text = "Справка";
            buttonInfo_AAS.UseVisualStyleBackColor = false;
            buttonInfo_AAS.Click += buttonInfo_AAS_Click;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(82, 225);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(115, 87);
            chart1.TabIndex = 4;
            chart1.Text = "chart1";
            // 
            // textBoxInput_AAS
            // 
            textBoxInput_AAS.Location = new Point(6, 26);
            textBoxInput_AAS.Multiline = true;
            textBoxInput_AAS.Name = "textBoxInput_AAS";
            textBoxInput_AAS.ReadOnly = true;
            textBoxInput_AAS.ScrollBars = ScrollBars.Vertical;
            textBoxInput_AAS.Size = new Size(428, 281);
            textBoxInput_AAS.TabIndex = 5;
            // 
            // groupBoxInput_AAS
            // 
            groupBoxInput_AAS.Controls.Add(textBoxInput_AAS);
            groupBoxInput_AAS.Location = new Point(12, 156);
            groupBoxInput_AAS.Name = "groupBoxInput_AAS";
            groupBoxInput_AAS.Size = new Size(455, 307);
            groupBoxInput_AAS.TabIndex = 6;
            groupBoxInput_AAS.TabStop = false;
            groupBoxInput_AAS.Text = "Ввод данных";
            // 
            // groupBoxOut_AAS
            // 
            groupBoxOut_AAS.Controls.Add(textBoxOut_AAS);
            groupBoxOut_AAS.Location = new Point(473, 156);
            groupBoxOut_AAS.Name = "groupBoxOut_AAS";
            groupBoxOut_AAS.Size = new Size(441, 307);
            groupBoxOut_AAS.TabIndex = 7;
            groupBoxOut_AAS.TabStop = false;
            groupBoxOut_AAS.Text = "Вывод данных";
            // 
            // textBoxOut_AAS
            // 
            textBoxOut_AAS.Location = new Point(6, 26);
            textBoxOut_AAS.Multiline = true;
            textBoxOut_AAS.Name = "textBoxOut_AAS";
            textBoxOut_AAS.ReadOnly = true;
            textBoxOut_AAS.ScrollBars = ScrollBars.Vertical;
            textBoxOut_AAS.Size = new Size(429, 280);
            textBoxOut_AAS.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 474);
            Controls.Add(groupBoxOut_AAS);
            Controls.Add(groupBoxInput_AAS);
            Controls.Add(chart1);
            Controls.Add(buttonInfo_AAS);
            Controls.Add(buttonSave_AAS);
            Controls.Add(buttonResult_AAS);
            Controls.Add(groupBoxOne_AAS);
            Name = "FormMain";
            Text = "Form1";
            Load += Form1_Load;
            groupBoxOne_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            groupBoxInput_AAS.ResumeLayout(false);
            groupBoxInput_AAS.PerformLayout();
            groupBoxOut_AAS.ResumeLayout(false);
            groupBoxOut_AAS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxOne_AAS;
        private Label labelTask_AAS;
        private Button buttonResult_AAS;
        private Button buttonSave_AAS;
        private Button buttonInfo_AAS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private TextBox textBoxInput_AAS;
        private GroupBox groupBoxInput_AAS;
        private GroupBox groupBoxOut_AAS;
        private TextBox textBoxOut_AAS;
    }
}
