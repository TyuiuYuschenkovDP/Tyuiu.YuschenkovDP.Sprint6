using Tyuiu.YuschenkovDP.Sprint6.Task1.V5.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task1.V5.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void Sigma_func()
    {
        DataService ds = new DataService();
        int startVal = -5;
        int endVal = 5;

        double[] wait_res = { 8.04, 6.68, 4.84, 1.76, 0.45, 0.50, -0.87, -2.42, -3.88, -6.83, -8.88 };
        double[] res = ds.GetMassFunction(startVal,endVal);
        CollectionAssert.AreEqual(res, wait_res);
    }
}
