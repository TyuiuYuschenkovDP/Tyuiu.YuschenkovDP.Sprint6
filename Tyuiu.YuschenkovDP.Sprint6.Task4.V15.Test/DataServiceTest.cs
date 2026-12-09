
using Tyuiu.YuschenkovDP.Sprint6.Task4.V15.Lib;

namespace Tyuiu.YuschenkovDP.Sprint6.Task4.V15.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void Sigma_func()
    {
        DataService ds = new DataService();
        int startVal = -5;
        int endVal = 5;

        double[] wait_res = { 3.30, -12.37, -14.02, -5.57, 0.65, 0.00, -0.65, 5.57, 14.02, 12.37, -3.30 };
        double[] res = ds.GetMassFunction(startVal, endVal);
        CollectionAssert.AreEqual(res, wait_res);
    }
}
