using Tyuiu.YuschenkovDP.Sprint6.Task7.V28.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task7.V28.Test;

[TestClass]
public sealed class DataServiceTest
{
    DataService ds = new DataService();

    [TestMethod]
    public void TestMethod1()
    {
        string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask7V28.csv");
        int[,] res = ds.GetMatrix(path);
        int[,] wait =
        {
            { 12, 7, 0, -9, 4, 5, 7, -10, -12, -5 },
            { 10, 16, 2, -9, -7, 5, -14, -9, -9, 2 },
            { 17, -9, 20, -19, -14, -12, 12, -19, -9, -13 },
            { 19, 6, -16, -15, 3, 20, 5, -1, -17, 8 },
            { -12, 17, 18, 8, -16, -20, -3, -18, 16, 16 },
            { 13, -6, -9, 3, 20, -5, 6, 16, -2, -7 },
            { 0, 0, 0, 0, 0, 0, 13, 0, 0, 0 },
            { -8, 6, -16, -5, -16, -8, -20, -16, 9, -1 },
            { 3, 8, -13, -19, 11, 20, 14, -13, 0, 16 },
            { 6, 3, 7, 7, 5, -6, -18, -14, -13, 13 }
        };
        CollectionAssert.AreEqual(wait, res);
    }
}
