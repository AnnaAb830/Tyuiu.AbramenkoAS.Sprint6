namespace Tyuiu.AbramenkoAS.Sprint6.Task4.V22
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panelUsl_AAS = new Panel();
            buttonInfo_AAS = new Button();
            buttonSave_AAS = new Button();
            buttonResult_AAS = new Button();
            groupBoxVvod_AAS = new GroupBox();
            labelFinish_AAS = new Label();
            labelStart_AAS = new Label();
            textBoxFinish_AAS = new TextBox();
            textBoxStart_AAS = new TextBox();
            pictureBoxFx_AAS = new PictureBox();
            labelUsl_AAS = new Label();
            labelInfo_AAS = new Label();
            labelLine_AAS = new Label();
            labelVivod_AAS = new Label();
            textBoxRes_AAS = new TextBox();
            chartFx_AAS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelUsl_AAS.SuspendLayout();
            groupBoxVvod_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFx_AAS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFx_AAS).BeginInit();
            SuspendLayout();
            // 
            // panelUsl_AAS
            // 
            panelUsl_AAS.BorderStyle = BorderStyle.FixedSingle;
            panelUsl_AAS.Controls.Add(buttonInfo_AAS);
            panelUsl_AAS.Controls.Add(buttonSave_AAS);
            panelUsl_AAS.Controls.Add(buttonResult_AAS);
            panelUsl_AAS.Controls.Add(groupBoxVvod_AAS);
            panelUsl_AAS.Controls.Add(pictureBoxFx_AAS);
            panelUsl_AAS.Controls.Add(labelUsl_AAS);
            panelUsl_AAS.Controls.Add(labelInfo_AAS);
            panelUsl_AAS.Controls.Add(labelLine_AAS);
            panelUsl_AAS.Location = new Point(12, 12);
            panelUsl_AAS.Name = "panelUsl_AAS";
            panelUsl_AAS.Size = new Size(1254, 176);
            panelUsl_AAS.TabIndex = 0;
            // 
            // buttonInfo_AAS
            // 
            buttonInfo_AAS.BackColor = Color.LightPink;
            buttonInfo_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonInfo_AAS.Location = new Point(1149, 14);
            buttonInfo_AAS.Name = "buttonInfo_AAS";
            buttonInfo_AAS.Size = new Size(93, 70);
            buttonInfo_AAS.TabIndex = 7;
            buttonInfo_AAS.Text = "Справка";
            buttonInfo_AAS.UseVisualStyleBackColor = false;
            buttonInfo_AAS.Click += buttonInfo_AAS_Click;
            // 
            // buttonSave_AAS
            // 
            buttonSave_AAS.BackColor = Color.PaleTurquoise;
            buttonSave_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSave_AAS.Location = new Point(977, 14);
            buttonSave_AAS.Name = "buttonSave_AAS";
            buttonSave_AAS.Size = new Size(166, 70);
            buttonSave_AAS.TabIndex = 6;
            buttonSave_AAS.Text = "Сохранить";
            buttonSave_AAS.UseVisualStyleBackColor = false;
            buttonSave_AAS.Click += buttonSave_AAS_Click;
            // 
            // buttonResult_AAS
            // 
            buttonResult_AAS.BackColor = Color.PaleGreen;
            buttonResult_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonResult_AAS.Location = new Point(805, 13);
            buttonResult_AAS.Name = "buttonResult_AAS";
            buttonResult_AAS.Size = new Size(166, 70);
            buttonResult_AAS.TabIndex = 5;
            buttonResult_AAS.Text = "Выполнить";
            buttonResult_AAS.UseVisualStyleBackColor = false;
            buttonResult_AAS.Click += buttonResult_AAS_Click;
            // 
            // groupBoxVvod_AAS
            // 
            groupBoxVvod_AAS.Controls.Add(labelFinish_AAS);
            groupBoxVvod_AAS.Controls.Add(labelStart_AAS);
            groupBoxVvod_AAS.Controls.Add(textBoxFinish_AAS);
            groupBoxVvod_AAS.Controls.Add(textBoxStart_AAS);
            groupBoxVvod_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVvod_AAS.Location = new Point(521, 3);
            groupBoxVvod_AAS.Name = "groupBoxVvod_AAS";
            groupBoxVvod_AAS.Size = new Size(278, 104);
            groupBoxVvod_AAS.TabIndex = 4;
            groupBoxVvod_AAS.TabStop = false;
            groupBoxVvod_AAS.Text = "Ввод данных";
            // 
            // labelFinish_AAS
            // 
            labelFinish_AAS.AutoSize = true;
            labelFinish_AAS.Location = new Point(157, 42);
            labelFinish_AAS.Name = "labelFinish_AAS";
            labelFinish_AAS.Size = new Size(107, 23);
            labelFinish_AAS.TabIndex = 3;
            labelFinish_AAS.Text = "Конец шага:";
            // 
            // labelStart_AAS
            // 
            labelStart_AAS.AutoSize = true;
            labelStart_AAS.Location = new Point(19, 42);
            labelStart_AAS.Name = "labelStart_AAS";
            labelStart_AAS.Size = new Size(102, 23);
            labelStart_AAS.TabIndex = 2;
            labelStart_AAS.Text = "Старт шага:";
            // 
            // textBoxFinish_AAS
            // 
            textBoxFinish_AAS.Location = new Point(157, 68);
            textBoxFinish_AAS.Name = "textBoxFinish_AAS";
            textBoxFinish_AAS.Size = new Size(89, 30);
            textBoxFinish_AAS.TabIndex = 1;
            // 
            // textBoxStart_AAS
            // 
            textBoxStart_AAS.Location = new Point(19, 68);
            textBoxStart_AAS.Name = "textBoxStart_AAS";
            textBoxStart_AAS.Size = new Size(89, 30);
            textBoxStart_AAS.TabIndex = 0;
            // 
            // pictureBoxFx_AAS
            // 
            pictureBoxFx_AAS.Image = (Image)resources.GetObject("pictureBoxFx_AAS.Image");
            pictureBoxFx_AAS.Location = new Point(15, 119);
            pictureBoxFx_AAS.Name = "pictureBoxFx_AAS";
            pictureBoxFx_AAS.Size = new Size(361, 39);
            pictureBoxFx_AAS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFx_AAS.TabIndex = 3;
            pictureBoxFx_AAS.TabStop = false;
            // 
            // labelUsl_AAS
            // 
            labelUsl_AAS.Location = new Point(15, 64);
            labelUsl_AAS.Name = "labelUsl_AAS";
            labelUsl_AAS.Size = new Size(484, 43);
            labelUsl_AAS.TabIndex = 2;
            labelUsl_AAS.Text = "Протабулировать функцию F(x) на заданном диапазоне от -5 до 5. Результат вывесли в TextBox, построить график функции и сохранить в файл OutPutFileTask4V22.txt по нажатию кнопки.\r\n";
            // 
            // labelInfo_AAS
            // 
            labelInfo_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelInfo_AAS.Location = new Point(15, 22);
            labelInfo_AAS.Name = "labelInfo_AAS";
            labelInfo_AAS.Size = new Size(85, 25);
            labelInfo_AAS.TabIndex = 1;
            labelInfo_AAS.Text = "Условие";
            // 
            // labelLine_AAS
            // 
            labelLine_AAS.BorderStyle = BorderStyle.FixedSingle;
            labelLine_AAS.Location = new Point(15, 47);
            labelLine_AAS.Name = "labelLine_AAS";
            labelLine_AAS.Size = new Size(500, 2);
            labelLine_AAS.TabIndex = 0;
            // 
            // labelVivod_AAS
            // 
            labelVivod_AAS.AutoSize = true;
            labelVivod_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelVivod_AAS.Location = new Point(28, 203);
            labelVivod_AAS.Name = "labelVivod_AAS";
            labelVivod_AAS.Size = new Size(60, 23);
            labelVivod_AAS.TabIndex = 1;
            labelVivod_AAS.Text = "Вывод";
            // 
            // textBoxRes_AAS
            // 
            textBoxRes_AAS.BackColor = SystemColors.ButtonHighlight;
            textBoxRes_AAS.Location = new Point(26, 237);
            textBoxRes_AAS.Multiline = true;
            textBoxRes_AAS.Name = "textBoxRes_AAS";
            textBoxRes_AAS.ReadOnly = true;
            textBoxRes_AAS.ScrollBars = ScrollBars.Vertical;
            textBoxRes_AAS.Size = new Size(290, 380);
            textBoxRes_AAS.TabIndex = 2;
            // 
            // chartFx_AAS
            // 
            chartArea1.Name = "ChartArea1";
            chartFx_AAS.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFx_AAS.Legends.Add(legend1);
            chartFx_AAS.Location = new Point(357, 203);
            chartFx_AAS.Name = "chartFx_AAS";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFx_AAS.Series.Add(series1);
            chartFx_AAS.Size = new Size(909, 425);
            chartFx_AAS.TabIndex = 3;
            chartFx_AAS.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1282, 640);
            Controls.Add(chartFx_AAS);
            Controls.Add(textBoxRes_AAS);
            Controls.Add(labelVivod_AAS);
            Controls.Add(panelUsl_AAS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 22 | Абраменко А.С.";
            panelUsl_AAS.ResumeLayout(false);
            groupBoxVvod_AAS.ResumeLayout(false);
            groupBoxVvod_AAS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFx_AAS).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFx_AAS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelUsl_AAS;
        private Label labelUsl_AAS;
        private Label labelInfo_AAS;
        private Label labelLine_AAS;
        private PictureBox pictureBoxFx_AAS;
        private Button buttonResult_AAS;
        private GroupBox groupBoxVvod_AAS;
        private Label labelFinish_AAS;
        private Label labelStart_AAS;
        private TextBox textBoxFinish_AAS;
        private TextBox textBoxStart_AAS;
        private Button buttonInfo_AAS;
        private Button buttonSave_AAS;
        private Label labelVivod_AAS;
        private TextBox textBoxRes_AAS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFx_AAS;
    }
}
