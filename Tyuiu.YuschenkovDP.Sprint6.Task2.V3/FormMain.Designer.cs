namespace Tyuiu.YuschenkovDP.Sprint6.Task2.V3;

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
        dataGridViewFunction = new DataGridView();
        chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
        X = new DataGridViewTextBoxColumn();
        ColumnFx = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)pictureBoxFunc).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).BeginInit();
        SuspendLayout();
        // 
        // textBoxRes
        // 
        textBoxRes.Location = new Point(563, 12);
        textBoxRes.Multiline = true;
        textBoxRes.Name = "textBoxRes";
        textBoxRes.ReadOnly = true;
        textBoxRes.Size = new Size(170, 272);
        textBoxRes.TabIndex = 20;
        textBoxRes.Text = "Вывод данных\r\nРезультат:";
        // 
        // pictureBoxFunc
        // 
        pictureBoxFunc.Image = (Image)resources.GetObject("pictureBoxFunc.Image");
        pictureBoxFunc.Location = new Point(12, 66);
        pictureBoxFunc.Name = "pictureBoxFunc";
        pictureBoxFunc.Size = new Size(346, 50);
        pictureBoxFunc.TabIndex = 19;
        pictureBoxFunc.TabStop = false;
        // 
        // buttonRes
        // 
        buttonRes.BackColor = Color.Lime;
        buttonRes.Location = new Point(403, 319);
        buttonRes.Name = "buttonRes";
        buttonRes.Size = new Size(154, 52);
        buttonRes.TabIndex = 18;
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
        buttonHelp.TabIndex = 17;
        buttonHelp.Text = "Справка";
        buttonHelp.UseVisualStyleBackColor = false;
        buttonHelp.Click += buttonHelp_Click;
        // 
        // textBoxInput_End_Val
        // 
        textBoxInput_End_Val.Location = new Point(135, 348);
        textBoxInput_End_Val.Name = "textBoxInput_End_Val";
        textBoxInput_End_Val.Size = new Size(117, 23);
        textBoxInput_End_Val.TabIndex = 16;
        // 
        // textBoxInput_Start_Val
        // 
        textBoxInput_Start_Val.Location = new Point(12, 348);
        textBoxInput_Start_Val.Name = "textBoxInput_Start_Val";
        textBoxInput_Start_Val.Size = new Size(117, 23);
        textBoxInput_Start_Val.TabIndex = 15;
        textBoxInput_Start_Val.KeyPress += textBoxInput_Start_Val_KeyPress;
        // 
        // textBoxEnd_Val
        // 
        textBoxEnd_Val.Location = new Point(135, 319);
        textBoxEnd_Val.Name = "textBoxEnd_Val";
        textBoxEnd_Val.ReadOnly = true;
        textBoxEnd_Val.Size = new Size(117, 23);
        textBoxEnd_Val.TabIndex = 14;
        textBoxEnd_Val.Text = "Конец шага:";
        // 
        // textBoxStart_Val
        // 
        textBoxStart_Val.Location = new Point(12, 319);
        textBoxStart_Val.Name = "textBoxStart_Val";
        textBoxStart_Val.ReadOnly = true;
        textBoxStart_Val.Size = new Size(117, 23);
        textBoxStart_Val.TabIndex = 13;
        textBoxStart_Val.Text = "Старт шага:";
        // 
        // textBoxInputData
        // 
        textBoxInputData.Location = new Point(12, 290);
        textBoxInputData.Name = "textBoxInputData";
        textBoxInputData.ReadOnly = true;
        textBoxInputData.Size = new Size(545, 23);
        textBoxInputData.TabIndex = 12;
        textBoxInputData.Text = "Ввод данных";
        // 
        // textBoxTask
        // 
        textBoxTask.Location = new Point(12, 12);
        textBoxTask.Multiline = true;
        textBoxTask.Name = "textBoxTask";
        textBoxTask.ReadOnly = true;
        textBoxTask.Size = new Size(545, 272);
        textBoxTask.TabIndex = 11;
        textBoxTask.Text = "Условие\r\nF(x) = sin(x)/(x + 1,2) + cos(x) * 7x - 2.\r\nДиапазон [-5; 5], шаг 1.\r\nВывести таблицу в DataGridView.";
        // 
        // dataGridViewFunction
        // 
        dataGridViewFunction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewFunction.Columns.AddRange(new DataGridViewColumn[] { X, ColumnFx });
        dataGridViewFunction.Location = new Point(563, 54);
        dataGridViewFunction.Name = "dataGridViewFunction";
        dataGridViewFunction.RowHeadersVisible = false;
        dataGridViewFunction.Size = new Size(170, 314);
        dataGridViewFunction.TabIndex = 22;
        // 
        // X
        // 
        X.HeaderText = "X";
        X.Name = "X";
        X.Width = 50;
        // 
        // ColumnFx
        // 
        ColumnFx.HeaderText = "F(X)";
        ColumnFx.Name = "ColumnFx";
        ColumnFx.Width = 50;
        // 
        // FormMain
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1190, 380);
        dataGridViewFunction.AllowUserToAddRows = false;
        dataGridViewFunction.ReadOnly = true;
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
        Controls.Add(dataGridViewFunction);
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
        Text = "Спинт 6 | Таск 2 | Вариант 3 | Ющенков Д. П.";
        ((System.ComponentModel.ISupportInitialize)pictureBoxFunc).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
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
    private DataGridView dataGridViewFunction;
    private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
    private DataGridViewTextBoxColumn X;
    private DataGridViewTextBoxColumn ColumnFx;
}
