namespace Tyuiu.YuschenkovDP.Sprint6.Task1.V5;

partial class FormMain
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
        textBoxTask = new TextBox();
        textBoxInputData = new TextBox();
        textBoxStart_Val = new TextBox();
        textBoxEnd_Val = new TextBox();
        textBoxInput_Start_Val = new TextBox();
        textBoxInput_End_Val = new TextBox();
        buttonHelp = new Button();
        buttonRes = new Button();
        pictureBoxFunc = new PictureBox();
        textBoxRes = new TextBox();
        textBoxOutput_Res = new TextBox();
        ((System.ComponentModel.ISupportInitialize)pictureBoxFunc).BeginInit();
        SuspendLayout();
        // 
        // textBoxTask
        // 
        textBoxTask.Location = new Point(12, 12);
        textBoxTask.Multiline = true;
        textBoxTask.Name = "textBoxTask";
        textBoxTask.ReadOnly = true;
        textBoxTask.Size = new Size(545, 272);
        textBoxTask.TabIndex = 0;
        textBoxTask.Text = "Условие\r\nF(x) = sin(x) + cos(2x)/2 - 1,5x.\r\nДиапазон [-5; 5], шаг 1.\r\nВывести таблицу в текстовое поле.";
        // 
        // textBoxInputData
        // 
        textBoxInputData.Location = new Point(12, 290);
        textBoxInputData.Name = "textBoxInputData";
        textBoxInputData.ReadOnly = true;
        textBoxInputData.Size = new Size(545, 23);
        textBoxInputData.TabIndex = 1;
        textBoxInputData.Text = "Ввод данных";
        // 
        // textBoxStart_Val
        // 
        textBoxStart_Val.Location = new Point(12, 319);
        textBoxStart_Val.Name = "textBoxStart_Val";
        textBoxStart_Val.ReadOnly = true;
        textBoxStart_Val.Size = new Size(117, 23);
        textBoxStart_Val.TabIndex = 2;
        textBoxStart_Val.Text = "Старт шага:";
        // 
        // textBoxEnd_Val
        // 
        textBoxEnd_Val.Location = new Point(135, 319);
        textBoxEnd_Val.Name = "textBoxEnd_Val";
        textBoxEnd_Val.ReadOnly = true;
        textBoxEnd_Val.Size = new Size(117, 23);
        textBoxEnd_Val.TabIndex = 3;
        textBoxEnd_Val.Text = "Конец шага:";
        // 
        // textBoxInput_Start_Val
        // 
        textBoxInput_Start_Val.Location = new Point(12, 348);
        textBoxInput_Start_Val.Name = "textBoxInput_Start_Val";
        textBoxInput_Start_Val.Size = new Size(117, 23);
        textBoxInput_Start_Val.TabIndex = 4;
        textBoxInput_Start_Val.KeyPress += textBoxInput_Start_Val_KeyPress;
        // 
        // textBoxInput_End_Val
        // 
        textBoxInput_End_Val.Location = new Point(135, 348);
        textBoxInput_End_Val.Name = "textBoxInput_End_Val";
        textBoxInput_End_Val.Size = new Size(117, 23);
        textBoxInput_End_Val.TabIndex = 5;
        // 
        // buttonHelp
        // 
        buttonHelp.BackColor = SystemColors.ActiveCaption;
        buttonHelp.Location = new Point(268, 319);
        buttonHelp.Name = "buttonHelp";
        buttonHelp.Size = new Size(129, 52);
        buttonHelp.TabIndex = 6;
        buttonHelp.Text = "Справка";
        buttonHelp.UseVisualStyleBackColor = false;
        buttonHelp.Click += buttonHelp_Click;
        // 
        // buttonRes
        // 
        buttonRes.BackColor = Color.Lime;
        buttonRes.Location = new Point(403, 319);
        buttonRes.Name = "buttonRes";
        buttonRes.Size = new Size(154, 52);
        buttonRes.TabIndex = 7;
        buttonRes.Text = "Выполнить";
        buttonRes.UseVisualStyleBackColor = false;
        buttonRes.Click += buttonRes_Click;
        // 
        // pictureBoxFunc
        // 
        pictureBoxFunc.Image = (Image)resources.GetObject("pictureBoxFunc.Image");
        pictureBoxFunc.Location = new Point(12, 66);
        pictureBoxFunc.Name = "pictureBoxFunc";
        pictureBoxFunc.Size = new Size(346, 50);
        pictureBoxFunc.TabIndex = 8;
        pictureBoxFunc.TabStop = false;
        // 
        // textBoxRes
        // 
        textBoxRes.Location = new Point(563, 12);
        textBoxRes.Multiline = true;
        textBoxRes.Name = "textBoxRes";
        textBoxRes.ReadOnly = true;
        textBoxRes.Size = new Size(170, 272);
        textBoxRes.TabIndex = 9;
        textBoxRes.Text = "Вывод данных\r\nРезультат:";
        // 
        // textBoxOutput_Res
        // 
        textBoxOutput_Res.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
        textBoxOutput_Res.Location = new Point(563, 66);
        textBoxOutput_Res.Multiline = true;
        textBoxOutput_Res.Name = "textBoxOutput_Res";
        textBoxOutput_Res.ReadOnly = true;
        textBoxOutput_Res.Size = new Size(170, 276);
        textBoxOutput_Res.TabIndex = 10;
        textBoxOutput_Res.TextChanged += textBoxOutput_Res_TextChanged;
        // 
        // FormMain
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(743, 382);
        Controls.Add(textBoxOutput_Res);
        Controls.Add(textBoxRes);
        Controls.Add(pictureBoxFunc);
        Controls.Add(buttonRes);
        Controls.Add(buttonHelp);
        Controls.Add(textBoxInput_End_Val);
        Controls.Add(textBoxInput_Start_Val);
        Controls.Add(textBoxEnd_Val);
        Controls.Add(textBoxStart_Val);
        Controls.Add(textBoxInputData);
        Controls.Add(textBoxTask);
        Name = "FormMain";
        Text = "Спинт 6 | Таск 1 | Вариант 5 | Ющенков Д. П.";
        ((System.ComponentModel.ISupportInitialize)pictureBoxFunc).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox textBoxTask;
    private TextBox textBoxInputData;
    private TextBox textBoxStart_Val;
    private TextBox textBoxEnd_Val;
    private TextBox textBoxInput_Start_Val;
    private TextBox textBoxInput_End_Val;
    private Button buttonHelp;
    private Button buttonRes;
    private PictureBox pictureBoxFunc;
    private TextBox textBoxRes;
    private TextBox textBoxOutput_Res;
}
