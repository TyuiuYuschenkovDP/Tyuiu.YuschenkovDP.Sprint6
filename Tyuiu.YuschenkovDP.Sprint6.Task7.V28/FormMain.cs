using Tyuiu.YuschenkovDP.Sprint6.Task7.V28.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task7.V28;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
        dataGridViewInput.AllowUserToAddRows = false;
        dataGridViewOutput.AllowUserToAddRows = false;
        dataGridViewInput.ReadOnly = true;
        dataGridViewOutput.ReadOnly = true;
        openFileDialogTask.Filter = "CSV (*.csv)|*.csv";
        saveFileDialogTask.Filter = "CSV (*.csv)|*.csv";
        saveFileDialogTask.FileName = "OutPutFileTask7.csv";
    }

    private readonly DataService ds = new();
    private string path = "";
    private int[,]? result;

    private void ButtonSelestFile_Click(object sender, EventArgs e)
    {
        if (openFileDialogTask.ShowDialog() != DialogResult.OK) return;
        int[,] matrix = LoadDataFromFile(openFileDialogTask.FileName);
        path = openFileDialogTask.FileName;
        FillGrid(dataGridViewInput, matrix);
        dataGridViewOutput.Rows.Clear();
        result = null;
        ButtonDone.Enabled = true;
        ButtoneSave.Enabled = false;
    }

    private void ButtonDone_Click(object sender, EventArgs e)
    {
        result = ds.GetMatrix(path);
        FillGrid(dataGridViewOutput, result);
        ButtoneSave.Enabled = true;
    }

    private void ButtoneSave_Click(object sender, EventArgs e)
    {
        if (result == null || saveFileDialogTask.ShowDialog() != DialogResult.OK) return;
        string[] lines = new string[result.GetLength(0)];
        for (int i = 0; i < result.GetLength(0); i++)
        {
            string[] cells = new string[result.GetLength(1)];
            for (int j = 0; j < cells.Length; j++) cells[j] = result[i, j].ToString();
            lines[i] = string.Join(";", cells);
        }
        File.WriteAllLines(saveFileDialogTask.FileName, lines);
    }

    private void ButtonHelp_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 7 выполнил Ющенков Данил Петрович", "Справка");
    }

    private static int[,] LoadDataFromFile(string path)
    {
        string[] lines = File.ReadAllLines(path);
        int columns = lines[0].Split(';').Length;
        int[,] matrix = new int[lines.Length, columns];
        for (int i = 0; i < lines.Length; i++)
        {
            string[] cells = lines[i].Split(';');
            for (int j = 0; j < columns; j++) matrix[i, j] = int.Parse(cells[j]);
        }
        return matrix;
    }

    private static void FillGrid(DataGridView grid, int[,] matrix)
    {
        grid.Rows.Clear();
        grid.ColumnCount = matrix.GetLength(1);
        grid.RowCount = matrix.GetLength(0);
        for (int j = 0; j < grid.ColumnCount; j++) grid.Columns[j].Width = 32;
        for (int i = 0; i < grid.RowCount; i++)
        {
            for (int j = 0; j < grid.ColumnCount; j++) grid[j, i].Value = matrix[i, j];
        }
    }
}
