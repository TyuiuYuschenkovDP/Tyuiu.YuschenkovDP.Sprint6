using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task4.V15.Lib;

public class DataService : ISprint6Task4V15
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        int cnt = 0;
        double[] res = new double[stopValue - startValue + 1];
        for (int i = startValue; i <= stopValue; i++)
        {
            double funs_example = Math.Round(Math.Sin(i) + 2.0 * i / 3 - Math.Cos(i) * 4 * i, 2);
            res[cnt] = funs_example;
            cnt++;
        }
        return res;
    }
}
