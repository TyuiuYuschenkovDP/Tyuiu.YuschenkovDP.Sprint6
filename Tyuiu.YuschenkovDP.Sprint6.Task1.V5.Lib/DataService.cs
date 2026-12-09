using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task1.V5.Lib;

public class DataService : ISprint6Task1V5
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        int cnt = 0;
        double[] res = new double[stopValue - startValue + 1];
        for (int i = startValue; i <= stopValue; i++)
        {
            double funs_example = Math.Round(Math.Sin(i) + Math.Cos(2 * i) / 2 - 1.5 * i, 2);
            res[cnt] = funs_example;
            cnt++;
        }
        return res;
    }
}
