using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kurovaya
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
        }

        private void closebutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            int NumbersUnknows = Convert.ToInt32(comboBox1.SelectedIndex);
            Form2 Form2 = new Form2(NumbersUnknows);
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите количество неизвестных");
            } else
            {
                this.Hide();
                Form2.Show();
            }
        }
    }
}
