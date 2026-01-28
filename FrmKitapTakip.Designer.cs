using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Kutuphane.UI
{
    partial class FrmKitapTakip
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        private ComboBox cbBooks;
        private TextBox txtCode;
        private Button btnSearch;
        private Label lblInfo;
        private DataGridView dgvHistory;
        private Button btnReturn;
        private DateTimePicker dtpReturn;
        private Button btnAddStudent;
        private Button btnLoan;
        private DateTimePicker dtpDue;

        /// <summary>
        /// Initialize form controls (designer-friendly).
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            this.Text = "Kitap Takip";
            this.Size = new Size(1200, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.cbBooks = new ComboBox();
            this.txtCode = new TextBox();
            this.btnSearch = new Button();
            this.lblInfo = new Label();
            this.dgvHistory = new DataGridView();

            SuspendLayout();

            // cbBooks
            this.cbBooks.Location = new Point(15, 12);
            this.cbBooks.Width = 750;
            this.cbBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbBooks.Font = new Font("Segoe UI", 10F);

            // txtCode
            this.txtCode.Location = new Point(770, 12);
            this.txtCode.Width = 200;
            this.txtCode.Font = new Font("Segoe UI", 10F);
                // PlaceholderText property removed

            // btnSearch
            this.btnSearch.Location = new Point(980, 10);
            this.btnSearch.Text = "Ara";
            this.btnSearch.Size = new Size(100, 32);
            this.btnSearch.Font = new Font("Segoe UI", 10F);
            this.btnSearch.Click += new EventHandler(this.BtnSearch_Click);

            // lblInfo
            this.lblInfo.Location = new Point(15, 50);
            this.lblInfo.Size = new Size(1155, 40);
            this.lblInfo.BorderStyle = BorderStyle.FixedSingle;
            this.lblInfo.Font = new Font("Segoe UI", 9.5F);
            this.lblInfo.Padding = new Padding(5);

            // dtpReturn (row 1: dates)
            this.dtpReturn = new DateTimePicker();
            this.dtpReturn.Location = new Point(15, 95);
            this.dtpReturn.Width = 140;
            this.dtpReturn.Format = DateTimePickerFormat.Short;
            this.dtpReturn.Font = new Font("Segoe UI", 10F);

            // dtpDue (row 1: dates)
            this.dtpDue = new DateTimePicker();
            this.dtpDue.Location = new Point(170, 95);
            this.dtpDue.Width = 140;
            this.dtpDue.Format = DateTimePickerFormat.Short;
            this.dtpDue.Font = new Font("Segoe UI", 10F);
            this.dtpDue.Value = DateTime.Now.AddDays(14);

            // btnReturn (row 2: buttons)
            this.btnReturn = new Button();
            this.btnReturn.Location = new Point(15, 128);
            this.btnReturn.Size = new Size(110, 32);
            this.btnReturn.Text = "İade Et";
            this.btnReturn.Font = new Font("Segoe UI", 10F);
            this.btnReturn.Click += new EventHandler(this.BtnReturn_Click);

            // btnLoan (row 2: buttons)
            this.btnLoan = new Button();
            this.btnLoan.Location = new Point(130, 128);
            this.btnLoan.Size = new Size(110, 32);
            this.btnLoan.Text = "Ödünç Ver";
            this.btnLoan.Font = new Font("Segoe UI", 10F);
            this.btnLoan.Click += new EventHandler(this.BtnLoan_Click);

            // btnAddStudent (row 2: buttons)
            this.btnAddStudent = new Button();
            this.btnAddStudent.Location = new Point(245, 128);
            this.btnAddStudent.Size = new Size(110, 32);
            this.btnAddStudent.Text = "Öğrenci Ekle";
            this.btnAddStudent.Font = new Font("Segoe UI", 10F);
            this.btnAddStudent.Click += new EventHandler(this.BtnAddStudent_Click);

            // dgvHistory (moved below buttons)
            this.dgvHistory.Location = new Point(15, 165);
            this.dgvHistory.Size = new Size(1155, 440);
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.RowTemplate.Height = 32;
            this.dgvHistory.ColumnHeadersHeight = 35;
            this.dgvHistory.BorderStyle = BorderStyle.FixedSingle;
            this.dgvHistory.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            this.dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // wire events
            this.cbBooks.SelectedIndexChanged += new EventHandler(this.CbBooks_SelectedIndexChanged);

            // add controls
            this.Controls.Add(this.cbBooks);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.dtpReturn);
            this.Controls.Add(this.dtpDue);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnLoan);
            this.Controls.Add(this.btnAddStudent);

            ResumeLayout(false);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
