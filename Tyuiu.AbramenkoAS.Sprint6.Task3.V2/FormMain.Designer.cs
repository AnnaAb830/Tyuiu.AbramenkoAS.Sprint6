namespace Tyuiu.AbramenkoAS.Sprint6.Task3.V2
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
            groupBoxData_AAS = new GroupBox();
            labelMatrix_AAS = new Label();
            labelText_AAS = new Label();
            dataGridViewInput_AAS = new DataGridView();
            groupBoxRes_AAS = new GroupBox();
            dataGridViewRes_AAS = new DataGridView();
            buttonInfo_AAS = new Button();
            buttonRes_AAS = new Button();
            groupBoxData_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_AAS).BeginInit();
            groupBoxRes_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_AAS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxData_AAS
            // 
            groupBoxData_AAS.Controls.Add(labelMatrix_AAS);
            groupBoxData_AAS.Controls.Add(labelText_AAS);
            groupBoxData_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxData_AAS.Location = new Point(12, 12);
            groupBoxData_AAS.Name = "groupBoxData_AAS";
            groupBoxData_AAS.Size = new Size(378, 415);
            groupBoxData_AAS.TabIndex = 0;
            groupBoxData_AAS.TabStop = false;
            groupBoxData_AAS.Text = "Условие";
            // 
            // labelMatrix_AAS
            // 
            labelMatrix_AAS.Location = new Point(26, 124);
            labelMatrix_AAS.Name = "labelMatrix_AAS";
            labelMatrix_AAS.Size = new Size(147, 152);
            labelMatrix_AAS.TabIndex = 1;
            labelMatrix_AAS.Text = "\r\n\r\n\r\n\r\n";
            // 
            // labelText_AAS
            // 
            labelText_AAS.Location = new Point(16, 35);
            labelText_AAS.Name = "labelText_AAS";
            labelText_AAS.Size = new Size(343, 104);
            labelText_AAS.TabIndex = 0;
            labelText_AAS.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в первой строке на 0. Результат вывести в DataGridView.";
            // 
            // dataGridViewInput_AAS
            // 
            dataGridViewInput_AAS.AllowUserToAddRows = false;
            dataGridViewInput_AAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput_AAS.Location = new Point(408, 55);
            dataGridViewInput_AAS.Name = "dataGridViewInput_AAS";
            dataGridViewInput_AAS.ReadOnly = true;
            dataGridViewInput_AAS.RowHeadersVisible = false;
            dataGridViewInput_AAS.RowHeadersWidth = 51;
            dataGridViewInput_AAS.Size = new Size(264, 233);
            dataGridViewInput_AAS.TabIndex = 1;
            // 
            // groupBoxRes_AAS
            // 
            groupBoxRes_AAS.Controls.Add(dataGridViewRes_AAS);
            groupBoxRes_AAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxRes_AAS.Location = new Point(687, 12);
            groupBoxRes_AAS.Name = "groupBoxRes_AAS";
            groupBoxRes_AAS.Size = new Size(432, 287);
            groupBoxRes_AAS.TabIndex = 2;
            groupBoxRes_AAS.TabStop = false;
            groupBoxRes_AAS.Text = "Результат";
            // 
            // dataGridViewRes_AAS
            // 
            dataGridViewRes_AAS.AllowUserToAddRows = false;
            dataGridViewRes_AAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRes_AAS.Location = new Point(87, 43);
            dataGridViewRes_AAS.Name = "dataGridViewRes_AAS";
            dataGridViewRes_AAS.ReadOnly = true;
            dataGridViewRes_AAS.RowHeadersVisible = false;
            dataGridViewRes_AAS.RowHeadersWidth = 51;
            dataGridViewRes_AAS.Size = new Size(254, 233);
            dataGridViewRes_AAS.TabIndex = 0;
            // 
            // buttonInfo_AAS
            // 
            buttonInfo_AAS.BackColor = Color.Silver;
            buttonInfo_AAS.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonInfo_AAS.ForeColor = Color.Black;
            buttonInfo_AAS.Location = new Point(866, 381);
            buttonInfo_AAS.Name = "buttonInfo_AAS";
            buttonInfo_AAS.Size = new Size(61, 50);
            buttonInfo_AAS.TabIndex = 3;
            buttonInfo_AAS.Text = "?";
            buttonInfo_AAS.UseVisualStyleBackColor = false;
            buttonInfo_AAS.Click += buttonInfo_AAS_Click;
            // 
            // buttonRes_AAS
            // 
            buttonRes_AAS.BackColor = Color.Silver;
            buttonRes_AAS.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonRes_AAS.Location = new Point(933, 381);
            buttonRes_AAS.Name = "buttonRes_AAS";
            buttonRes_AAS.Size = new Size(159, 50);
            buttonRes_AAS.TabIndex = 4;
            buttonRes_AAS.Text = "Выполнить";
            buttonRes_AAS.UseVisualStyleBackColor = false;
            buttonRes_AAS.Click += buttonRes_AAS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 439);
            Controls.Add(buttonRes_AAS);
            Controls.Add(buttonInfo_AAS);
            Controls.Add(groupBoxRes_AAS);
            Controls.Add(dataGridViewInput_AAS);
            Controls.Add(groupBoxData_AAS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 3 | Вариант 2 | Абраменко А.С.";
            Load += FormMain_Load;
            groupBoxData_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_AAS).EndInit();
            groupBoxRes_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_AAS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxData_AAS;
        private Label labelText_AAS;
        private Label labelMatrix_AAS;
        private DataGridView dataGridViewInput_AAS;
        private GroupBox groupBoxRes_AAS;
        private DataGridView dataGridViewRes_AAS;
        private Button buttonInfo_AAS;
        private Button buttonRes_AAS;
    }
}
