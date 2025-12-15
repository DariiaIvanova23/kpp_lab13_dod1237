using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kpp14_dod17
{
    public class TSklad
    {
        public DataTable TabSklad = new DataTable();
        public DataView SkladView;
        public string FiltrCriteria = "";
        public string SortCriteria = "";

        // Довідники
        public DataTable DovGrupa = new DataTable();
        public DataTable DovProvider = new DataTable();
        public DataTable DovUnit = new DataTable();

        public TSklad()
        {
            // Створення колонок з типами
            TabSklad.Columns.Add("N_пп", typeof(int));
            TabSklad.Columns.Add("Група", typeof(string));
            TabSklad.Columns.Add("Назва", typeof(string));
            TabSklad.Columns.Add("Виробник", typeof(string));
            TabSklad.Columns.Add("Постачальник", typeof(string));
            TabSklad.Columns.Add("Од_вим", typeof(string));
            TabSklad.Columns.Add("Кількість", typeof(int));
            TabSklad.Columns.Add("Ціна", typeof(decimal));
            TabSklad.Columns.Add("Вартість", typeof(decimal));

            SkladView = new DataView(TabSklad);
            InitDictionaries();
        }

        private void InitDictionaries()
        {
            // Заповнення початковими даними
            DovGrupa.Columns.Add("Група");
            DovProvider.Columns.Add("Постачальник");
            DovUnit.Columns.Add("Од_вим");

            DovGrupa.Rows.Add("Книги"); DovGrupa.Rows.Add("Електроніка");
            DovProvider.Rows.Add("Rozetka"); DovProvider.Rows.Add("Prom");
            DovUnit.Rows.Add("шт."); DovUnit.Rows.Add("кг");
        }

        public void TSkladAddRow(string gr, string naz, string vyr, string post, string od, int cnt, decimal pr)
        {
            DataRow row = TabSklad.NewRow();
            int nextId = 1;
            if (TabSklad.Rows.Count > 0)
                try { nextId = Convert.ToInt32(TabSklad.Compute("MAX([N_пп])", "")) + 1; } catch { }

            row["N_пп"] = nextId;
            row["Група"] = gr;
            row["Назва"] = naz;
            row["Виробник"] = vyr;
            row["Постачальник"] = post;
            row["Од_вим"] = od;
            row["Кількість"] = cnt;
            row["Ціна"] = pr;
            row["Вартість"] = cnt * pr;
            TabSklad.Rows.Add(row);
        }

        public void ColumnPropSet(DataGridView DGV)
        {
            DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            DGV.Columns["N_пп"].HeaderText = "№";
            DGV.Columns["N_пп"].FillWeight = 5;

            DGV.Columns["Група"].FillWeight = 12;
            DGV.Columns["Назва"].FillWeight = 25;
            DGV.Columns["Виробник"].FillWeight = 12;

            if (DGV.Columns.Contains("Постачальник"))
                DGV.Columns["Постачальник"].FillWeight = 12;

            if (DGV.Columns.Contains("Од_вим"))
            {
                DGV.Columns["Од_вим"].HeaderText = "Од.";
                DGV.Columns["Од_вим"].FillWeight = 6;
            }

            DGV.Columns["Кількість"].FillWeight = 8;
            DGV.Columns["Ціна"].FillWeight = 10;

            DGV.Columns["Вартість"].ReadOnly = true;
            DGV.Columns["Вартість"].DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            DGV.Columns["Вартість"].FillWeight = 10;
        }

        // Додавання випадаючих списків у таблицю
        public void CreateComboBoxColumns(DataGridView dgv)
        {
            AddCombo(dgv, DovGrupa, "Група", "Група");
            AddCombo(dgv, DovProvider, "Постачальник", "Постачальник");
            AddCombo(dgv, DovUnit, "Од_вим", "Од.");
        }

        private void AddCombo(DataGridView dgv, DataTable src, string colName, string header)
        {
            if (dgv.Columns.Contains(colName))
            {
                int idx = dgv.Columns[colName].Index;
                dgv.Columns.Remove(colName);

                DataGridViewComboBoxColumn cmb = new DataGridViewComboBoxColumn();
                cmb.DataPropertyName = colName;
                cmb.Name = colName;
                cmb.HeaderText = header;
                cmb.DataSource = src;
                cmb.DisplayMember = src.Columns[0].ColumnName;
                cmb.ValueMember = src.Columns[0].ColumnName;
                cmb.FlatStyle = FlatStyle.Flat;

                dgv.Columns.Insert(idx, cmb);
            }
        }

        // Робота з файлами
        public void ZapTabFile()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "SkladData.txt");
            try
            {
                using (StreamWriter sw = new StreamWriter(path))
                {
                    foreach (DataRow r in TabSklad.Rows)
                    {
                        string line = string.Format("{0};{1};{2};{3};{4};{5};{6}",
                            r["Група"], r["Назва"], r["Виробник"], r["Постачальник"], r["Од_вим"], r["Кількість"], r["Ціна"]);
                        sw.WriteLine(line);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка запису: " + ex.Message); }
        }

        public void ReadTabFile()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "SkladData.txt");
            if (!File.Exists(path)) return;
            TabSklad.Rows.Clear();
            try
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        string[] p = line.Split(';');
                        if (p.Length >= 7)
                        {
                            int k; decimal c;
                            int.TryParse(p[5], out k); decimal.TryParse(p[6], out c);
                            TSkladAddRow(p[0], p[1], p[2], p[3], p[4], k, c);
                        }
                    }
                }
            }
            catch { }
        }

        // Стандартні методи (Фільтр, Сортування, Пошук, Суми)
        public void ApplyFilter(string f, DataGridView d) { try { SkladView.RowFilter = f; FiltrCriteria = f; } catch { SkladView.RowFilter = ""; } }
        public void ApplySort(string s, DataGridView d) { try { SkladView.Sort = s; SortCriteria = s; } catch { } }
        public void SearchByName(string n, DataGridView d)
        {
            d.ClearSelection();
            foreach (DataGridViewRow r in d.Rows)
            {
                if (r.Cells["Назва"].Value != null && r.Cells["Назва"].Value.ToString().ToLower().Contains(n.ToLower()))
                    r.Selected = true;
            }
        }
        public void CalculateTotals(DataGridView dSum)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Група"); dt.Columns.Add("Вартість", typeof(decimal));
            DataTable dist = TabSklad.DefaultView.ToTable(true, "Група");
            foreach (DataRow r in dist.Rows)
            {
                string g = r["Група"].ToString();
                object sum = TabSklad.Compute("Sum(Вартість)", $"Група='{g}'");
                dt.Rows.Add(g, sum == DBNull.Value ? 0 : sum);
            }
            dSum.DataSource = dt;
            dSum.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}