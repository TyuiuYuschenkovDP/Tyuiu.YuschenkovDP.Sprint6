using Tyuiu.YuschenkovDP.Sprint6.Task6.V20.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task6.V20.Test;

[TestClass]
public sealed class DataServiceTest
{
    DataService ds = new DataService();

    [TestMethod]
    public void TestMethod1()
    {
        string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask6V20.txt");
        string res = ds.CollectTextFromFile(path);
        string wait = "dKOPBC IqjpIlKAaSCBuaQUU GPeEqZo FPsrQHsImzbTBckw NgAfitECn";
        Assert.AreEqual(wait, res);
    }
}
