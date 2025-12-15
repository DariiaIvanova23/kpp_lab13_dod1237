using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kpp14_dod17
{
    public partial class FServ : Form
    {
        public FServ()
        {
            InitializeComponent();
            // Встановлюємо значення у поле при відкритті
            if (Form1.DialogResultValue != null)
            {
                txtInput.Text = Form1.DialogResultValue;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // Повертаємо значення у головну форму
            Form1.DialogResultValue = txtInput.Text;
            this.Close();
        }
    }
}
