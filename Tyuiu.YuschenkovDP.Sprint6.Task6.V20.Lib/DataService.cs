using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.YuschenkovDP.Sprint6.Task6.V20.Lib;

public class DataService : ISprint6Task6V20
{
    public string CollectTextFromFile(string path)
    {
        List<string> words = new();
        foreach (string line in File.ReadLines(path))
        {
            string[] parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1) words.Add(parts[1]);
        }
        return string.Join(" ", words);
    }
}
