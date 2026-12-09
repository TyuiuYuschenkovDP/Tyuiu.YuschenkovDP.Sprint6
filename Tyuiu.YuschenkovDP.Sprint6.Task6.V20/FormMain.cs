using Tyuiu.YuschenkovDP.Sprint6.Task6.V20.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task6.V20;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
        Done.Enabled = false;
        openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";
        Help.Click += (_, _) => MessageBox.Show("Таск 6 выполнил Ющенков Данил Петрович", "Справка");
    }

    private readonly DataService ds = new();
    private string path = "";

    private void FileSearch_Click(object sender, EventArgs e)
    {
        if (openFileDialog.ShowDialog() != DialogResult.OK) return;
        string text = File.ReadAllText(openFileDialog.FileName);
        path = openFileDialog.FileName;
        InputDataTextBox.Text = text;
        OutputData_TextBox.Clear();
        Done.Enabled = true;
    }

    private void Done_Click(object sender, EventArgs e)
    {
        OutputData_TextBox.Text = ds.CollectTextFromFile(path);
    }
}
