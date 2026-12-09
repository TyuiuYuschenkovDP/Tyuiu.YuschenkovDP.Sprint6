using Tyuiu.YuschenkovDP.Sprint6.Task2.V3.Lib;

namespace Tyuiu.YuschenkovDP.Sprint6.Task2.V3.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void Sigma_func()
    {
        DataService ds = new DataService();
        int startVal = -5;
        int endVal = 5;

        double[] wait_res = { -12.18, 16.03, 18.87, 4.96, -9.99, -2.00, 2.16, -7.54, -22.76, -20.45, 7.77 };
        double[] res = ds.GetMassFunction(startVal, endVal);
        CollectionAssert.AreEqual(res, wait_res);
    }
}