namespace Tyuiu.YuschenkovDP.Sprint6.Task4.V15;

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
        textBoxOutput_Res = new TextBox();
        chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
        textBoxRes = new TextBox();
        pictureBoxFunc = new PictureBox();
        buttonRes = new Button();
        buttonHelp = new Button();
        textBoxInput_End_Val = new TextBox();
        textBoxInput_Start_Val = new TextBox();
        textBoxEnd_Val = new TextBox();
        textBoxStart_Val = new TextBox();
        textBoxInputData = new TextBox();
        textBoxTask = new TextBox();
        buttonSave = new Button();
        ((System.ComponentModel.ISupportInitialize)pictureBoxFunc).BeginInit();
        SuspendLayout();
        // 
        // textBoxOutput_Res
        //
        textBoxOutput_Res.Font = new Font("Consolas", 9F);
        textBoxOutput_Res.Location = new Point(563, 54);
        textBoxOutput_Res.Multiline = true;
        textBoxOutput_Res.Name = "textBoxOutput_Res";
        textBoxOutput_Res.ReadOnly = true;
        textBoxOutput_Res.ScrollBars = ScrollBars.Both;
        textBoxOutput_Res.Size = new Size(170, 259);
        textBoxOutput_Res.TabIndex = 33;
        textBoxOutput_Res.WordWrap = false;
        //
        // textBoxRes
        // 
        textBoxRes.Location = new Point(563, 12);
        textBoxRes.Multiline = true;
        textBoxRes.Name = "textBoxRes";
        textBoxRes.ReadOnly = true;
        textBoxRes.Size = new Size(170, 272);
        textBoxRes.TabIndex = 32;
        textBoxRes.Text = "Вывод данных\r\nРезультат:";
        // 
        // pictureBoxFunc
        // 
        pictureBoxFunc.Image = (Image)resources.GetObject("pictureBoxFunc.Image");
        pictureBoxFunc.Location = new Point(12, 66);
        pictureBoxFunc.Name = "pictureBoxFunc";
        pictureBoxFunc.Size = new Size(346, 50);
        pictureBoxFunc.TabIndex = 31;
        pictureBoxFunc.TabStop = false;
        // 
        // buttonRes
        // 
        buttonRes.BackColor = Color.Lime;
        buttonRes.Location = new Point(563, 319);
        buttonRes.Name = "buttonRes";
        buttonRes.Size = new Size(154, 52);
        buttonRes.TabIndex = 30;
        buttonRes.Text = "Выполнить";
        buttonRes.UseVisualStyleBackColor = false;
        buttonRes.Click += buttonRes_Click;
        // 
        // buttonHelp
        // 
        buttonHelp.BackColor = SystemColors.ActiveCaption;
        buttonHelp.Location = new Point(268, 319);
        buttonHelp.Name = "buttonHelp";
        buttonHelp.Size = new Size(129, 52);
        buttonHelp.TabIndex = 29;
        buttonHelp.Text = "Справка";
        buttonHelp.UseVisualStyleBackColor = false;
        buttonHelp.Click += buttonHelp_Click;
        // 
        // textBoxInput_End_Val
        // 
        textBoxInput_End_Val.Location = new Point(135, 348);
        textBoxInput_End_Val.Name = "textBoxInput_End_Val";
        textBoxInput_End_Val.Size = new Size(117, 23);
        textBoxInput_End_Val.TabIndex = 28;
        textBoxInput_End_Val.KeyPress += textBoxInput_Start_Val_KeyPress;
        // 
        // textBoxInput_Start_Val
        // 
        textBoxInput_Start_Val.Location = new Point(12, 348);
        textBoxInput_Start_Val.Name = "textBoxInput_Start_Val";
        textBoxInput_Start_Val.Size = new Size(117, 23);
        textBoxInput_Start_Val.TabIndex = 27;
        textBoxInput_Start_Val.KeyPress += textBoxInput_Start_Val_KeyPress;
        // 
        // textBoxEnd_Val
        // 
        textBoxEnd_Val.Location = new Point(135, 319);
        textBoxEnd_Val.Name = "textBoxEnd_Val";
        textBoxEnd_Val.ReadOnly = true;
        textBoxEnd_Val.Size = new Size(117, 23);
        textBoxEnd_Val.TabIndex = 26;
        textBoxEnd_Val.Text = "Конец шага:";
        // 
        // textBoxStart_Val
        // 
        textBoxStart_Val.Location = new Point(12, 319);
        textBoxStart_Val.Name = "textBoxStart_Val";
        textBoxStart_Val.ReadOnly = true;
        textBoxStart_Val.Size = new Size(117, 23);
        textBoxStart_Val.TabIndex = 25;
        textBoxStart_Val.Text = "Старт шага:";
        // 
        // textBoxInputData
        // 
        textBoxInputData.Location = new Point(12, 290);
        textBoxInputData.Name = "textBoxInputData";
        textBoxInputData.ReadOnly = true;
        textBoxInputData.Size = new Size(545, 23);
        textBoxInputData.TabIndex = 24;
        textBoxInputData.Text = "Ввод данных";
        // 
        // textBoxTask
        // 
        textBoxTask.Location = new Point(12, 12);
        textBoxTask.Multiline = true;
        textBoxTask.Name = "textBoxTask";
        textBoxTask.ReadOnly = true;
        textBoxTask.Size = new Size(545, 272);
        textBoxTask.TabIndex = 23;
        textBoxTask.Text = "Условие\r\nF(x) = sin(x) + 2x/3 - cos(x) * 4x.\r\nДиапазон [-5; 5], шаг 1.\r\nВывести таблицу и график. Сохранить значения в OutPutFileTask4V15.txt.";
        // 
        // buttonSave
        // 
        buttonSave.BackColor = SystemColors.Highlight;
        buttonSave.Location = new Point(403, 319);
        buttonSave.Name = "buttonSave";
        buttonSave.Size = new Size(154, 52);
        buttonSave.TabIndex = 34;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = false;
        buttonSave.Click += buttonSave_Click;
        // 
        // FormMain
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1190, 374);
        Controls.Add(buttonSave);
        var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
        chartArea.AxisX.Title = "X";
        chartArea.AxisY.Title = "F(x)";
        chartFunction.ChartAreas.Add(chartArea);
        chartFunction.Series.Add(new System.Windows.Forms.DataVisualization.Charting.Series("F(x)")
        {
            ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline,
            MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle,
            MarkerSize = 4
        });
        chartFunction.Titles.Add("График функции");
        chartFunction.Name = "chartFunction";
        chartFunction.Location = new Point(744, 54);
        chartFunction.Size = new Size(434, 300);
        chartFunction.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        Controls.Add(chartFunction);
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
        Text = "Sprint 6 | Task 4 | V15";
        ((System.ComponentModel.ISupportInitialize)pictureBoxFunc).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox textBoxOutput_Res;
    private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
    private TextBox textBoxRes;
    private PictureBox pictureBoxFunc;
    private Button buttonRes;
    private Button buttonHelp;
    private TextBox textBoxInput_End_Val;
    private TextBox textBoxInput_Start_Val;
    private TextBox textBoxEnd_Val;
    private TextBox textBoxStart_Val;
    private TextBox textBoxInputData;
    private TextBox textBoxTask;
    private Button buttonSave;
}
