namespace Tyuiu.AbramenkoAS.Sprint6.Task0.V18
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
            labelX_AAS = new Label();
            labelText_AAS = new Label();
            pictureBoxFormula_AAS = new PictureBox();
            buttonRes_AAS = new Button();
            textBoxVarX_AAS = new TextBox();
            textBoxResult_AAS = new TextBox();
            groupBoxText_AAS = new GroupBox();
            groupBoxInput_AAS = new GroupBox();
            groupBoxOutput_AAS = new GroupBox();
            labelRes_AAS = new Label();
            buttonHelp_ASS = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_AAS).BeginInit();
            groupBoxText_AAS.SuspendLayout();
            groupBoxInput_AAS.SuspendLayout();
            groupBoxOutput_AAS.SuspendLayout();
            SuspendLayout();
            // 
            // labelX_AAS
            // 
            labelX_AAS.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelX_AAS.Location = new Point(20, 97);
            labelX_AAS.Name = "labelX_AAS";
            labelX_AAS.Size = new Size(149, 42);
            labelX_AAS.TabIndex = 0;
            labelX_AAS.Text = "Переменная X";
            // 
            // labelText_AAS
            // 
            labelText_AAS.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelText_AAS.Location = new Point(20, 68);
            labelText_AAS.Name = "labelText_AAS";
            labelText_AAS.Size = new Size(364, 98);
            labelText_AAS.TabIndex = 1;
            labelText_AAS.Text = "Вычислить выражение по формуле";
            // 
            // pictureBoxFormula_AAS
            // 
            pictureBoxFormula_AAS.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxFormula_AAS.Image = (Image)resources.GetObject("pictureBoxFormula_AAS.Image");
            pictureBoxFormula_AAS.Location = new Point(708, 68);
            pictureBoxFormula_AAS.Name = "pictureBoxFormula_AAS";
            pictureBoxFormula_AAS.Size = new Size(254, 140);
            pictureBoxFormula_AAS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula_AAS.TabIndex = 2;
            pictureBoxFormula_AAS.TabStop = false;
            // 
            // buttonRes_AAS
            // 
            buttonRes_AAS.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonRes_AAS.Location = new Point(881, 596);
            buttonRes_AAS.Name = "buttonRes_AAS";
            buttonRes_AAS.Size = new Size(222, 76);
            buttonRes_AAS.TabIndex = 3;
            buttonRes_AAS.Text = "Выполнить";
            buttonRes_AAS.UseVisualStyleBackColor = true;
            buttonRes_AAS.Click += buttonRes_AAS_Click;
            // 
            // textBoxVarX_AAS
            // 
            textBoxVarX_AAS.Location = new Point(20, 140);
            textBoxVarX_AAS.Name = "textBoxVarX_AAS";
            textBoxVarX_AAS.Size = new Size(138, 38);
            textBoxVarX_AAS.TabIndex = 4;
            textBoxVarX_AAS.TextChanged += textBox1_TextChanged;
            textBoxVarX_AAS.KeyPress += textBoxVarX_AAS_KeyPress;
            // 
            // textBoxResult_AAS
            // 
            textBoxResult_AAS.Location = new Point(21, 140);
            textBoxResult_AAS.Name = "textBoxResult_AAS";
            textBoxResult_AAS.Size = new Size(125, 38);
            textBoxResult_AAS.TabIndex = 5;
            // 
            // groupBoxText_AAS
            // 
            groupBoxText_AAS.Controls.Add(pictureBoxFormula_AAS);
            groupBoxText_AAS.Controls.Add(labelText_AAS);
            groupBoxText_AAS.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxText_AAS.Location = new Point(36, 45);
            groupBoxText_AAS.Name = "groupBoxText_AAS";
            groupBoxText_AAS.Size = new Size(1067, 326);
            groupBoxText_AAS.TabIndex = 6;
            groupBoxText_AAS.TabStop = false;
            groupBoxText_AAS.Text = "Условие";
            // 
            // groupBoxInput_AAS
            // 
            groupBoxInput_AAS.Controls.Add(labelX_AAS);
            groupBoxInput_AAS.Controls.Add(textBoxVarX_AAS);
            groupBoxInput_AAS.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxInput_AAS.Location = new Point(36, 396);
            groupBoxInput_AAS.Name = "groupBoxInput_AAS";
            groupBoxInput_AAS.Size = new Size(399, 194);
            groupBoxInput_AAS.TabIndex = 7;
            groupBoxInput_AAS.TabStop = false;
            groupBoxInput_AAS.Text = "Ввод данных";
            // 
            // groupBoxOutput_AAS
            // 
            groupBoxOutput_AAS.Controls.Add(labelRes_AAS);
            groupBoxOutput_AAS.Controls.Add(textBoxResult_AAS);
            groupBoxOutput_AAS.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxOutput_AAS.Location = new Point(458, 396);
            groupBoxOutput_AAS.Name = "groupBoxOutput_AAS";
            groupBoxOutput_AAS.Size = new Size(645, 194);
            groupBoxOutput_AAS.TabIndex = 8;
            groupBoxOutput_AAS.TabStop = false;
            groupBoxOutput_AAS.Text = "Вывод данных";
            // 
            // labelRes_AAS
            // 
            labelRes_AAS.AutoSize = true;
            labelRes_AAS.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelRes_AAS.Location = new Point(21, 97);
            labelRes_AAS.Name = "labelRes_AAS";
            labelRes_AAS.Size = new Size(99, 28);
            labelRes_AAS.TabIndex = 6;
            labelRes_AAS.Text = "Результат";
            labelRes_AAS.Click += label3_Click;
            // 
            // buttonHelp_ASS
            // 
            buttonHelp_ASS.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonHelp_ASS.Location = new Point(782, 596);
            buttonHelp_ASS.Name = "buttonHelp_ASS";
            buttonHelp_ASS.Size = new Size(93, 76);
            buttonHelp_ASS.TabIndex = 9;
            buttonHelp_ASS.Text = "?";
            buttonHelp_ASS.UseVisualStyleBackColor = true;
            buttonHelp_ASS.Click += buttonHelp_ASS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1139, 699);
            Controls.Add(buttonHelp_ASS);
            Controls.Add(groupBoxOutput_AAS);
            Controls.Add(groupBoxInput_AAS);
            Controls.Add(groupBoxText_AAS);
            Controls.Add(buttonRes_AAS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 18 | Абраменко А.С.";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_AAS).EndInit();
            groupBoxText_AAS.ResumeLayout(false);
            groupBoxInput_AAS.ResumeLayout(false);
            groupBoxInput_AAS.PerformLayout();
            groupBoxOutput_AAS.ResumeLayout(false);
            groupBoxOutput_AAS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label labelX_AAS;
        private Label labelText_AAS;
        private PictureBox pictureBoxFormula_AAS;
        private Button buttonRes_AAS;
        private TextBox textBoxVarX_AAS;
        private TextBox textBoxResult_AAS;
        private GroupBox groupBoxText_AAS;
        private GroupBox groupBoxInput_AAS;
        private GroupBox groupBoxOutput_AAS;
        private Label labelRes_AAS;
        private Button buttonHelp_ASS;
    }
}
