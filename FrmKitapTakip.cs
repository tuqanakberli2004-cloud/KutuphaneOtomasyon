using System.Collections.Generic;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Kutuphane.BLL;

namespace Kutuphane.UI
{
    public partial class FrmKitapTakip : Form
    {
        private readonly BookService _bookService = new BookService();
        private readonly LoanService _loanService = new LoanService();
        // private Button btnUndoReturn;
        public FrmKitapTakip()
        {
            InitializeComponent();
            // Bütün yazılar qara olsun
            dgvHistory.DefaultCellStyle.ForeColor = Color.Black;
            dgvHistory.DefaultCellStyle.SelectionForeColor = Color.Black;
            LoadBooks();
            // İade Geri Al butonu silindi
        }
        // BtnUndoReturn_Click metodu silindi

        private void DgvHistory_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dtpReturn != null && dtpReturn.Enabled)
                {
                    dtpReturn.Focus();
                }
            }
            catch { }
        }

        private void LoadBooks()
        {
            try
            {
                var dt = _bookService.GetAllBooks();
                
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Veritabanında kitap bulunamadı.");
                    return;
                }

                // Dinamik olarak doğru column adlarını bul
                string? displayColumn = null;
                string? valueColumn = null;
                
                // DisplayMember aday adları
                        string[] displayCandidates = { "KitabinIsmi", "KitabınIsmi", "Kitabınİsmi", "Kitabinismi", "KiatbinIsmi", "KiatbinIsmi", "KiatbinIsmı", "Title", "Ad", "Baslik" };
                foreach (var col in displayCandidates)
                {
                    if (dt.Columns.Contains(col))
                    {
                        displayColumn = col;
                        break;
                    }
                }
                
                // ValueMember aday adları
                        string[] valueCandidates = { "KitapId", "KitapID", "Id" };
                foreach (var col in valueCandidates)
                {
                    if (dt.Columns.Contains(col))
                    {
                        valueColumn = col;
                        break;
                    }
                }
                
                        if (displayColumn == null)
                        {
                            foreach (DataColumn col in dt.Columns)
                            {
                                if (col.DataType == typeof(string))
                                {
                                    displayColumn = col.ColumnName;
                                    break;
                                }
                            }
                        }

                        if (displayColumn == null || valueColumn == null)
                        {
                            MessageBox.Show("Veritabanı schema uyuşmuyor. Display: " + (displayColumn ?? "YOK") + ", Value: " + (valueColumn ?? "YOK"));
                            return;
                        }
                
                // Detach event handler before data binding
                cbBooks.SelectedIndexChanged -= CbBooks_SelectedIndexChanged;
                
                cbBooks.DisplayMember = displayColumn;
                cbBooks.ValueMember = valueColumn;
                cbBooks.DataSource = dt;
                
                // Reattach event handler after data binding is complete
                cbBooks.SelectedIndexChanged += CbBooks_SelectedIndexChanged;
                
                // Manually trigger the event for the first item if any rows exist
                if (dt.Rows.Count > 0)
                {
                    CbBooks_SelectedIndexChanged(null, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenirken hata: " + ex.Message);
            }
        }

        private void CbBooks_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbBooks.SelectedValue == null) return;
            ShowBookInfoAndHistory(Convert.ToInt32(cbBooks.SelectedValue));
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            var code = txtCode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Lütfen bir kitap kodu girin veya listeden seçin.");
                return;
            }

            // Find book by code in combo datasource
            if (cbBooks.DataSource is DataTable dt)
            {
                foreach (DataRow r in dt.Rows)
                {
                    string codeColumn = dt.Columns.Contains("KitapKodu") ? "KitapKodu" : "Code";
                    if (string.Equals((r[codeColumn] ?? string.Empty).ToString(), code, StringComparison.OrdinalIgnoreCase))
                    {
                        string idColumn = dt.Columns.Contains("KitapID") ? "KitapID" : "Id";
                        cbBooks.SelectedValue = Convert.ToInt32(r[idColumn]);
                        return;
                    }
                }
            }

            MessageBox.Show("Kod ile eşleşen kitap bulunamadı.");
        }

        private void ShowBookInfoAndHistory(int bookId)
        {
            try
            {
                // Show basic book info from combo selection
                if (cbBooks.DataSource is DataTable dt)
                {
                    // Doğru ID column adını bul
                    string idColumn = dt.Columns.Contains("KitapId") ? "KitapId" : (dt.Columns.Contains("KitapID") ? "KitapID" : "Id");
                    var rows = dt.Select($"{idColumn} = {bookId}");
                    if (rows.Length > 0)
                    {
                        var r = rows[0];
                        string kitapAdi = r.Table.Columns.Contains("KitabinIsmi") ? r["KitabinIsmi"].ToString() :
                                         r.Table.Columns.Contains("KitabınIsmi") ? r["KitabınIsmi"].ToString() :
                                         r.Table.Columns.Contains("Kitabınİsmi") ? r["Kitabınİsmi"].ToString() :
                                         r.Table.Columns.Contains("Title") ? r["Title"].ToString() : "";
                        string yazar = r.Table.Columns.Contains("Yazar") ? r["Yazar"].ToString() : (r.Table.Columns.Contains("Author") ? r["Author"].ToString() : "");
                        string kategori = r.Table.Columns.Contains("Kategori") ? r["Kategori"].ToString() : (r.Table.Columns.Contains("Genre") ? r["Genre"].ToString() : "");
                        string basim = r.Table.Columns.Contains("BasimTarihi") ? r["BasimTarihi"].ToString() : (r.Table.Columns.Contains("PubYear") ? r["PubYear"].ToString() : "");
                        string sayfa = r.Table.Columns.Contains("SayfaSayisi") ? r["SayfaSayisi"].ToString() : (r.Table.Columns.Contains("PageCount") ? r["PageCount"].ToString() : "");
                        string kitapKodu = r.Table.Columns.Contains("KitapKodu") ? r["KitapKodu"].ToString() : (r.Table.Columns.Contains("Code") ? r["Code"].ToString() : "");
                        
                        lblInfo.Text = $"Kod: {kitapKodu}  |  Başlık: {kitapAdi}  |  Yazar: {yazar}  |  Basım: {basim}  |  Tür: {kategori}  |  Sayfa: {sayfa}";
                    }
                    else
                    {
                        lblInfo.Text = "Kitap bilgisi bulunamadı.";
                    }
                }

                // Get loan history with error handling
                var history = _loanService.GetLoanHistoryByBook(bookId);

                // If FirstName/LastName empty, try filling from Students table
                if (history.Columns.Contains("FirstName") && history.Columns.Contains("LastName") && history.Columns.Contains("StudentId"))
                {
                    var ss = new Kutuphane.BLL.StudentService();
                    foreach (System.Data.DataRow row in history.Rows)
                    {
                        try
                        {
                            if ((row["FirstName"] == null || row["FirstName"] == System.DBNull.Value || string.IsNullOrWhiteSpace(row["FirstName"].ToString()))
                                || (row["LastName"] == null || row["LastName"] == System.DBNull.Value || string.IsNullOrWhiteSpace(row["LastName"].ToString())))
                            {
                                if (row["StudentId"] != null && row["StudentId"] != System.DBNull.Value)
                                {
                                    var sid = Convert.ToInt32(row["StudentId"]);
                                    var st = ss.GetStudentById(sid);
                                    if (st != null)
                                    {
                                        row["FirstName"] = st.FirstName;
                                        row["LastName"] = st.LastName;
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }

                // Bind history and hide confusing/internal columns (Id, BookId, StudentId, ReturnDate)
                dgvHistory.DataSource = history;
                if (dgvHistory.Columns.Contains("Id")) dgvHistory.Columns["Id"].Visible = false;
                if (dgvHistory.Columns.Contains("BookId")) dgvHistory.Columns["BookId"].Visible = false;
                if (dgvHistory.Columns.Contains("StudentId")) dgvHistory.Columns["StudentId"].Visible = false;
                if (dgvHistory.Columns.Contains("ReturnDate")) dgvHistory.Columns["ReturnDate"].Visible = false;

                // Add nicer column order if present
                if (dgvHistory.Columns.Contains("FirstName") && dgvHistory.Columns.Contains("LastName"))
                {
                    dgvHistory.Columns["FirstName"].HeaderText = "Ad";
                    dgvHistory.Columns["LastName"].HeaderText = "Soyad";
                }

                if (dgvHistory.Columns.Contains("LoanDate")) dgvHistory.Columns["LoanDate"].HeaderText = "Alış Tarihi";
                if (dgvHistory.Columns.Contains("DueDate")) dgvHistory.Columns["DueDate"].HeaderText = "Teslim Tarihi";
                if (dgvHistory.Columns.Contains("ReturnDate")) dgvHistory.Columns["ReturnDate"].HeaderText = "İade Tarihi";

                // Make grid rows selectable and focusable
                dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvHistory.MultiSelect = false;

                    // Allow editing only for DueDate column
                    dgvHistory.ReadOnly = false;
                    foreach (DataGridViewColumn c in dgvHistory.Columns)
                    {
                        c.ReadOnly = true;
                        if (string.Equals(c.Name, "DueDate", StringComparison.OrdinalIgnoreCase))
                        {
                            c.ReadOnly = false;
                            c.DefaultCellStyle.Format = "dd.MM.yyyy";
                            c.ValueType = typeof(DateTime);
                        }
                        if (string.Equals(c.Name, "ReturnDate", StringComparison.OrdinalIgnoreCase))
                        {
                            c.ReadOnly = true; // keep return date read-only (use İade Et)
                        }
                    }

                    dgvHistory.CellEndEdit -= DgvHistory_CellEndEdit;
                    dgvHistory.CellEndEdit += DgvHistory_CellEndEdit;
                // Configure date picker to be user friendly
                dtpReturn.Format = DateTimePickerFormat.Custom;
                dtpReturn.CustomFormat = "dd.MM.yyyy";
                dtpReturn.ShowUpDown = false;
                dtpReturn.Enabled = true;
                dtpReturn.BringToFront();
                dtpReturn.TabIndex = 0;

                // When user selects a row, move focus to date picker so they can type
                dgvHistory.SelectionChanged -= DgvHistory_SelectionChanged;
                dgvHistory.SelectionChanged += DgvHistory_SelectionChanged;

                // Color rows: returned = green, overdue (DueDate < today and not returned) = light red
                try
                {
                    foreach (DataGridViewRow gry in dgvHistory.Rows)
                    {
                        try
                        {
                            var drv = gry.DataBoundItem as System.Data.DataRowView;
                            if (drv == null) continue;

                            object? retObj = null;
                            if (drv.Row.Table.Columns.Contains("Iadeedildimi")) retObj = drv["Iadeedildimi"];
                            else if (drv.Row.Table.Columns.Contains("IadeEdildimi")) retObj = drv["IadeEdildimi"];
                            else if (drv.Row.Table.Columns.Contains("iadeEdildimi")) retObj = drv["iadeEdildimi"];
                            else if (drv.Row.Table.Columns.Contains("ReturnDate")) retObj = drv["ReturnDate"];

                            object? dueObj = null;
                            if (drv.Row.Table.Columns.Contains("IadeetmeTar")) dueObj = drv["IadeetmeTar"];
                            else if (drv.Row.Table.Columns.Contains("IadeetmeTarihi")) dueObj = drv["IadeetmeTarihi"];
                            else if (drv.Row.Table.Columns.Contains("iadeetmeTarihi")) dueObj = drv["iadeetmeTarihi"];
                            else if (drv.Row.Table.Columns.Contains("DueDate")) dueObj = drv["DueDate"];

                            bool isReturned = false;
                            if (retObj != null && retObj != System.DBNull.Value)
                            {
                                if (retObj is bool b) isReturned = b;
                                else if (retObj is DateTime) isReturned = true;
                                else
                                {
                                    bool.TryParse(retObj.ToString(), out isReturned);
                                }
                            }

                            Color rowColor;
                            if (isReturned)
                            {
                                rowColor = Color.LightGreen;
                            }
                            else
                            {
                                if (dueObj != null && dueObj != System.DBNull.Value)
                                {
                                    DateTime due = Convert.ToDateTime(dueObj);
                                    rowColor = due.Date < DateTime.Now.Date ? Color.IndianRed : Color.LightBlue;
                                }
                                else
                                {
                                    rowColor = Color.LightBlue;
                                }
                            }

                            gry.DefaultCellStyle.BackColor = rowColor;
                            gry.DefaultCellStyle.SelectionBackColor = rowColor;
                        }
                        catch { }
                    }
                }
                catch { }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ShowBookInfoAndHistory Error: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show("Kitap geçmişi yüklenirken hata: " + ex.Message, "Kitap Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReturn_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvHistory.CurrentRow == null)
                {
                    MessageBox.Show("Lütfen iade edilecek satırı seçin.");
                    return;
                }

                if (!(dgvHistory.CurrentRow.DataBoundItem is DataRowView drv))
                {
                    MessageBox.Show("Geçerli satırdan veri alınamıyor.");
                    return;
                }

                var loanId = Convert.ToInt32(drv["Id"]);
                var returnDate = dtpReturn?.Value.Date ?? DateTime.Now.Date;

                var ok = _loanService.ReturnBook(loanId, returnDate);
                if (ok)
                {
                    MessageBox.Show("İade kaydedildi.");
                    if (cbBooks.SelectedValue != null)
                        ShowBookInfoAndHistory(Convert.ToInt32(cbBooks.SelectedValue));
                }
                else
                {
                    MessageBox.Show("İade işlemi yapılamadı (zaten iade edilmiş veya kayıt bulunamadı).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade sırasında hata: " + ex.Message);
            }

        }

        private void DgvHistory_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                var col = dgvHistory.Columns[e.ColumnIndex];
                if (!string.Equals(col.Name, "DueDate", StringComparison.OrdinalIgnoreCase)) return;

                var row = dgvHistory.Rows[e.RowIndex];
                if (!(row.DataBoundItem is System.Data.DataRowView drv)) return;
                var loanId = Convert.ToInt32(drv["Id"]);
                var val = row.Cells[e.ColumnIndex].Value;
                if (val == null || val == DBNull.Value)
                {
                    MessageBox.Show("Geçerli bir teslim tarihi giriniz.");
                    return;
                }

                DateTime dueDate;
                if (val is DateTime dt) dueDate = dt;
                else if (!DateTime.TryParse(val.ToString(), out dueDate))
                {
                    MessageBox.Show("Tarih biçimi geçersiz.");
                    return;
                }

                _loanService.UpdateDueDate(loanId, dueDate);
                MessageBox.Show("Teslim tarihi güncellendi.");
                // refresh
                if (cbBooks.SelectedValue != null)
                    ShowBookInfoAndHistory(Convert.ToInt32(cbBooks.SelectedValue));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim tarihi kaydedilirken hata: " + ex.Message);
            }
        }

        private void BtnAddStudent_Click(object? sender, EventArgs e)
        {
            try
            {
                using (var f = new FrmOgrenci())
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci formu açılamadı: " + ex.Message);
            }
        }

        private void BtnLoan_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cbBooks.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir kitap seçin.");
                    return;
                }
                var bookId = Convert.ToInt32(cbBooks.SelectedValue);

                using (var f = new StudentSelectForm())
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                    {
                        var studentId = f.SelectedStudentId;
                        MessageBox.Show($"Öğrenci Id: {studentId}, Kitap Id: {bookId}", "Ödünç Ver Debug");
                        var due = dtpDue?.Value.Date ?? DateTime.Now.Date.AddDays(14);
                        var loan = new Kutuphane.Models.Loan { StudentId = studentId, BookId = bookId, LoanDate = DateTime.Now, DueDate = due };
                        var id = _loanService.LoanBook(loan);
                        MessageBox.Show("Kitap ödünç verildi.");
                        ShowBookInfoAndHistory(bookId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödünç verme sırasında hata: " + ex.Message);
            }
        }

        private class StudentSelectForm : Form
        {
            private ComboBox cbStudents = null!;
            public int SelectedStudentId { get; private set; } = -1;

            public StudentSelectForm()
            {
                Text = "Öğrenci Seç";
                Size = new Size(420, 140);
                cbStudents = new ComboBox { Location = new Point(10, 10), Width = 380, DropDownStyle = ComboBoxStyle.DropDownList };
                var btnOk = new Button { Text = "Tamam", DialogResult = DialogResult.OK, Location = new Point(200, 50) };
                var btnCancel = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Location = new Point(290, 50) };
                Controls.AddRange(new Control[] { cbStudents, btnOk, btnCancel });
                LoadStudents();
                btnOk.Click += BtnOk_Click;
            }

            private void LoadStudents()
            {
                var svc = new Kutuphane.BLL.StudentService();
                var dt = svc.GetAllStudents();
                var students = new List<Kutuphane.Models.Student>();
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    int id = 0;
                    if (row.Table.Columns.Contains("OgrenciID") && row["OgrenciID"] != System.DBNull.Value && !string.IsNullOrWhiteSpace(row["OgrenciID"].ToString()))
                    {
                        int.TryParse(row["OgrenciID"].ToString(), out id);
                    }
                    else if (row.Table.Columns.Contains("OgrenciNo") && row["OgrenciNo"] != System.DBNull.Value && !string.IsNullOrWhiteSpace(row["OgrenciNo"].ToString()))
                    {
                        int.TryParse(row["OgrenciNo"].ToString(), out id);
                    }
                    string isim = row.Table.Columns.Contains("Isim") && row["Isim"] != System.DBNull.Value ? row["Isim"].ToString() : "";
                    string soyisim = row.Table.Columns.Contains("Soyisim") && row["Soyisim"] != System.DBNull.Value ? row["Soyisim"].ToString() : "";
                    if (string.IsNullOrWhiteSpace(isim) && row.Table.Columns.Contains("İsimSoyisim") && row["İsimSoyisim"] != System.DBNull.Value)
                    {
                        isim = row["İsimSoyisim"].ToString();
                    }
                    string fullName = (isim + " " + soyisim).Trim();
                    students.Add(new Kutuphane.Models.Student
                    {
                        Id = id,
                        FirstName = fullName
                    });
                }
                cbStudents.DataSource = null;
                cbStudents.DisplayMember = "FirstName";
                cbStudents.ValueMember = "Id";
                cbStudents.DataSource = students;
                cbStudents.SelectedIndex = students.Count > 0 ? 0 : -1;
            }

            private void BtnOk_Click(object? sender, EventArgs e)
            {
                if (cbStudents.SelectedValue is int id)
                {
                    SelectedStudentId = id;
                }
                else
                {
                    this.DialogResult = DialogResult.None;
                    MessageBox.Show("Öğrenci seçin.");
                }
            }
        }
    }
}
