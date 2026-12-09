using Tyuiu.YuschenkovDP.Sprint6.Task5.V20.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task5.V20;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
        dataGridView.Columns.Add("Number", "№");
        dataGridView.Columns.Add("Value", "Значение");
        dataGridView.AllowUserToAddRows = false;
        dataGridView.ReadOnly = true;
        chartFunc.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
        chartFunc.Series[0].IsVisibleInLegend = false;
        chartFunc.ChartAreas[0].AxisX.Title = "Номер";
        chartFunc.ChartAreas[0].AxisY.Title = "Значение";
        Help.Click += (_, _) => MessageBox.Show("Таск 5 выполнил Ющенков Данил Петрович", "Справка");
    }

    private readonly DataService ds = new();
    private readonly string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask5V20.txt");

    private void Done_Click(object sender, EventArgs e)
    {
        double[] values = ds.LoadFromDataFile(path);
        dataGridView.Rows.Clear();
        chartFunc.Series[0].Points.Clear();
        for (int i = 0; i < values.Length; i++)
        {
            dataGridView.Rows.Add(i + 1, values[i]);
            chartFunc.Series[0].Points.AddXY(i + 1, values[i]);
        }
    }

    private void FileOpen_Click(object sender, EventArgs e)
    {
        var startInfo = new System.Diagnostics.ProcessStartInfo("notepad.exe");
        startInfo.ArgumentList.Add(path);
        System.Diagnostics.Process.Start(startInfo);
    }
}
