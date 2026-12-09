using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task3.V19.Lib;

public class DataService : ISprint6Task3V19
{
    public int[,] Calculate(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0) - 1; i++)
        {
            for (int j = i + 1; j < matrix.GetLength(0); j++)
            {
                if (matrix[i, 4] > matrix[j, 4])
                {
                    int value = matrix[i, 4];
                    matrix[i, 4] = matrix[j, 4];
                    matrix[j, 4] = value;
                }
            }
        }
        return matrix;
    }
}
