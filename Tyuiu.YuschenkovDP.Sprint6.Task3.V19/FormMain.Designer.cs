namespace Tyuiu.YuschenkovDP.Sprint6.Task3.V19;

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
        textBoxRes = new TextBox();
        buttonRes = new Button();
        buttonHelp = new Button();
        textBoxTask = new TextBox();
        dataGridViewInput_matrix = new DataGridView();
        column_1 = new DataGridViewTextBoxColumn();
        Column2 = new DataGridViewTextBoxColumn();
        Column3 = new DataGridViewTextBoxColumn();
        Column4 = new DataGridViewTextBoxColumn();
        Column5 = new DataGridViewTextBoxColumn();
        dataGridViewOutput_matrix = new DataGridView();
        Column1Out = new DataGridViewTextBoxColumn();
        Column2Out = new DataGridViewTextBoxColumn();
        Column3Out = new DataGridViewTextBoxColumn();
        Column4Out = new DataGridViewTextBoxColumn();
        Column5Out = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dataGridViewInput_matrix).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_matrix).BeginInit();
        SuspendLayout();
        // 
        // textBoxRes
        // 
        textBoxRes.Location = new Point(563, 12);
        textBoxRes.Multiline = true;
        textBoxRes.Name = "textBoxRes";
        textBoxRes.ReadOnly = true;
        textBoxRes.Size = new Size(204, 272);
        textBoxRes.TabIndex = 32;
        textBoxRes.Text = "Вывод данных\r\nРезультат:";
        // 
        // buttonRes
        // 
        buttonRes.BackColor = Color.Lime;
        buttonRes.Location = new Point(613, 232);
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
        buttonHelp.Location = new Point(478, 232);
        buttonHelp.Name = "buttonHelp";
        buttonHelp.Size = new Size(129, 52);
        buttonHelp.TabIndex = 29;
        buttonHelp.Text = "Справка";
        buttonHelp.UseVisualStyleBackColor = false;
        buttonHelp.Click += buttonHelp_Click;
        // 
        // textBoxTask
        // 
        textBoxTask.Location = new Point(12, 12);
        textBoxTask.Multiline = true;
        textBoxTask.Name = "textBoxTask";
        textBoxTask.ReadOnly = true;
        textBoxTask.Size = new Size(545, 272);
        textBoxTask.TabIndex = 23;
        textBoxTask.Text = "Условие\r\nДан массив 5 на 5. Отсортировать пятый столбец по возрастанию.\r\n4  32  -20  27  21\r\n17  15  -1  -2  -1\r\n-3  18  12  -10  29\r\n7  -15  2  -8  12\r\n-10  25  5  27  21";
        // 
        // dataGridViewInput_matrix
        // 
        dataGridViewInput_matrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewInput_matrix.ColumnHeadersVisible = false;
        dataGridViewInput_matrix.Columns.AddRange(new DataGridViewColumn[] { column_1, Column2, Column3, Column4, Column5 });
        dataGridViewInput_matrix.Location = new Point(317, 12);
        dataGridViewInput_matrix.Name = "dataGridViewInput_matrix";
        dataGridViewInput_matrix.RowHeadersVisible = false;
        dataGridViewInput_matrix.Size = new Size(240, 201);
        dataGridViewInput_matrix.TabIndex = 33;
        // 
        // column_1
        // 
        column_1.HeaderText = "Column1";
        column_1.Name = "column_1";
        column_1.ReadOnly = true;
        // 
        // Column2
        // 
        Column2.HeaderText = "Column2";
        Column2.Name = "Column2";
        Column2.ReadOnly = true;
        // 
        // Column3
        // 
        Column3.HeaderText = "Column3";
        Column3.Name = "Column3";
        Column3.ReadOnly = true;
        // 
        // Column4
        // 
        Column4.HeaderText = "Column4";
        Column4.Name = "Column4";
        Column4.ReadOnly = true;
        // 
        // Column5
        // 
        Column5.HeaderText = "Column5";
        Column5.Name = "Column5";
        Column5.ReadOnly = true;
        // 
        // dataGridViewOutput_matrix
        // 
        dataGridViewOutput_matrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewOutput_matrix.ColumnHeadersVisible = false;
        dataGridViewOutput_matrix.Columns.AddRange(new DataGridViewColumn[] { Column1Out, Column2Out, Column3Out, Column4Out, Column5Out });
        dataGridViewOutput_matrix.Location = new Point(563, 46);
        dataGridViewOutput_matrix.Name = "dataGridViewOutput_matrix";
        dataGridViewOutput_matrix.RowHeadersVisible = false;
        dataGridViewOutput_matrix.Size = new Size(188, 167);
        dataGridViewOutput_matrix.TabIndex = 34;
        // 
        // Column1Out
        // 
        Column1Out.HeaderText = "Column1Out";
        Column1Out.Name = "Column1Out";
        Column1Out.Width = 50;
        // 
        // Column2Out
        // 
        Column2Out.HeaderText = "Column2Out";
        Column2Out.Name = "Column2Out";
        Column2Out.Width = 50;
        // 
        // Column3Out
        // 
        Column3Out.HeaderText = "Column3Out";
        Column3Out.Name = "Column3Out";
        Column3Out.Width = 50;
        // 
        // Column4Out
        // 
        Column4Out.HeaderText = "Column4Out";
        Column4Out.Name = "Column4Out";
        Column4Out.Width = 50;
        // 
        // Column5Out
        // 
        Column5Out.HeaderText = "Column5Out";
        Column5Out.Name = "Column5Out";
        Column5Out.Width = 50;
        // 
        // FormMain
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(763, 291);
        Controls.Add(dataGridViewOutput_matrix);
        Controls.Add(buttonRes);
        Controls.Add(buttonHelp);
        Controls.Add(dataGridViewInput_matrix);
        Controls.Add(textBoxRes);
        Controls.Add(textBoxTask);
        Name = "FormMain";
        Text = "Спинт 6 | Таск 3 | Вариант 19 | Ющенков Д. П.";
        Load += FormMain_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridViewInput_matrix).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_matrix).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox textBoxRes;
    private Button buttonRes;
    private Button buttonHelp;
    private TextBox textBoxTask;
    private DataGridView dataGridViewInput_matrix;
    private DataGridView dataGridViewOutput_matrix;
    private DataGridViewTextBoxColumn column_1;
    private DataGridViewTextBoxColumn Column2;
    private DataGridViewTextBoxColumn Column3;
    private DataGridViewTextBoxColumn Column4;
    private DataGridViewTextBoxColumn Column5;
    private DataGridViewTextBoxColumn Column1Out;
    private DataGridViewTextBoxColumn Column2Out;
    private DataGridViewTextBoxColumn Column3Out;
    private DataGridViewTextBoxColumn Column4Out;
    private DataGridViewTextBoxColumn Column5Out;
}
