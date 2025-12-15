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
    public partial class Form1 : Form
    {
        private TSklad _sklad;
        public static string DialogResultValue = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _sklad = new TSklad();

            dgvSklad.DataSource = _sklad.SkladView;

            // Налаштовуємо колонки
            _sklad.CreateComboBoxColumns(dgvSklad);
            _sklad.ColumnPropSet(dgvSklad);

            RefreshCombos();

            // Щоб не було помилок DataError
            dgvSklad.DataError += (s, ev) => { ev.ThrowException = false; ev.Cancel = false; };
            // Динамічний перерахунок
            dgvSklad.CellValueChanged += DgvSklad_CellValueChanged;
        }

        private void RefreshCombos()
        {
            cmbGroup.DataSource = _sklad.DovGrupa; cmbGroup.DisplayMember = "Група";
            cmbProvider.DataSource = _sklad.DovProvider; cmbProvider.DisplayMember = "Постачальник";
            cmbUnit.DataSource = _sklad.DovUnit; cmbUnit.DisplayMember = "Од_вим";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNazva.Text)) { MessageBox.Show("Назва обов'язкова!"); return; }
                int k; decimal c;
                if (!int.TryParse(txtKilkist.Text, out k)) { MessageBox.Show("Некоректна кількість"); return; }
                if (!decimal.TryParse(txtCina.Text, out c)) { MessageBox.Show("Некоректна ціна"); return; }

                _sklad.TSkladAddRow(cmbGroup.Text, txtNazva.Text, txtVyrobnyk.Text,
                                    cmbProvider.Text, cmbUnit.Text, k, c);
                _sklad.CalculateTotals(dgvSum);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void menuEditDict_Click(object sender, EventArgs e)
        {
            FDictionaries f = new FDictionaries(_sklad.DovGrupa, _sklad.DovProvider, _sklad.DovUnit);
            f.ShowDialog();
            RefreshCombos(); // Оновити списки після редагування
            dgvSklad.Refresh();
        }

        // Решта меню
        private void menuSave_Click(object sender, EventArgs e) => _sklad.ZapTabFile();
        private void menuRead_Click(object sender, EventArgs e) { _sklad.ReadTabFile(); _sklad.CalculateTotals(dgvSum); }
        private void menuSetFilter_Click(object sender, EventArgs e)
        {
            ShowDialogInput("Фільтр (Група = '...')", _sklad.FiltrCriteria);
            if (DialogResultValue != null) _sklad.ApplyFilter(DialogResultValue, dgvSklad);
        }
        private void menuClearFilter_Click(object sender, EventArgs e) => _sklad.ApplyFilter("", dgvSklad);
        private void menuSetSort_Click(object sender, EventArgs e)
        {
            ShowDialogInput("Сортування", _sklad.SortCriteria);
            if (DialogResultValue != null) _sklad.ApplySort(DialogResultValue, dgvSklad);
        }
        private void menuFindName_Click(object sender, EventArgs e)
        {
            ShowDialogInput("Назва:", "");
            if (DialogResultValue != null) _sklad.SearchByName(DialogResultValue, dgvSklad);
        }

        private void ShowDialogInput(string t, string v)
        {
            DialogResultValue = v; FServ f = new FServ(); f.Text = t; f.ShowDialog();
        }

        private void DgvSklad_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string c = dgvSklad.Columns[e.ColumnIndex].Name;
            if (c == "Ціна" || c == "Кількість")
            {
                try
                {
                    var r = dgvSklad.Rows[e.RowIndex];
                    r.Cells["Вартість"].Value = Convert.ToInt32(r.Cells["Кількість"].Value) * Convert.ToDecimal(r.Cells["Ціна"].Value);
                    _sklad.CalculateTotals(dgvSum);
                }
                catch { }
            }
        }
    }
}