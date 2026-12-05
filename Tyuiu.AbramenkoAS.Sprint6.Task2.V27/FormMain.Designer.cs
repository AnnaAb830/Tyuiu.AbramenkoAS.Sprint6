namespace Tyuiu.AbramenkoAS.Sprint6.Task2.V27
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
            groupBoxUsl_AAS = new GroupBox();
            pictureBoxFx_AAS = new PictureBox();
            labelUsl_AAS = new Label();
            groupBoxVvod_AAS = new GroupBox();
            labelEnd_AAS = new Label();
            labelStart_AAS = new Label();
            textBoxEnd_AAS = new TextBox();
            textBoxStart_AAS = new TextBox();
            groupBoxVivod_AAS = new GroupBox();
            chartFx_AAS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewFx_AAS = new DataGridView();
            ColumnX_AAS = new DataGridViewTextBoxColumn();
            ColumnEnd_AAS = new DataGridViewTextBoxColumn();
            buttonInfo_AAS = new Button();
            buttonRes_AAS = new Button();
            groupBoxUsl_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFx_AAS).BeginInit();
            groupBoxVvod_AAS.SuspendLayout();
            groupBoxVivod_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFx_AAS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFx_AAS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUsl_AAS
            // 
            groupBoxUsl_AAS.Controls.Add(pictureBoxFx_AAS);
            groupBoxUsl_AAS.Controls.Add(labelUsl_AAS);
            groupBoxUsl_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxUsl_AAS.Location = new Point(12, 12);
            groupBoxUsl_AAS.Name = "groupBoxUsl_AAS";
            groupBoxUsl_AAS.Size = new Size(679, 292);
            groupBoxUsl_AAS.TabIndex = 0;
            groupBoxUsl_AAS.TabStop = false;
            groupBoxUsl_AAS.Text = "Условие";
            // 
            // pictureBoxFx_AAS
            // 
            pictureBoxFx_AAS.Image = (Image)resources.GetObject("pictureBoxFx_AAS.Image");
            pictureBoxFx_AAS.Location = new Point(15, 133);
            pictureBoxFx_AAS.Name = "pictureBoxFx_AAS";
            pictureBoxFx_AAS.Size = new Size(476, 56);
            pictureBoxFx_AAS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFx_AAS.TabIndex = 1;
            pictureBoxFx_AAS.TabStop = false;
            // 
            // labelUsl_AAS
            // 
            labelUsl_AAS.Location = new Point(15, 52);
            labelUsl_AAS.Name = "labelUsl_AAS";
            labelUsl_AAS.Size = new Size(476, 63);
            labelUsl_AAS.TabIndex = 0;
            labelUsl_AAS.Text = "Протабулировать функцию F(x) на заданном диапазоне. Результат вывести в DataGridView и построить график функции.";
            // 
            // groupBoxVvod_AAS
            // 
            groupBoxVvod_AAS.Controls.Add(labelEnd_AAS);
            groupBoxVvod_AAS.Controls.Add(labelStart_AAS);
            groupBoxVvod_AAS.Controls.Add(textBoxEnd_AAS);
            groupBoxVvod_AAS.Controls.Add(textBoxStart_AAS);
            groupBoxVvod_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVvod_AAS.Location = new Point(12, 310);
            groupBoxVvod_AAS.Name = "groupBoxVvod_AAS";
            groupBoxVvod_AAS.Size = new Size(341, 114);
            groupBoxVvod_AAS.TabIndex = 1;
            groupBoxVvod_AAS.TabStop = false;
            groupBoxVvod_AAS.Text = "Ввод даннных";
            // 
            // labelEnd_AAS
            // 
            labelEnd_AAS.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelEnd_AAS.Location = new Point(177, 50);
            labelEnd_AAS.Name = "labelEnd_AAS";
            labelEnd_AAS.Size = new Size(120, 25);
            labelEnd_AAS.TabIndex = 3;
            labelEnd_AAS.Text = "Конец шага:";
            // 
            // labelStart_AAS
            // 
            labelStart_AAS.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelStart_AAS.Location = new Point(6, 50);
            labelStart_AAS.Name = "labelStart_AAS";
            labelStart_AAS.Size = new Size(118, 25);
            labelStart_AAS.TabIndex = 2;
            labelStart_AAS.Text = "Старт шага:";
            // 
            // textBoxEnd_AAS
            // 
            textBoxEnd_AAS.Location = new Point(177, 78);
            textBoxEnd_AAS.Name = "textBoxEnd_AAS";
            textBoxEnd_AAS.Size = new Size(120, 30);
            textBoxEnd_AAS.TabIndex = 1;
            // 
            // textBoxStart_AAS
            // 
            textBoxStart_AAS.Location = new Point(6, 78);
            textBoxStart_AAS.Name = "textBoxStart_AAS";
            textBoxStart_AAS.Size = new Size(122, 30);
            textBoxStart_AAS.TabIndex = 0;
            // 
            // groupBoxVivod_AAS
            // 
            groupBoxVivod_AAS.Controls.Add(chartFx_AAS);
            groupBoxVivod_AAS.Controls.Add(dataGridViewFx_AAS);
            groupBoxVivod_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVivod_AAS.Location = new Point(697, 12);
            groupBoxVivod_AAS.Name = "groupBoxVivod_AAS";
            groupBoxVivod_AAS.Size = new Size(623, 412);
            groupBoxVivod_AAS.TabIndex = 2;
            groupBoxVivod_AAS.TabStop = false;
            groupBoxVivod_AAS.Text = "Вывод данных";
            // 
            // chartFx_AAS
            // 
            chartArea1.AxisX.Title = "x";
            chartArea1.AxisY.Title = "y";
            chartArea1.Name = "ChartArea1";
            chartFx_AAS.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chartFx_AAS.Legends.Add(legend1);
            chartFx_AAS.Location = new Point(316, 29);
            chartFx_AAS.Name = "chartFx_AAS";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFx_AAS.Series.Add(series1);
            chartFx_AAS.Size = new Size(301, 263);
            chartFx_AAS.TabIndex = 1;
            chartFx_AAS.Text = "chart1";
            // 
            // dataGridViewFx_AAS
            // 
            dataGridViewFx_AAS.BackgroundColor = Color.Silver;
            dataGridViewFx_AAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFx_AAS.Columns.AddRange(new DataGridViewColumn[] { ColumnX_AAS, ColumnEnd_AAS });
            dataGridViewFx_AAS.GridColor = Color.DarkGray;
            dataGridViewFx_AAS.Location = new Point(18, 29);
            dataGridViewFx_AAS.Name = "dataGridViewFx_AAS";
            dataGridViewFx_AAS.RowHeadersVisible = false;
            dataGridViewFx_AAS.RowHeadersWidth = 51;
            dataGridViewFx_AAS.ScrollBars = ScrollBars.Vertical;
            dataGridViewFx_AAS.Size = new Size(292, 263);
            dataGridViewFx_AAS.TabIndex = 0;
            // 
            // ColumnX_AAS
            // 
            ColumnX_AAS.HeaderText = "X";
            ColumnX_AAS.MinimumWidth = 6;
            ColumnX_AAS.Name = "ColumnX_AAS";
            ColumnX_AAS.Width = 125;
            // 
            // ColumnEnd_AAS
            // 
            ColumnEnd_AAS.HeaderText = "F(x)";
            ColumnEnd_AAS.MinimumWidth = 6;
            ColumnEnd_AAS.Name = "ColumnEnd_AAS";
            ColumnEnd_AAS.Width = 125;
            // 
            // buttonInfo_AAS
            // 
            buttonInfo_AAS.BackColor = Color.PaleTurquoise;
            buttonInfo_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonInfo_AAS.Location = new Point(359, 321);
            buttonInfo_AAS.Name = "buttonInfo_AAS";
            buttonInfo_AAS.Size = new Size(110, 103);
            buttonInfo_AAS.TabIndex = 3;
            buttonInfo_AAS.Text = "Справка";
            buttonInfo_AAS.UseVisualStyleBackColor = false;
            buttonInfo_AAS.Click += buttonInfo_AAS_Click;
            // 
            // buttonRes_AAS
            // 
            buttonRes_AAS.BackColor = Color.Gray;
            buttonRes_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonRes_AAS.Location = new Point(475, 321);
            buttonRes_AAS.Name = "buttonRes_AAS";
            buttonRes_AAS.Size = new Size(216, 103);
            buttonRes_AAS.TabIndex = 4;
            buttonRes_AAS.Text = "Выполнить";
            buttonRes_AAS.UseVisualStyleBackColor = false;
            buttonRes_AAS.Click += buttonRes_AAS_Click;
            buttonRes_AAS.MouseEnter += ButtonRes_AAS_MouseEnter;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1332, 436);
            Controls.Add(buttonRes_AAS);
            Controls.Add(buttonInfo_AAS);
            Controls.Add(groupBoxVivod_AAS);
            Controls.Add(groupBoxVvod_AAS);
            Controls.Add(groupBoxUsl_AAS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 27 | Абраменко А.С.";
            groupBoxUsl_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxFx_AAS).EndInit();
            groupBoxVvod_AAS.ResumeLayout(false);
            groupBoxVvod_AAS.PerformLayout();
            groupBoxVivod_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFx_AAS).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFx_AAS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUsl_AAS;
        private GroupBox groupBoxVvod_AAS;
        private Label labelUsl_AAS;
        private GroupBox groupBoxVivod_AAS;
        private PictureBox pictureBoxFx_AAS;
        private TextBox textBoxEnd_AAS;
        private TextBox textBoxStart_AAS;
        private Label labelEnd_AAS;
        private Label labelStart_AAS;
        private Button buttonInfo_AAS;
        private Button buttonRes_AAS;
        private DataGridView dataGridViewFx_AAS;
        private DataGridViewTextBoxColumn ColumnX_AAS;
        private DataGridViewTextBoxColumn ColumnEnd_AAS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFx_AAS;
    }
}
