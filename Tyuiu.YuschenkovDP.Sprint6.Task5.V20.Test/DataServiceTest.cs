using Tyuiu.YuschenkovDP.Sprint6.Task5.V20.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task5.V20.Test;

[TestClass]
public sealed class DataServiceTest
{
    DataService ds = new DataService();

    [TestMethod]
    public void TestMethod1()
    {
        string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask5V20.txt");
        double[] res = ds.LoadFromDataFile(path);
        double[] wait = { 0, 12, 0 };
        CollectionAssert.AreEqual(wait, res);
    }
}
