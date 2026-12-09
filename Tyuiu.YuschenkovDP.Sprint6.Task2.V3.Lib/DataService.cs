using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task2.V3.Lib;

public class DataService : ISprint6Task2V3
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
            int cnt = 0;
        double[] res = new double[stopValue - startValue + 1];
            for (int i = startValue; i <= stopValue; i++)
            {
                double denominator = i + 1.2;
                double funs_example = 0;
                if (denominator != 0)
                {
                    funs_example = Math.Round(Math.Sin(i) / denominator + Math.Cos(i) * 7 * i - 2, 2);
                }
            res[cnt] = funs_example;
                cnt++;
            }
            return res;
    }
}

