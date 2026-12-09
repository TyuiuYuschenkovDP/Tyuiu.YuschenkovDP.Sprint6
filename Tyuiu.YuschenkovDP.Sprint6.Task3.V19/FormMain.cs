using Tyuiu.YuschenkovDP.Sprint6.Task3.V19.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task3.V19;

public partial class FormMain : Form
{
    DataService ds = new DataService();
    int[,] matrix =
        {
            { 4, 32, -20, 27, 21 },
            { 17, 15, -1, -2, -1 },
            { -3, 18, 12, -10, 29 },
            { 7, -15, 2, -8, 12 },
            { -10, 25, 5, 27, 21 }
        };
    public FormMain()
    {
        InitializeComponent();
    }
    private void buttonHelp_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 3 выполнил студент группы ПКТб26-1 Ющенков Данил Петрович", "Сообщение", MessageBoxButtons.OK);
    }

    private void buttonRes_Click(object sender, EventArgs e)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        int[,] ResMatrix = ds.Calculate(matrix);
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                dataGridViewOutput_matrix.Rows[i].Cells[j].Value = ResMatrix[i, j];
            }
        }
    }

    private void FormMain_Load(object? sender, EventArgs e)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        dataGridViewInput_matrix.ColumnCount = cols;
        dataGridViewInput_matrix.RowCount = rows;

        dataGridViewOutput_matrix.ColumnCount = cols;
        dataGridViewOutput_matrix.RowCount = rows;

        for (int i =0; i < cols; i++)
        {
            dataGridViewInput_matrix.Columns[i].Width = 25;
            dataGridViewOutput_matrix.Columns[i].Width = 25;
        }

        for(int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                dataGridViewInput_matrix.Rows[i].Cells[j].Value = matrix[i, j];
            }
        }

    }
}
