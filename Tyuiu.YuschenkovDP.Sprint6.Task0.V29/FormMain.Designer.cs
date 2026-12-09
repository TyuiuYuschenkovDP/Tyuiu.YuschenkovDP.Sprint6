namespace Tyuiu.YuschenkovDP.Sprint6.Task0.V29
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
            groupBoxTask = new GroupBox();
            pictureBox1 = new PictureBox();
            textBoxTask = new TextBox();
            textBoxX = new TextBox();
            textBoxInput = new TextBox();
            textBoxOutput = new TextBox();
            textBoxRes = new TextBox();
            textBoxInput_X = new TextBox();
            helpProvider1 = new HelpProvider();
            textBoxOutput_Res = new TextBox();
            ButtonHelp = new Button();
            ButtonRes = new Button();
            groupBoxTask.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask
            // 
            groupBoxTask.Controls.Add(pictureBox1);
            groupBoxTask.Controls.Add(textBoxTask);
            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(776, 223);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(554, 37);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(204, 37);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // textBoxTask
            // 
            textBoxTask.ImeMode = ImeMode.NoControl;
            textBoxTask.Location = new Point(6, 22);
            textBoxTask.Multiline = true;
            textBoxTask.Name = "textBoxTask";
            textBoxTask.ReadOnly = true;
            textBoxTask.Size = new Size(770, 201);
            textBoxTask.TabIndex = 1;
            textBoxTask.Text = "Вычислить F(x) = (x³ - 1) / (4x²) при x = 3.";
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(24, 285);
            textBoxX.Name = "textBoxX";
            textBoxX.ReadOnly = true;
            textBoxX.Size = new Size(100, 23);
            textBoxX.TabIndex = 2;
            textBoxX.Text = "Переменная X:";
            // 
            // textBoxInput
            // 
            textBoxInput.Location = new Point(12, 260);
            textBoxInput.Multiline = true;
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(605, 99);
            textBoxInput.TabIndex = 3;
            textBoxInput.Text = "Ввод данных";
            // 
            // textBoxOutput
            // 
            textBoxOutput.Location = new Point(623, 260);
            textBoxOutput.Multiline = true;
            textBoxOutput.Name = "textBoxOutput";
            textBoxOutput.ReadOnly = true;
            textBoxOutput.Size = new Size(165, 99);
            textBoxOutput.TabIndex = 4;
            textBoxOutput.Text = "Вывод данных";
            // 
            // textBoxRes
            // 
            textBoxRes.Location = new Point(641, 285);
            textBoxRes.Name = "textBoxRes";
            textBoxRes.ReadOnly = true;
            textBoxRes.Size = new Size(100, 23);
            textBoxRes.TabIndex = 5;
            textBoxRes.Text = "Результат:";
            // 
            // textBoxInput_X
            // 
            textBoxInput_X.Location = new Point(24, 314);
            textBoxInput_X.Name = "textBoxInput_X";
            textBoxInput_X.Size = new Size(100, 23);
            textBoxInput_X.TabIndex = 6;
            textBoxInput_X.KeyPress += textBoxInput_X_KeyPress;
            // 
            // textBoxOutput_Res
            // 
            textBoxOutput_Res.Location = new Point(641, 314);
            textBoxOutput_Res.Name = "textBoxOutput_Res";
            textBoxOutput_Res.ReadOnly = true;
            textBoxOutput_Res.Size = new Size(100, 23);
            textBoxOutput_Res.TabIndex = 7;
            // 
            // ButtonHelp
            // 
            ButtonHelp.Location = new Point(623, 391);
            ButtonHelp.Name = "ButtonHelp";
            ButtonHelp.Size = new Size(49, 47);
            ButtonHelp.TabIndex = 8;
            ButtonHelp.Text = "?";
            ButtonHelp.UseVisualStyleBackColor = true;
            ButtonHelp.Click += ButtonHelp_Click;
            // 
            // ButtonRes
            // 
            ButtonRes.Location = new Point(678, 391);
            ButtonRes.Name = "ButtonRes";
            ButtonRes.Size = new Size(110, 47);
            ButtonRes.TabIndex = 9;
            ButtonRes.Text = "Выполнить";
            ButtonRes.UseVisualStyleBackColor = true;
            ButtonRes.Click += ButtonRes_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ButtonRes);
            Controls.Add(ButtonHelp);
            Controls.Add(textBoxOutput_Res);
            Controls.Add(textBoxInput_X);
            Controls.Add(textBoxRes);
            Controls.Add(textBoxOutput);
            Controls.Add(textBoxX);
            Controls.Add(textBoxInput);
            Controls.Add(groupBoxTask);
            Name = "FormMain";
            Text = "Спринт6 | Таск0 | Вариант 29| Ющенков Д. П. ";
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxTask;
        private TextBox textBoxTask;
        private TextBox textBoxX;
        private TextBox textBoxInput;
        private TextBox textBoxOutput;
        private TextBox textBoxRes;
        private TextBox textBoxInput_X;
        private HelpProvider helpProvider1;
        private TextBox textBoxOutput_Res;
        private PictureBox pictureBox1;
        private Button ButtonHelp;
        private Button ButtonRes;
    }
}
