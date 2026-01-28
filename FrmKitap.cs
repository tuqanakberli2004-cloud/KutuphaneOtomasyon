using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Kutuphane.BLL;
using Kutuphane.Models;

namespace Kutuphane.UI
{
    public class FrmKitap : Form
    {
        private readonly BookService _service = new BookService();
        private DataGridView dgv = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;

        public FrmKitap()
        {
            Text = "Kitaplar";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            InitializeControls();
            LoadBooks();
        }

        private void InitializeControls()
        {
            dgv = new DataGridView { Location = new Point(15, 15), Size = new Size(1065, 500), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BorderStyle = BorderStyle.FixedSingle };
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgv.RowTemplate.Height = 32;
            dgv.ColumnHeadersHeight = 35;
            
            btnAdd = new Button { Text = "Ekle", Location = new Point(15, 525), Size = new Size(110, 40), Font = new Font("Segoe UI", 10F) };
            btnEdit = new Button { Text = "Düzenle", Location = new Point(135, 525), Size = new Size(110, 40), Font = new Font("Segoe UI", 10F) };
            btnDelete = new Button { Text = "Sil", Location = new Point(255, 525), Size = new Size(110, 40), Font = new Font("Segoe UI", 10F) };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            Controls.AddRange(new Control[] { dgv, btnAdd, btnEdit, btnDelete });
        }

        private void LoadBooks()
        {
            try
            {
                dgv.DataSource = _service.GetAllBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenirken hata: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using (var f = new BookEditForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    var b = f.GetBook();
                    _service.AddBook(b);
                    LoadBooks();
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (!(dgv.CurrentRow.DataBoundItem is DataRowView drv)) return;

            var b = new Book
            {
                Id = Convert.ToInt32(drv["Id"]),
                Code = Convert.ToString(drv["Code"]) ?? string.Empty,
                Title = Convert.ToString(drv["Title"]) ?? string.Empty,
                Author = Convert.ToString(drv["Author"]) ?? string.Empty,
                PubYear = drv["PubYear"] != DBNull.Value ? (int?)Convert.ToInt32(drv["PubYear"]) : null,
                Genre = Convert.ToString(drv["Genre"]) ?? string.Empty,
                PageCount = drv["PageCount"] != DBNull.Value ? (int?)Convert.ToInt32(drv["PageCount"]) : null
            };

            using (var f = new BookEditForm(b))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    var updated = f.GetBook();
                    updated.Id = b.Id;
                    _service.UpdateBook(updated);
                    LoadBooks();
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (!(dgv.CurrentRow.DataBoundItem is DataRowView drv)) return;
            var id = Convert.ToInt32(drv["Id"]);
            if (MessageBox.Show("Kitabı silmek istediğinize emin misiniz?", "Sil", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _service.DeleteBook(id);
                LoadBooks();
            }
        }

        private class BookEditForm : Form
        {
            private TextBox txtCode = null!;
            private TextBox txtTitle = null!;
            private TextBox txtAuthor = null!;
            private TextBox txtPubYear = null!;
            private TextBox txtGenre = null!;
            private TextBox txtPageCount = null!;

            public BookEditForm()
            {
                Initialize();
            }

            public BookEditForm(Book b) : this()
            {
                txtCode.Text = b.Code;
                txtTitle.Text = b.Title;
                txtAuthor.Text = b.Author;
                txtPubYear.Text = b.PubYear?.ToString() ?? string.Empty;
                txtGenre.Text = b.Genre;
                txtPageCount.Text = b.PageCount?.ToString() ?? string.Empty;
                // Ensure non-null
                txtCode.Text ??= string.Empty;
                txtTitle.Text ??= string.Empty;
                txtAuthor.Text ??= string.Empty;
                txtGenre.Text ??= string.Empty;
                txtPubYear.Text ??= string.Empty;
                txtPageCount.Text ??= string.Empty;
            }

            private void Initialize()
            {
                Text = "Kitap";
                Size = new Size(420, 330);

                var labels = new[] { "Kod:", "Başlık:", "Yazar:", "Basım Yılı:", "Tür:", "Sayfa Sayısı:" };
                txtCode = new TextBox { Location = new Point(120, 10), Width = 260 };
                txtTitle = new TextBox { Location = new Point(120, 45), Width = 260 };
                txtAuthor = new TextBox { Location = new Point(120, 80), Width = 260 };
                txtPubYear = new TextBox { Location = new Point(120, 115), Width = 260 };
                txtGenre = new TextBox { Location = new Point(120, 150), Width = 260 };
                txtPageCount = new TextBox { Location = new Point(120, 185), Width = 260 };

                for (int i = 0; i < labels.Length; i++)
                {
                    Controls.Add(new Label { Text = labels[i], Location = new Point(10, 10 + i * 35), AutoSize = true });
                }

                var btnOk = new Button { Text = "Tamam", DialogResult = DialogResult.OK, Location = new Point(120, 230) };
                var btnCancel = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Location = new Point(220, 230) };

                Controls.AddRange(new Control[] { txtCode, txtTitle, txtAuthor, txtPubYear, txtGenre, txtPageCount, btnOk, btnCancel });
                AcceptButton = btnOk;
                CancelButton = btnCancel;
                btnOk.Click += BtnOk_Click;
            }

            public Book GetBook()
            {
                int.TryParse(txtPubYear.Text.Trim(), out var py);
                int.TryParse(txtPageCount.Text.Trim(), out var pc);
                return new Book
                {
                    Code = txtCode.Text.Trim(),
                    Title = txtTitle.Text.Trim(),
                    Author = txtAuthor.Text.Trim(),
                    PubYear = py == 0 ? null : (int?)py,
                    Genre = txtGenre.Text.Trim(),
                    PageCount = pc == 0 ? null : (int?)pc
                };
            }

            private void BtnOk_Click(object? sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Kod ve Başlık zorunludur.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                }
            }
        }
    }
}
