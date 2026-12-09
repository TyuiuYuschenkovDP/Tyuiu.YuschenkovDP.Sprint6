using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task5.V20.Lib;

public class DataService : ISprint6Task5V20
{
    public double[] LoadFromDataFile(string path)
    {
        List<double> result = new();
        foreach (string line in File.ReadLines(path))
        {
            double number = double.Parse(line.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
            if (number % 2 == 0) result.Add(Math.Round(number, 3));
        }
        return result.ToArray();
    }
}
