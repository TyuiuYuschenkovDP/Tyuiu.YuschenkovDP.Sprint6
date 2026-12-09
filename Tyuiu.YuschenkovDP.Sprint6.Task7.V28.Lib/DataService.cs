using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task7.V28.Lib;

public class DataService : ISprint6Task7V28
{
    public int[,] GetMatrix(string path)
    {
        string[] lines = File.ReadAllLines(path);
        int columns = lines[0].Split(';').Length;
        int[,] matrix = new int[lines.Length, columns];
        for (int i = 0; i < lines.Length; i++)
        {
            string[] cells = lines[i].Split(';');
            for (int j = 0; j < columns; j++)
            {
                int value = int.Parse(cells[j]);
                if (i == 6 && value != 13)
                {
                    value = 0;
                }
                matrix[i, j] = value;
            }
        }
        return matrix;
    }
}
