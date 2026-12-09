using Tyuiu.YuschenkovDP.Sprint6.Task4.V15.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task4.V15;

public partial class FormMain : Form
{
    DataService ds = new DataService();
    public FormMain()
    {
        InitializeComponent();
        textBoxInput_Start_Val.Text = "-5";
        textBoxInput_End_Val.Text = "5";
    }

    private void buttonRes_Click(object sender, EventArgs e)
    {
        try
        {
            int startVal = Convert.ToInt32(textBoxInput_Start_Val.Text);
            int endVal = Convert.ToInt32(textBoxInput_End_Val.Text);

            double[] valueArray = ds.GetMassFunction(startVal, endVal);
            textBoxOutput_Res.Clear();
            textBoxOutput_Res.AppendText("+----------+----------+" + Environment.NewLine);
            textBoxOutput_Res.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
            textBoxOutput_Res.AppendText("+----------+----------+" + Environment.NewLine);
            chartFunction.Series[0].Points.Clear();
            for (int i = 0; i < valueArray.Length; i++)
            {
                textBoxOutput_Res.AppendText(string.Format("| {0,8:d} | {1,8:f2} |", startVal, valueArray[i]) + Environment.NewLine);
                chartFunction.Series[0].Points.AddXY(startVal, valueArray[i]);
                startVal++;
            }
            textBoxOutput_Res.AppendText("+----------+----------+" + Environment.NewLine);
        }
        catch
        {
            MessageBox.Show("Введены некоретные данные", "Сообщение", MessageBoxButtons.OK);
        }
    }

    private void buttonHelp_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 4 выполнил студент группы ПКТб26-1 Ющенков Данил Петрович", "Сообщение", MessageBoxButtons.OK);
    }

    private void textBoxInput_Start_Val_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != 8 && e.KeyChar != '-')
        {
            e.Handled = true;
        }
    }

    private void buttonSave_Click(object sender, EventArgs e)
    {
        try
        {
            int startVal = Convert.ToInt32(textBoxInput_Start_Val.Text);
            int endVal = Convert.ToInt32(textBoxInput_End_Val.Text);

            double[] valueArray = ds.GetMassFunction(startVal, endVal);
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V15.txt");
            File.WriteAllText(path, string.Join(Environment.NewLine, valueArray));

            DialogResult result = MessageBox.Show($"Файл сохранен в {path}\n Открыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                System.Diagnostics.Process txt = new System.Diagnostics.Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.ArgumentList.Add(path);
                txt.Start();
            }
        }
        catch
        {
            MessageBox.Show("Сбой при сохранение файла", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
