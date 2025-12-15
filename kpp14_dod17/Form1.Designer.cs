namespace kpp14_dod17
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRead = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDict = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEditDict = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFilter = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSetFilter = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClearFilter = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSort = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSetSort = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFindName = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvSklad = new System.Windows.Forms.DataGridView();
            this.panelInput = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNazva = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtVyrobnyk = new System.Windows.Forms.TextBox();
            this.labelProv = new System.Windows.Forms.Label();
            this.cmbProvider = new System.Windows.Forms.ComboBox();
            this.labelUnit = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCina = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtKilkist = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvSum = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSklad)).BeginInit();
            this.panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSum)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuDict,
            this.menuFilter,
            this.menuSort,
            this.menuSearch});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1100, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSave,
            this.menuRead});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(48, 20);
            this.menuFile.Text = "Файл";
            // 
            // menuSave
            // 
            this.menuSave.Name = "menuSave";
            this.menuSave.Size = new System.Drawing.Size(124, 22);
            this.menuSave.Text = "Записати";
            this.menuSave.Click += new System.EventHandler(this.menuSave_Click);
            // 
            // menuRead
            // 
            this.menuRead.Name = "menuRead";
            this.menuRead.Size = new System.Drawing.Size(124, 22);
            this.menuRead.Text = "Зчитати";
            this.menuRead.Click += new System.EventHandler(this.menuRead_Click);
            // 
            // menuDict
            // 
            this.menuDict.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuEditDict});
            this.menuDict.Name = "menuDict";
            this.menuDict.Size = new System.Drawing.Size(76, 20);
            this.menuDict.Text = "Довідники";
            // 
            // menuEditDict
            // 
            this.menuEditDict.Name = "menuEditDict";
            this.menuEditDict.Size = new System.Drawing.Size(144, 22);
            this.menuEditDict.Text = "Редагувати...";
            this.menuEditDict.Click += new System.EventHandler(this.menuEditDict_Click);
            // 
            // menuFilter
            // 
            this.menuFilter.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSetFilter,
            this.menuClearFilter});
            this.menuFilter.Name = "menuFilter";
            this.menuFilter.Size = new System.Drawing.Size(57, 20);
            this.menuFilter.Text = "Фільтр";
            // 
            // menuSetFilter
            // 
            this.menuSetFilter.Name = "menuSetFilter";
            this.menuSetFilter.Size = new System.Drawing.Size(137, 22);
            this.menuSetFilter.Text = "Встановити";
            this.menuSetFilter.Click += new System.EventHandler(this.menuSetFilter_Click);
            // 
            // menuClearFilter
            // 
            this.menuClearFilter.Name = "menuClearFilter";
            this.menuClearFilter.Size = new System.Drawing.Size(137, 22);
            this.menuClearFilter.Text = "Зняти";
            this.menuClearFilter.Click += new System.EventHandler(this.menuClearFilter_Click);
            // 
            // menuSort
            // 
            this.menuSort.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSetSort});
            this.menuSort.Name = "menuSort";
            this.menuSort.Size = new System.Drawing.Size(82, 20);
            this.menuSort.Text = "Сортування";
            // 
            // menuSetSort
            // 
            this.menuSetSort.Name = "menuSetSort";
            this.menuSetSort.Size = new System.Drawing.Size(137, 22);
            this.menuSetSort.Text = "Встановити";
            this.menuSetSort.Click += new System.EventHandler(this.menuSetSort_Click);
            // 
            // menuSearch
            // 
            this.menuSearch.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFindName});
            this.menuSearch.Name = "menuSearch";
            this.menuSearch.Size = new System.Drawing.Size(58, 20);
            this.menuSearch.Text = "Пошук";
            // 
            // menuFindName
            // 
            this.menuFindName.Name = "menuFindName";
            this.menuFindName.Size = new System.Drawing.Size(129, 22);
            this.menuFindName.Text = "За назвою";
            this.menuFindName.Click += new System.EventHandler(this.menuFindName_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 24);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvSklad);
            this.splitContainer1.Panel1.Controls.Add(this.panelInput);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvSum);
            this.splitContainer1.Size = new System.Drawing.Size(1100, 576);
            this.splitContainer1.SplitterDistance = 400;
            this.splitContainer1.TabIndex = 1;
            // 
            // dgvSklad
            // 
            this.dgvSklad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSklad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSklad.Location = new System.Drawing.Point(0, 75);
            this.dgvSklad.Name = "dgvSklad";
            this.dgvSklad.Size = new System.Drawing.Size(1100, 325);
            this.dgvSklad.TabIndex = 1;
            // 
            // panelInput
            // 
            this.panelInput.BackColor = System.Drawing.Color.LightSkyBlue;
            this.panelInput.Controls.Add(this.label1);
            this.panelInput.Controls.Add(this.cmbGroup);
            this.panelInput.Controls.Add(this.label2);
            this.panelInput.Controls.Add(this.txtNazva);
            this.panelInput.Controls.Add(this.label3);
            this.panelInput.Controls.Add(this.txtVyrobnyk);
            this.panelInput.Controls.Add(this.labelProv);
            this.panelInput.Controls.Add(this.cmbProvider);
            this.panelInput.Controls.Add(this.labelUnit);
            this.panelInput.Controls.Add(this.cmbUnit);
            this.panelInput.Controls.Add(this.label4);
            this.panelInput.Controls.Add(this.txtCina);
            this.panelInput.Controls.Add(this.label5);
            this.panelInput.Controls.Add(this.txtKilkist);
            this.panelInput.Controls.Add(this.btnAdd);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInput.Location = new System.Drawing.Point(0, 0);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(1100, 75);
            this.panelInput.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Група";
            // 
            // cmbGroup
            // 
            this.cmbGroup.FormattingEnabled = true;
            this.cmbGroup.Location = new System.Drawing.Point(5, 25);
            this.cmbGroup.Name = "cmbGroup";
            this.cmbGroup.Size = new System.Drawing.Size(100, 21);
            this.cmbGroup.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(115, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Назва";
            // 
            // txtNazva
            // 
            this.txtNazva.Location = new System.Drawing.Point(115, 25);
            this.txtNazva.Name = "txtNazva";
            this.txtNazva.Size = new System.Drawing.Size(150, 20);
            this.txtNazva.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(275, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Виробник";
            // 
            // txtVyrobnyk
            // 
            this.txtVyrobnyk.Location = new System.Drawing.Point(275, 25);
            this.txtVyrobnyk.Name = "txtVyrobnyk";
            this.txtVyrobnyk.Size = new System.Drawing.Size(100, 20);
            this.txtVyrobnyk.TabIndex = 5;
            // 
            // labelProv
            // 
            this.labelProv.AutoSize = true;
            this.labelProv.Location = new System.Drawing.Point(385, 5);
            this.labelProv.Name = "labelProv";
            this.labelProv.Size = new System.Drawing.Size(79, 13);
            this.labelProv.TabIndex = 6;
            this.labelProv.Text = "Постачальник";
            // 
            // cmbProvider
            // 
            this.cmbProvider.FormattingEnabled = true;
            this.cmbProvider.Location = new System.Drawing.Point(385, 25);
            this.cmbProvider.Name = "cmbProvider";
            this.cmbProvider.Size = new System.Drawing.Size(120, 21);
            this.cmbProvider.TabIndex = 7;
            // 
            // labelUnit
            // 
            this.labelUnit.AutoSize = true;
            this.labelUnit.Location = new System.Drawing.Point(515, 5);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Size = new System.Drawing.Size(24, 13);
            this.labelUnit.TabIndex = 8;
            this.labelUnit.Text = "Од.";
            // 
            // cmbUnit
            // 
            this.cmbUnit.FormattingEnabled = true;
            this.cmbUnit.Location = new System.Drawing.Point(515, 25);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(50, 21);
            this.cmbUnit.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(575, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Ціна";
            // 
            // txtCina
            // 
            this.txtCina.Location = new System.Drawing.Point(575, 25);
            this.txtCina.Name = "txtCina";
            this.txtCina.Size = new System.Drawing.Size(60, 20);
            this.txtCina.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(645, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "К-сть";
            // 
            // txtKilkist
            // 
            this.txtKilkist.Location = new System.Drawing.Point(645, 25);
            this.txtKilkist.Name = "txtKilkist";
            this.txtKilkist.Size = new System.Drawing.Size(50, 20);
            this.txtKilkist.TabIndex = 13;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(710, 23);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 25);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgvSum
            // 
            this.dgvSum.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSum.Location = new System.Drawing.Point(0, 0);
            this.dgvSum.Name = "dgvSum";
            this.dgvSum.Size = new System.Drawing.Size(1100, 172);
            this.dgvSum.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Склад (Повна версія)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSklad)).EndInit();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuSave;
        private System.Windows.Forms.ToolStripMenuItem menuRead;
        private System.Windows.Forms.ToolStripMenuItem menuDict;
        private System.Windows.Forms.ToolStripMenuItem menuEditDict;
        private System.Windows.Forms.ToolStripMenuItem menuFilter;
        private System.Windows.Forms.ToolStripMenuItem menuSetFilter;
        private System.Windows.Forms.ToolStripMenuItem menuClearFilter;
        private System.Windows.Forms.ToolStripMenuItem menuSort;
        private System.Windows.Forms.ToolStripMenuItem menuSetSort;
        private System.Windows.Forms.ToolStripMenuItem menuSearch;
        private System.Windows.Forms.ToolStripMenuItem menuFindName;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dgvSklad;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNazva;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtVyrobnyk;
        private System.Windows.Forms.Label labelProv;
        private System.Windows.Forms.ComboBox cmbProvider;
        private System.Windows.Forms.Label labelUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCina;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtKilkist;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dgvSum;
    }
}
