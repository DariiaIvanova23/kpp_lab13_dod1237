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
    public partial class FDictionaries : Form
    {
        // Конструктор приймає три таблиці
        public FDictionaries(DataTable dtGroups, DataTable dtProviders, DataTable dtUnits)
        {
            InitializeComponent(); // Цей метод викликається з Designer.cs

            // Прив'язуємо дані
            dgvGroups.DataSource = dtGroups;
            dgvProviders.DataSource = dtProviders;
            dgvUnits.DataSource = dtUnits;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
