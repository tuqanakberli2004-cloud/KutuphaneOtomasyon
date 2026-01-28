using System.Collections.Generic;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Kutuphane.BLL;
using Kutuphane.Models;

namespace Kutuphane.UI
{
    public class FrmIslem : Form
    {
        private readonly LoanService _loanService = new LoanService();
        private readonly StudentService _studentService = new StudentService();
        private readonly BookService _bookService = new BookService();

        private ComboBox cbStudents = null!;
        private ComboBox cbBooks = null!;
        private Button btnLoan = null!;
        private Button btnReturn = null!;
        private Label lblTotalFines = null!;
        private DataGridView dgvLoans = null!;

        public FrmIslem()
        {
            Text = "Kitap İşlemleri";
            Size = new Size(900, 600);
            InitializeControls();
            LoadStudents();
            LoadBooks();
        }

        private void InitializeControls()
        {
            cbStudents = new ComboBox { Location = new Point(10, 10), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cbBooks = new ComboBox { Location = new Point(330, 10), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            btnLoan = new Button { Text = "Al", Location = new Point(650, 10) };
            btnReturn = new Button { Text = "İade", Location = new Point(720, 10) };

            dgvLoans = new DataGridView { Location = new Point(10, 50), Size = new Size(860, 480), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            lblTotalFines = new Label { Location = new Point(10, 540), Size = new Size(400, 24), Text = "Toplam Borç: 0.00" };

            btnLoan.Click += BtnLoan_Click;
            btnReturn.Click += BtnReturn_Click;
            cbStudents.SelectedIndexChanged += CbStudents_SelectedIndexChanged;

            Controls.AddRange(new Control[] { cbStudents, cbBooks, btnLoan, btnReturn, dgvLoans });
            Controls.Add(lblTotalFines);
        }

        private void LoadStudents()
        {
            var dt = _studentService.GetAllStudents();
            // DEBUG: DataTable satır ve kolon kontrolü
            string cols = string.Join(", ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
            MessageBox.Show($"DataTable satır sayısı: {dt.Rows.Count}\nKolonlar: {cols}", "Veritabanı Debug");
            // DataTable'dan List<Student> oluştur
            var students = new List<Student>();
            foreach (DataRow row in dt.Rows)
            {
                int id = 0;
                if (row.Table.Columns.Contains("ÖğrenciID") && row["ÖğrenciID"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["ÖğrenciID"].ToString()))
                {
                    int.TryParse(row["ÖğrenciID"].ToString(), out id);
                }
                else if (row.Table.Columns.Contains("ÖğrenciNo") && row["ÖğrenciNo"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["ÖğrenciNo"].ToString()))
                {
                    int.TryParse(row["ÖğrenciNo"].ToString(), out id);
                }

                string isim = row.Table.Columns.Contains("İsimSoyisim") && row["İsimSoyisim"] != DBNull.Value ? row["İsimSoyisim"].ToString() : "";

                students.Add(new Student
                {
                    Id = id,
                    FirstName = isim
                });
            }

            // DEBUG: Show loaded names
            string names = string.Join(", ", students.Select(s => s.FirstName));
            MessageBox.Show($"Yüklenen öğrenciler: {names}", "Debug");

            cbStudents.DataSource = null;
            cbStudents.DisplayMember = "FirstName";
            cbStudents.ValueMember = "Id";
            cbStudents.DataSource = students;
        }

        private void LoadBooks()
        {
            var dt = _bookService.GetAllBooks();
            
            // Dinamik olarak doğru column adlarını bul
            string? displayColumn = null;
            string? valueColumn = null;
            
            // DisplayMember aday adları
            string[] displayCandidates = { "KitabınIsmi", "Kitabınİsmi", "Kitabınismi", "Title", "Ad", "Baslik" };
            foreach (var col in displayCandidates)
            {
                if (dt.Columns.Contains(col))
                {
                    displayColumn = col;
                    break;
                }
            }
            
            // ValueMember aday adları
            string[] valueCandidates = { "KitapID", "Id", "KitapId" };
            foreach (var col in valueCandidates)
            {
                if (dt.Columns.Contains(col))
                {
                    valueColumn = col;
                    break;
                }
            }
            
            if (displayColumn != null && valueColumn != null)
            {
                cbBooks.DisplayMember = displayColumn;
                cbBooks.ValueMember = valueColumn;
                cbBooks.DataSource = dt;
            }
        }

        private void CbStudents_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadLoansForSelectedStudent();
        }

        private void LoadLoansForSelectedStudent()
        {
            if (cbStudents.SelectedValue == null) return;
            int studentId = Convert.ToInt32(cbStudents.SelectedValue);
            
            // Update total fines label
            var total = _loanService.GetTotalFinesByStudent(studentId);
            lblTotalFines.Text = $"Toplam Borç: {total:0.00} Manat";
            
            var dt = _loanService.GetLoansByStudent(studentId);
            dgvLoans.DataSource = dt;

            // Hide internal ID columns - only keep display columns
            if (dgvLoans.Columns.Contains("Id")) dgvLoans.Columns["Id"].Visible = false;
            if (dgvLoans.Columns.Contains("Ödünç_ID")) dgvLoans.Columns["Ödünç_ID"].Visible = false;

            // Color rows based on return status
            foreach (DataGridViewRow row in dgvLoans.Rows)
            {
                if (row.IsNewRow) continue;
                
                // Check İade_Tarihi column - if filled, book is returned (green)
                if (row.Cells.Count > 0)
                {
                    try
                    {
                        object? returnObj = null;
                        if (dgvLoans.Columns.Contains("İade_Tarihi"))
                        {
                            returnObj = row.Cells["İade_Tarihi"].Value;
                        }
                        
                        if (returnObj != null && returnObj != DBNull.Value)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                        else
                        {
                            // Check if overdue - compare today with Teslim_Tarihi
                            object? dueObj = null;
                            if (dgvLoans.Columns.Contains("Teslim_Tarihi"))
                            {
                                dueObj = row.Cells["Teslim_Tarihi"].Value;
                            }
                            
                            if (dueObj != null && dueObj != DBNull.Value)
                            {
                                DateTime dueDate = Convert.ToDateTime(dueObj);
                                if (DateTime.Today > dueDate)
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                                }
                                else
                                {
                                    row.DefaultCellStyle.BackColor = Color.White;
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Ignore coloring errors
                    }
                }
            }
        }

        private void BtnLoan_Click(object? sender, EventArgs e)
        {
            if (cbStudents.SelectedValue == null || cbBooks.SelectedValue == null) return;
            int studentId = Convert.ToInt32(cbStudents.SelectedValue);
            int bookId = Convert.ToInt32(cbBooks.SelectedValue);

            var loan = new Loan
            {
                StudentId = studentId,
                BookId = bookId,
                LoanDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14)
            };
            try
            {
                var newId = _loanService.LoanBook(loan);
                Console.WriteLine($"Loan created id={newId}");
                LoadLoansForSelectedStudent();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Kütüphane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödünç verme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReturn_Click(object? sender, EventArgs e)
        {
            if (dgvLoans.CurrentRow == null) return;
            if (!(dgvLoans.CurrentRow.DataBoundItem is DataRowView drv)) return;
            var returnDate = DateTime.Now;
            var loanId = Convert.ToInt32(drv["Id"]);
            try
            {
                var processed = _loanService.ReturnBook(loanId, returnDate);
                if (!processed)
                {
                    MessageBox.Show("Bu kayıt zaten iade edilmiş veya bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                LoadLoansForSelectedStudent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
