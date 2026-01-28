using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Kutuphane.BLL;
using Kutuphane.Models;

namespace Kutuphane.UI
{
    public partial class FrmOgrenci : Form
    {
        private readonly StudentService _service = new StudentService();
        private readonly Kutuphane.BLL.LoanService _loanService = new Kutuphane.BLL.LoanService();
        private DataGridView dgv = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Button btnTrack = null!;
        private Button btnDashboard = null!;
        private TextBox txtSearch = null!;

        private System.Data.DataTable? _studentsTable;
        private Label lblTotalFines = null!;

        public FrmOgrenci()
        {
            InitializeComponent();
            SetupControls();
            LoadStudents();
        }

        private void SetupControls()
        {
            // Make UI larger and more readable
            this.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.Size = new Size(1120, 720);
            this.StartPosition = FormStartPosition.CenterScreen;

            dgv = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(1085, 480),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 32 },
                BorderStyle = BorderStyle.FixedSingle
            };

            dgv.CellDoubleClick += Dgv_CellDoubleClick;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;

            btnAdd = new Button { Text = "Ekle", Location = new Point(15, 505), Size = new Size(110, 40), Font = new Font("Segoe UI", 10F) };
            btnEdit = new Button { Text = "Düzenle", Location = new Point(135, 505), Size = new Size(110, 40), Font = new Font("Segoe UI", 10F) };
            btnDelete = new Button { Text = "Sil", Location = new Point(255, 505), Size = new Size(110, 40), Font = new Font("Segoe UI", 10F) };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            btnTrack = new Button { Text = "Kitap Takip", Location = new Point(375, 505), Size = new Size(130, 40), Font = new Font("Segoe UI", 10F) };
            btnTrack.Click += BtnTrack_Click;

            btnDashboard = new Button { Text = "Dashboard", Location = new Point(515, 505), Size = new Size(130, 40), Font = new Font("Segoe UI", 10F) };
            btnDashboard.Click += BtnDashboard_Click;

            txtSearch = new TextBox { Location = new Point(15, 555), Width = 280, Height = 30, Font = new Font("Segoe UI", 10F) };
            try
            {
                var prop = txtSearch.GetType().GetProperty("PlaceholderText");
                if (prop != null && prop.CanWrite) prop.SetValue(txtSearch, "Ad veya Soyad ile ara");
            }
            catch { }
            txtSearch.TextChanged += TxtSearch_TextChanged;

            lblTotalFines = new Label { Location = new Point(310, 555), Width = 350, Height = 30, Font = new Font("Segoe UI", 10F, FontStyle.Bold), BorderStyle = BorderStyle.None };


            Controls.Add(dgv);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnTrack);
            Controls.Add(btnDashboard);
            Controls.Add(txtSearch);
            Controls.Add(lblTotalFines);
        }

        private void LoadStudents()
        {
            try
            {
                _studentsTable = _service.GetAllStudents();

                // add Debt column if missing
                if (!_studentsTable.Columns.Contains("Debt"))
                {
                    _studentsTable.Columns.Add(new System.Data.DataColumn("Debt", typeof(double)) { DefaultValue = 0.0 });
                }

                // compute fines per student
                foreach (System.Data.DataRow r in _studentsTable.Rows)
                {
                    try
                    {
                        var id = r["Id"] == System.DBNull.Value ? -1 : Convert.ToInt32(r["Id"]);
                        if (id > 0)
                        {
                            var fine = _loanService.GetTotalFinesByStudent(id);
                            r["Debt"] = fine;
                        }
                    }
                    catch { r["Debt"] = 0.0; }
                }

                dgv.DataSource = _studentsTable;
                
                // Hide internal ID columns
                if (dgv.Columns.Contains("ÖğrenciID")) dgv.Columns["ÖğrenciID"].Visible = false;
                if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
                
                // Hide duplicate Debt column - Access schema has Borç already
                if (dgv.Columns.Contains("Debt")) dgv.Columns["Debt"].Visible = false;
                
                // Display Access columns with Turkish headers
                if (dgv.Columns.Contains("ÖğrenciNo")) dgv.Columns["ÖğrenciNo"].HeaderText = "Öğrenci No";
                if (dgv.Columns.Contains("İsimSoyisim")) dgv.Columns["İsimSoyisim"].HeaderText = "İsim Soyadı";
                if (dgv.Columns.Contains("Bölüm")) dgv.Columns["Bölüm"].HeaderText = "Bölüm";
                if (dgv.Columns.Contains("Telefon")) dgv.Columns["Telefon"].HeaderText = "Telefon";
                if (dgv.Columns.Contains("Borç"))
                {
                    dgv.Columns["Borç"].HeaderText = "Borç (Manat)";
                    dgv.Columns["Borç"].DefaultCellStyle.Format = "N2";
                }

                // color rows: qaytarılmışlar yaşıl, qaytarılmamışlar vaxtı keçibsə qırmızı, yoxsa mavi
                double total = 0.0;
                foreach (DataGridViewRow gr in dgv.Rows)
                {
                    try
                    {
                        if (gr.DataBoundItem is System.Data.DataRowView drv)
                        {
                            // Borc hesabı (əvvəlki kimi)
                            var debt = drv.Row.Table.Columns.Contains("Debt") ? Convert.ToDouble(drv["Debt"]) : 0.0;
                            total += debt;

                            // Rəngləmə məntiqi
                            bool isReturned = false;
                            object? retObj = null;
                            if (drv.Row.Table.Columns.Contains("Iadeedildimi")) retObj = drv["Iadeedildimi"];
                            else if (drv.Row.Table.Columns.Contains("IadeEdildimi")) retObj = drv["IadeEdildimi"];
                            else if (drv.Row.Table.Columns.Contains("iadeEdildimi")) retObj = drv["iadeEdildimi"];
                            if (retObj != null && retObj != DBNull.Value)
                            {
                                if (retObj is bool b) isReturned = b;
                                else if (retObj is DateTime) isReturned = true;
                                else bool.TryParse(retObj.ToString(), out isReturned);
                            }

                            Color rowColor = Color.White;
                            if (isReturned)
                            {
                                rowColor = Color.LightGreen;
                            }
                            else
                            {
                                // Vaxtı keçibsə qırmızı, yoxsa mavi
                                object? dueObj = null;
                                if (drv.Row.Table.Columns.Contains("IadeetmeTar")) dueObj = drv["IadeetmeTar"];
                                else if (drv.Row.Table.Columns.Contains("IadeetmeTarihi")) dueObj = drv["IadeetmeTarihi"];
                                else if (drv.Row.Table.Columns.Contains("iadeetmeTarihi")) dueObj = drv["iadeetmeTarihi"];
                                else if (drv.Row.Table.Columns.Contains("DueDate")) dueObj = drv["DueDate"];
                                if (dueObj != null && dueObj != DBNull.Value)
                                {
                                    DateTime due = Convert.ToDateTime(dueObj);
                                    rowColor = due.Date < DateTime.Now.Date ? Color.IndianRed : Color.LightBlue;
                                }
                                else
                                {
                                    rowColor = Color.LightBlue;
                                }
                            }
                            gr.DefaultCellStyle.BackColor = rowColor;
                            gr.DefaultCellStyle.SelectionBackColor = rowColor;
                        }
                    }
                    catch { }
                }
                lblTotalFines.Text = $"Toplam Borç: {total:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenciler yüklenirken hata: " + ex.Message);
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                if (_studentsTable == null) return;
                var dv = _studentsTable.DefaultView;
                var txt = txtSearch.Text.Trim().Replace("'", "''");
                if (string.IsNullOrEmpty(txt)) dv.RowFilter = string.Empty;
                else dv.RowFilter = $"FirstName LIKE '%{txt}%' OR LastName LIKE '%{txt}%';";
                dgv.DataSource = dv;
            }
            catch { }
        }

        private void Dgv_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!(dgv.Rows[e.RowIndex].DataBoundItem is System.Data.DataRowView drv)) return;
            var s = new Student
            {
                Id = Convert.ToInt32(drv["Id"]),
                FirstName = Convert.ToString(drv["FirstName"]) ?? string.Empty,
                LastName = Convert.ToString(drv["LastName"]) ?? string.Empty,
                Class = Convert.ToString(drv["Class"]) ?? string.Empty,
                Email = Convert.ToString(drv["Email"]) ?? string.Empty
            };

            using (var f = new StudentEditForm(s))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    var updated = f.GetStudent();
                    updated.Id = s.Id;
                    _service.UpdateStudent(updated);
                    LoadStudents();
                }
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using (var f = new StudentEditForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    var s = f.GetStudent();
                    _service.AddStudent(s);
                    LoadStudents();
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (!(dgv.CurrentRow.DataBoundItem is DataRowView drv)) return;

            var s = new Student
            {
                Id = Convert.ToInt32(drv["Id"]),
                FirstName = Convert.ToString(drv["FirstName"]) ?? string.Empty,
                LastName = Convert.ToString(drv["LastName"]) ?? string.Empty,
                Class = Convert.ToString(drv["Class"]) ?? string.Empty,
                Email = Convert.ToString(drv["Email"]) ?? string.Empty
            };

            using (var f = new StudentEditForm(s))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    var updated = f.GetStudent();
                    updated.Id = s.Id;
                    _service.UpdateStudent(updated);
                    LoadStudents();
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (!(dgv.CurrentRow.DataBoundItem is DataRowView drv)) return;

            var id = Convert.ToInt32(drv["Id"]);
            if (MessageBox.Show("Öğrenciyi silmek istediğinize emin misiniz?", "Sil", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _service.DeleteStudent(id);
                LoadStudents();
            }
        }

        private void BtnTrack_Click(object? sender, EventArgs e)
        {
            using (var f = new FrmKitapTakip())
            {
                f.ShowDialog(this);
            }
        }

        private void BtnDashboard_Click(object? sender, EventArgs e)
        {
            using (var f = new FrmDashboard())
            {
                f.ShowDialog(this);
            }
        }

        private class StudentEditForm : Form
        {
            private TextBox txtFirst = null!;
            private TextBox txtLast = null!;
            private TextBox txtClass = null!;
            private TextBox txtEmail = null!;

            public StudentEditForm()
            {
                Initialize();
            }

            public StudentEditForm(Student s) : this()
            {
                txtFirst.Text = s.FirstName;
                txtLast.Text = s.LastName;
                txtClass.Text = s.Class;
                txtEmail.Text = s.Email;
                // Ensure non-null values
                txtFirst.Text ??= string.Empty;
                txtLast.Text ??= string.Empty;
                txtClass.Text ??= string.Empty;
                txtEmail.Text ??= string.Empty;
            }

            private void Initialize()
            {
                Text = "Öğrenci";
                Size = new Size(420, 300);
                Font = new Font("Segoe UI", 10F);

                var lbl1 = new Label { Text = "Ad:", Location = new Point(10, 15), AutoSize = true, Font = new Font("Segoe UI", 10F) };
                txtFirst = new TextBox { Location = new Point(110, 12), Width = 280, Font = new Font("Segoe UI", 10F) };

                var lbl2 = new Label { Text = "Soyad:", Location = new Point(10, 55), AutoSize = true, Font = new Font("Segoe UI", 10F) };
                txtLast = new TextBox { Location = new Point(110, 52), Width = 280, Font = new Font("Segoe UI", 10F) };

                var lbl3 = new Label { Text = "Sınıf:", Location = new Point(10, 95), AutoSize = true, Font = new Font("Segoe UI", 10F) };
                txtClass = new TextBox { Location = new Point(110, 92), Width = 280, Font = new Font("Segoe UI", 10F) };

                var lbl4 = new Label { Text = "Email:", Location = new Point(10, 135), AutoSize = true, Font = new Font("Segoe UI", 10F) };
                txtEmail = new TextBox { Location = new Point(110, 132), Width = 280, Font = new Font("Segoe UI", 10F) };

                var btnOk = new Button { Text = "Tamam", DialogResult = DialogResult.OK, Location = new Point(110, 180), Size = new Size(110, 38), Font = new Font("Segoe UI", 10F) };
                var btnCancel = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Location = new Point(250, 180), Size = new Size(110, 38), Font = new Font("Segoe UI", 10F) };

                Controls.AddRange(new Control[] { lbl1, txtFirst, lbl2, txtLast, lbl3, txtClass, lbl4, txtEmail, btnOk, btnCancel });
                AcceptButton = btnOk;
                CancelButton = btnCancel;
                btnOk.Click += BtnOk_Click;
            }

            public Student GetStudent()
            {
                return new Student
                {
                    FirstName = txtFirst.Text.Trim(),
                    LastName = txtLast.Text.Trim(),
                    Class = txtClass.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };
            }

            private void BtnOk_Click(object? sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtLast.Text))
                {
                    MessageBox.Show("Ad ve Soyad boş olamaz.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                }
            }
        }
    }
}
