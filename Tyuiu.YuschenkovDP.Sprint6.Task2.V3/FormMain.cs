using Tyuiu.YuschenkovDP.Sprint6.Task2.V3.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task2.V3;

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
            dataGridViewFunction.Rows.Clear();
            chartFunction.Series[0].Points.Clear();
            for (int i = 0; i < valueArray.Length; i++)
            {
                dataGridViewFunction.Rows.Add(startVal, valueArray[i]);
                chartFunction.Series[0].Points.AddXY(startVal, valueArray[i]);
                startVal++;
            }



        }
        catch
        {
            MessageBox.Show("Введены некоретные данные", "Сообщение", MessageBoxButtons.OK);
        }
    }

    private void buttonHelp_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 2 выполнил студент группы ПКТб26-1 Ющенков Данил Петрович", "Сообщение", MessageBoxButtons.OK);
    }

    private void textBoxInput_Start_Val_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != 8 && e.KeyChar != '-')
        {
            e.Handled = true;
        }
    }
}
