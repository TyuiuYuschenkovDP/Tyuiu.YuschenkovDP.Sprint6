using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task0.V29.Lib;

public class DataService : ISprint6Task0V29
{
    public double Calculate(int x)
    {
        double func_example = (Math.Pow(x, 3) - 1) / (4.0 * x * x);
        return Math.Round(func_example,3);
    }
}
