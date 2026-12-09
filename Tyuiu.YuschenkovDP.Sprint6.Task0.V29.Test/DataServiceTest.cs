using Tyuiu.YuschenkovDP.Sprint6.Task0.V29.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task0.V29.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CalculateValid()
    {
        DataService ds = new DataService();
        int x = 3;

        double wait_res = 0.722;
        double res = ds.Calculate(x);

        Assert.AreEqual(res, wait_res);
    }
}