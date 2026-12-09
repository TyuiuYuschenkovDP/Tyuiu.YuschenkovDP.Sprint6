using Tyuiu.YuschenkovDP.Sprint6.Task1.V5.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task1.V5;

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

            string strLine;

            double[] valueArray = ds.GetMassFunction(startVal, endVal);
            textBoxOutput_Res.Text = "";
            textBoxOutput_Res.AppendText("+----------+----------+" + Environment.NewLine);
            textBoxOutput_Res.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
            textBoxOutput_Res.AppendText("+----------+----------+" + Environment.NewLine);

            for (int i=0; i < valueArray.Length; i++)
            {
                strLine = String.Format("| {0,8:d} | {1,8:f2} |", startVal, valueArray[i]);
                textBoxOutput_Res.AppendText(strLine + Environment.NewLine);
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
        MessageBox.Show("Таск 1 выполнил студент группы ПКТб26-1 Ющенков Данил Петрович", "Сообщение", MessageBoxButtons.OK);
    }

    private void textBoxOutput_Res_TextChanged(object sender, EventArgs e)
    {

    }

    private void textBoxInput_Start_Val_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != 8 && e.KeyChar != '-')
        {
            e.Handled = true;
        }
    }
}
