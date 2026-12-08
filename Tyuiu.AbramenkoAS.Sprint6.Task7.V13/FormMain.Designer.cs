namespace Tyuiu.AbramenkoAS.Sprint6.Task7.V13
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
            buttonOpenFile_AAS = new Button();
            buttonDone_AAS = new Button();
            buttonSave_AAS = new Button();
            buttonelp_AAS = new Button();
            groupBoxIn_AAS = new GroupBox();
            dataGridViewIn_AAS = new DataGridView();
            groupBoxOut_AAS = new GroupBox();
            dataGridViewOut_AAS = new DataGridView();
            groupBoxIn_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_AAS).BeginInit();
            groupBoxOut_AAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_AAS).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile_AAS
            // 
            buttonOpenFile_AAS.BackColor = Color.LemonChiffon;
            buttonOpenFile_AAS.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonOpenFile_AAS.Location = new Point(28, 14);
            buttonOpenFile_AAS.Name = "buttonOpenFile_AAS";
            buttonOpenFile_AAS.Size = new Size(140, 77);
            buttonOpenFile_AAS.TabIndex = 0;
            buttonOpenFile_AAS.Text = "Загрузить файл";
            buttonOpenFile_AAS.UseVisualStyleBackColor = false;
            buttonOpenFile_AAS.Click += buttonOpenFile_AAS_Click;
            // 
            // buttonDone_AAS
            // 
            buttonDone_AAS.BackColor = Color.PaleTurquoise;
            buttonDone_AAS.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonDone_AAS.Location = new Point(185, 15);
            buttonDone_AAS.Name = "buttonDone_AAS";
            buttonDone_AAS.Size = new Size(140, 76);
            buttonDone_AAS.TabIndex = 1;
            buttonDone_AAS.Text = "Выполнить";
            buttonDone_AAS.UseVisualStyleBackColor = false;
            buttonDone_AAS.Click += buttonDone_AAS_Click;
            // 
            // buttonSave_AAS
            // 
            buttonSave_AAS.BackColor = Color.PaleGreen;
            buttonSave_AAS.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonSave_AAS.Location = new Point(341, 15);
            buttonSave_AAS.Name = "buttonSave_AAS";
            buttonSave_AAS.Size = new Size(140, 76);
            buttonSave_AAS.TabIndex = 2;
            buttonSave_AAS.Text = "Сохранить файл";
            buttonSave_AAS.UseVisualStyleBackColor = false;
            buttonSave_AAS.Click += buttonSave_AAS_Click;
            // 
            // buttonelp_AAS
            // 
            buttonelp_AAS.BackColor = Color.Pink;
            buttonelp_AAS.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonelp_AAS.Location = new Point(895, 14);
            buttonelp_AAS.Name = "buttonelp_AAS";
            buttonelp_AAS.Size = new Size(90, 76);
            buttonelp_AAS.TabIndex = 3;
            buttonelp_AAS.Text = "Справка";
            buttonelp_AAS.UseVisualStyleBackColor = false;
            buttonelp_AAS.Click += buttonHelp_AAS_Click;
            // 
            // groupBoxIn_AAS
            // 
            groupBoxIn_AAS.Controls.Add(dataGridViewIn_AAS);
            groupBoxIn_AAS.Location = new Point(12, 97);
            groupBoxIn_AAS.Name = "groupBoxIn_AAS";
            groupBoxIn_AAS.Size = new Size(469, 435);
            groupBoxIn_AAS.TabIndex = 4;
            groupBoxIn_AAS.TabStop = false;
            groupBoxIn_AAS.Text = "Ввод данных";
            // 
            // dataGridViewIn_AAS
            // 
            dataGridViewIn_AAS.AllowUserToAddRows = false;
            dataGridViewIn_AAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_AAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_AAS.Location = new Point(16, 26);
            dataGridViewIn_AAS.Name = "dataGridViewIn_AAS";
            dataGridViewIn_AAS.ReadOnly = true;
            dataGridViewIn_AAS.RowHeadersVisible = false;
            dataGridViewIn_AAS.RowHeadersWidth = 51;
            dataGridViewIn_AAS.ScrollBars = ScrollBars.Vertical;
            dataGridViewIn_AAS.Size = new Size(428, 392);
            dataGridViewIn_AAS.TabIndex = 0;
            // 
            // groupBoxOut_AAS
            // 
            groupBoxOut_AAS.Controls.Add(dataGridViewOut_AAS);
            groupBoxOut_AAS.Location = new Point(487, 97);
            groupBoxOut_AAS.Name = "groupBoxOut_AAS";
            groupBoxOut_AAS.Size = new Size(498, 435);
            groupBoxOut_AAS.TabIndex = 5;
            groupBoxOut_AAS.TabStop = false;
            groupBoxOut_AAS.Text = "Вывод данных";
            // 
            // dataGridViewOut_AAS
            // 
            dataGridViewOut_AAS.AllowUserToAddRows = false;
            dataGridViewOut_AAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_AAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_AAS.Location = new Point(15, 26);
            dataGridViewOut_AAS.Name = "dataGridViewOut_AAS";
            dataGridViewOut_AAS.ReadOnly = true;
            dataGridViewOut_AAS.RowHeadersVisible = false;
            dataGridViewOut_AAS.RowHeadersWidth = 51;
            dataGridViewOut_AAS.ScrollBars = ScrollBars.Vertical;
            dataGridViewOut_AAS.Size = new Size(455, 392);
            dataGridViewOut_AAS.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1003, 544);
            Controls.Add(groupBoxOut_AAS);
            Controls.Add(groupBoxIn_AAS);
            Controls.Add(buttonelp_AAS);
            Controls.Add(buttonSave_AAS);
            Controls.Add(buttonDone_AAS);
            Controls.Add(buttonOpenFile_AAS);
            Name = "FormMain";
            Text = "Form1";
            Load += Form1_Load;
            groupBoxIn_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_AAS).EndInit();
            groupBoxOut_AAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_AAS).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpenFile_AAS;
        private Button buttonDone_AAS;
        private Button buttonSave_AAS;
        private Button buttonelp_AAS;
        private GroupBox groupBoxIn_AAS;
        private DataGridView dataGridViewIn_AAS;
        private GroupBox groupBoxOut_AAS;
        private DataGridView dataGridViewOut_AAS;
    }
}
