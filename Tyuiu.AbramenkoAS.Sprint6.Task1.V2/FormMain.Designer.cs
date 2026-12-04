namespace Tyuiu.AbramenkoAS.Sprint6.Task1.V2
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
            groupBoxUsl_AAS = new GroupBox();
            labelPhoto_AAS = new Label();
            label1 = new Label();
            groupBoxVvod_AAS = new GroupBox();
            labelFinish_AAS = new Label();
            labelStart_AAS = new Label();
            textBoxFinish_AAS = new TextBox();
            textBoxStart_AAS = new TextBox();
            groupBoxVivod_AAS = new GroupBox();
            textBoxRes_AAS = new TextBox();
            buttonInfo_AAS = new Button();
            button1 = new Button();
            groupBoxUsl_AAS.SuspendLayout();
            groupBoxVvod_AAS.SuspendLayout();
            groupBoxVivod_AAS.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxUsl_AAS
            // 
            groupBoxUsl_AAS.Controls.Add(labelPhoto_AAS);
            groupBoxUsl_AAS.Controls.Add(label1);
            groupBoxUsl_AAS.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxUsl_AAS.Location = new Point(12, 12);
            groupBoxUsl_AAS.Name = "groupBoxUsl_AAS";
            groupBoxUsl_AAS.Size = new Size(699, 388);
            groupBoxUsl_AAS.TabIndex = 0;
            groupBoxUsl_AAS.TabStop = false;
            groupBoxUsl_AAS.Text = "Условие";
            // 
            // labelPhoto_AAS
            // 
            labelPhoto_AAS.Image = (Image)resources.GetObject("labelPhoto_AAS.Image");
            labelPhoto_AAS.Location = new Point(22, 114);
            labelPhoto_AAS.Name = "labelPhoto_AAS";
            labelPhoto_AAS.Size = new Size(652, 126);
            labelPhoto_AAS.TabIndex = 1;
            // 
            // label1
            // 
            label1.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(22, 50);
            label1.Name = "label1";
            label1.Size = new Size(444, 239);
            label1.TabIndex = 0;
            label1.Text = "Протабулировать функцию на заданном диапазоне. Результат вывести в виде таблицы.";
            // 
            // groupBoxVvod_AAS
            // 
            groupBoxVvod_AAS.Controls.Add(labelFinish_AAS);
            groupBoxVvod_AAS.Controls.Add(labelStart_AAS);
            groupBoxVvod_AAS.Controls.Add(textBoxFinish_AAS);
            groupBoxVvod_AAS.Controls.Add(textBoxStart_AAS);
            groupBoxVvod_AAS.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVvod_AAS.Location = new Point(12, 406);
            groupBoxVvod_AAS.Name = "groupBoxVvod_AAS";
            groupBoxVvod_AAS.Size = new Size(350, 106);
            groupBoxVvod_AAS.TabIndex = 1;
            groupBoxVvod_AAS.TabStop = false;
            groupBoxVvod_AAS.Text = "Ввод данных";
            // 
            // labelFinish_AAS
            // 
            labelFinish_AAS.Location = new Point(163, 43);
            labelFinish_AAS.Name = "labelFinish_AAS";
            labelFinish_AAS.Size = new Size(155, 25);
            labelFinish_AAS.TabIndex = 3;
            labelFinish_AAS.Text = "Конец шага:";
            // 
            // labelStart_AAS
            // 
            labelStart_AAS.Location = new Point(6, 43);
            labelStart_AAS.Name = "labelStart_AAS";
            labelStart_AAS.Size = new Size(114, 25);
            labelStart_AAS.TabIndex = 2;
            labelStart_AAS.Text = "Старт шага:";
            // 
            // textBoxFinish_AAS
            // 
            textBoxFinish_AAS.Location = new Point(163, 71);
            textBoxFinish_AAS.Name = "textBoxFinish_AAS";
            textBoxFinish_AAS.Size = new Size(109, 27);
            textBoxFinish_AAS.TabIndex = 1;
            // 
            // textBoxStart_AAS
            // 
            textBoxStart_AAS.Location = new Point(6, 71);
            textBoxStart_AAS.Name = "textBoxStart_AAS";
            textBoxStart_AAS.Size = new Size(109, 27);
            textBoxStart_AAS.TabIndex = 0;
            // 
            // groupBoxVivod_AAS
            // 
            groupBoxVivod_AAS.Controls.Add(textBoxRes_AAS);
            groupBoxVivod_AAS.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBoxVivod_AAS.Location = new Point(717, 12);
            groupBoxVivod_AAS.Name = "groupBoxVivod_AAS";
            groupBoxVivod_AAS.Size = new Size(428, 500);
            groupBoxVivod_AAS.TabIndex = 2;
            groupBoxVivod_AAS.TabStop = false;
            groupBoxVivod_AAS.Text = "Вывод данных";
            // 
            // textBoxRes_AAS
            // 
            textBoxRes_AAS.Location = new Point(28, 26);
            textBoxRes_AAS.Multiline = true;
            textBoxRes_AAS.Name = "textBoxRes_AAS";
            textBoxRes_AAS.ScrollBars = ScrollBars.Vertical;
            textBoxRes_AAS.Size = new Size(378, 457);
            textBoxRes_AAS.TabIndex = 0;
            // 
            // buttonInfo_AAS
            // 
            buttonInfo_AAS.BackColor = SystemColors.GradientActiveCaption;
            buttonInfo_AAS.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonInfo_AAS.Location = new Point(377, 419);
            buttonInfo_AAS.Name = "buttonInfo_AAS";
            buttonInfo_AAS.Size = new Size(109, 93);
            buttonInfo_AAS.TabIndex = 3;
            buttonInfo_AAS.Text = "Справка";
            buttonInfo_AAS.UseVisualStyleBackColor = false;
            buttonInfo_AAS.Click += buttonInfo_AAS_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.PaleGreen;
            button1.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(492, 419);
            button1.Name = "button1";
            button1.Size = new Size(219, 93);
            button1.TabIndex = 4;
            button1.Text = "Выполнить";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1157, 519);
            Controls.Add(button1);
            Controls.Add(buttonInfo_AAS);
            Controls.Add(groupBoxVivod_AAS);
            Controls.Add(groupBoxVvod_AAS);
            Controls.Add(groupBoxUsl_AAS);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 2 | Абраменко А.С.";
            groupBoxUsl_AAS.ResumeLayout(false);
            groupBoxVvod_AAS.ResumeLayout(false);
            groupBoxVvod_AAS.PerformLayout();
            groupBoxVivod_AAS.ResumeLayout(false);
            groupBoxVivod_AAS.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUsl_AAS;
        private Label label1;
        private GroupBox groupBoxVvod_AAS;
        private GroupBox groupBoxVivod_AAS;
        private Label labelFinish_AAS;
        private Label labelStart_AAS;
        private TextBox textBoxFinish_AAS;
        private TextBox textBoxStart_AAS;
        private TextBox textBoxRes_AAS;
        private Button buttonInfo_AAS;
        private Button button1;
        private Label labelPhoto_AAS;
    }
}
