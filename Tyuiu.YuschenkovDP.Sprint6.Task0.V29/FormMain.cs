using Tyuiu.YuschenkovDP.Sprint6.Task0.V29.Lib;
namespace Tyuiu.YuschenkovDP.Sprint6.Task0.V29
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        public FormMain()
        {
            InitializeComponent();
            textBoxInput_X.Text = "3";
        }

        private void ButtonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы ПКТб26-1 Ющенков Данил Петрович", "Сообщение", MessageBoxButtons.OK);
        }


        private void ButtonRes_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxOutput_Res.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxInput_X.Text)));
            }
            catch
            {
                MessageBox.Show("Введены некоретные данные", "Сообщение", MessageBoxButtons.OK);
            }

        }

        private void textBoxInput_X_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }
    }
}
