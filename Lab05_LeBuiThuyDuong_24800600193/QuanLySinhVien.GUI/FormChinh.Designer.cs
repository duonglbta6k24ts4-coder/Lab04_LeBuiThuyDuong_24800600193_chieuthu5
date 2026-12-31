namespace QuanLySinhVien.GUI
{
    partial class FormChinh : Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            tệpToolStripMenuItem = new ToolStripMenuItem();
            dữLiệuToolStripMenuItem = new ToolStripMenuItem();
            mnuQuanlykhoa = new ToolStripMenuItem();
            mnuTimKiem = new ToolStripMenuItem();
            pnlTieuDe = new Panel();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtDiemTB = new TextBox();
            cboKhoa = new ComboBox();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            dtpNgaysinh = new DateTimePicker();
            txtHoten = new TextBox();
            txtMaSV = new TextBox();
            btnThemKhoa = new Button();
            label6 = new Label();
            lblKhoa = new Label();
            lblGioitinh = new Label();
            lblNgaysinh = new Label();
            lblHoten = new Label();
            lblMaSV = new Label();
            dgvSinhVien = new DataGridView();
            colMaSV = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colTenKhoa = new DataGridViewTextBoxColumn();
            colDiemTB = new DataGridViewTextBoxColumn();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSo = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            pnlTieuDe.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { tệpToolStripMenuItem, dữLiệuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(826, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // tệpToolStripMenuItem
            tệpToolStripMenuItem.Name = "tệpToolStripMenuItem";
            tệpToolStripMenuItem.Size = new Size(48, 24);
            tệpToolStripMenuItem.Text = "Tệp";

            // dữLiệuToolStripMenuItem
            dữLiệuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanlykhoa, mnuTimKiem });
            dữLiệuToolStripMenuItem.Name = "dữLiệuToolStripMenuItem";
            dữLiệuToolStripMenuItem.Size = new Size(71, 24);
            dữLiệuToolStripMenuItem.Text = "Dữ liệu";

            // mnuQuanlykhoa
            mnuQuanlykhoa.Name = "mnuQuanlykhoa";
            mnuQuanlykhoa.ShortcutKeys = Keys.F1;
            mnuQuanlykhoa.Size = new Size(224, 26);
            mnuQuanlykhoa.Text = "Quản lý khoa";
            mnuQuanlykhoa.Click += mnuQuanLyKhoa_Click;

            // mnuTimKiem
            mnuTimKiem.Name = "mnuTimKiem";
            mnuTimKiem.ShortcutKeys = Keys.Control | Keys.F;
            mnuTimKiem.Size = new Size(224, 26);
            mnuTimKiem.Text = "Tìm kiếm";
            mnuTimKiem.Click += mnuTimKiem_Click;

            // pnlTieuDe
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Location = new Point(0, 36);
            pnlTieuDe.Margin = new Padding(3, 4, 3, 4);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(826, 133);
            pnlTieuDe.TabIndex = 1;

            // lblTieuDe
            lblTieuDe.BackColor = Color.MistyRose;
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(826, 133);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Quản Lý Thông Tin Sinh Viên";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // grpThongTin
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(dtpNgaysinh);
            grpThongTin.Controls.Add(txtHoten);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(btnThemKhoa);
            grpThongTin.Controls.Add(label6);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(lblGioitinh);
            grpThongTin.Controls.Add(lblNgaysinh);
            grpThongTin.Controls.Add(lblHoten);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Location = new Point(0, 177);
            grpThongTin.Margin = new Padding(3, 4, 3, 4);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 4, 3, 4);
            grpThongTin.Size = new Size(249, 612);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";

            // btnLamMoi
            btnLamMoi.BackColor = Color.SlateGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(135, 547);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(107, 52);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            // btnXoa
            btnXoa.BackColor = Color.Crimson;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(14, 547);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(113, 52);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            // btnSua
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(134, 483);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(109, 56);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;

            // btnThem
            btnThem.BackColor = Color.ForestGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(14, 483);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(113, 56);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            // txtDiemTB
            txtDiemTB.Location = new Point(14, 423);
            txtDiemTB.Margin = new Padding(3, 4, 3, 4);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(228, 27);
            txtDiemTB.TabIndex = 13;

            // cboKhoa
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(14, 344);
            cboKhoa.Margin = new Padding(3, 4, 3, 4);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(175, 28);
            cboKhoa.TabIndex = 12;

            // rdoNu
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(135, 273);
            rdoNu.Margin = new Padding(3, 4, 3, 4);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(50, 24);
            rdoNu.TabIndex = 11;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;

            // rdoNam
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(14, 273);
            rdoNam.Margin = new Padding(3, 4, 3, 4);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(62, 24);
            rdoNam.TabIndex = 10;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;

            // dtpNgaysinh
            dtpNgaysinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaysinh.Format = DateTimePickerFormat.Custom;
            dtpNgaysinh.Location = new Point(14, 191);
            dtpNgaysinh.Margin = new Padding(3, 4, 3, 4);
            dtpNgaysinh.Name = "dtpNgaysinh";
            dtpNgaysinh.Size = new Size(228, 27);
            dtpNgaysinh.TabIndex = 9;

            // txtHoten
            txtHoten.Location = new Point(14, 119);
            txtHoten.Margin = new Padding(3, 4, 3, 4);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(228, 27);
            txtHoten.TabIndex = 8;

            // txtMaSV
            txtMaSV.Location = new Point(14, 48);
            txtMaSV.Margin = new Padding(3, 4, 3, 4);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(228, 27);
            txtMaSV.TabIndex = 7;

            // btnThemKhoa
            btnThemKhoa.BackColor = Color.Yellow;
            btnThemKhoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemKhoa.Location = new Point(197, 344);
            btnThemKhoa.Margin = new Padding(3, 4, 3, 4);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(46, 44);
            btnThemKhoa.TabIndex = 6;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click_1;

            // label6
            label6.AutoSize = true;
            label6.Location = new Point(14, 399);
            label6.Name = "label6";
            label6.Size = new Size(66, 20);
            label6.TabIndex = 5;
            label6.Text = "Điểm TB";

            // lblKhoa
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(14, 320);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(43, 20);
            lblKhoa.TabIndex = 4;
            lblKhoa.Text = "Khoa";

            // lblGioitinh
            lblGioitinh.AutoSize = true;
            lblGioitinh.Location = new Point(14, 249);
            lblGioitinh.Name = "lblGioitinh";
            lblGioitinh.Size = new Size(65, 20);
            lblGioitinh.TabIndex = 3;
            lblGioitinh.Text = "Giới tính";

            // lblNgaysinh
            lblNgaysinh.AutoSize = true;
            lblNgaysinh.Location = new Point(14, 167);
            lblNgaysinh.Name = "lblNgaysinh";
            lblNgaysinh.Size = new Size(74, 20);
            lblNgaysinh.TabIndex = 2;
            lblNgaysinh.Text = "Ngày sinh";

            // lblHoten
            lblHoten.AutoSize = true;
            lblHoten.Location = new Point(14, 95);
            lblHoten.Name = "lblHoten";
            lblHoten.Size = new Size(54, 20);
            lblHoten.TabIndex = 1;
            lblHoten.Text = "Họ tên";

            // lblMaSV
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(14, 24);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(51, 20);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV";

            // dgvSinhVien
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { colMaSV, colHoTen, colNgaySinh, colGioiTinh, colTenKhoa, colDiemTB });
            dgvSinhVien.Location = new Point(256, 177);
            dgvSinhVien.Margin = new Padding(3, 4, 3, 4);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(557, 592);
            dgvSinhVien.TabIndex = 3;
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;

            // colMaSV
            colMaSV.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMaSV.HeaderText = "Mã SV";
            colMaSV.MinimumWidth = 6;
            colMaSV.Name = "colMaSV";
            colMaSV.ReadOnly = true;

            // colHoTen
            colHoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colHoTen.HeaderText = "Họ Tên";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;

            // colNgaySinh
            colNgaySinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNgaySinh.HeaderText = "Ngày Sinh";
            colNgaySinh.MinimumWidth = 6;
            colNgaySinh.Name = "colNgaySinh";
            colNgaySinh.ReadOnly = true;

            // colGioiTinh
            colGioiTinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colGioiTinh.HeaderText = "Giới Tính";
            colGioiTinh.MinimumWidth = 6;
            colGioiTinh.Name = "colGioiTinh";
            colGioiTinh.ReadOnly = true;

            // colTenKhoa
            colTenKhoa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTenKhoa.HeaderText = "Tên Khoa";
            colTenKhoa.MinimumWidth = 6;
            colTenKhoa.Name = "colTenKhoa";
            colTenKhoa.ReadOnly = true;

            // colDiemTB
            colDiemTB.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDiemTB.HeaderText = "Điểm TB";
            colDiemTB.MinimumWidth = 6;
            colDiemTB.Name = "colDiemTB";
            colDiemTB.ReadOnly = true;

            // statusStrip1
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSo });
            statusStrip1.Location = new Point(0, 823);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(826, 26);
            statusStrip1.TabIndex = 4;
            statusStrip1.Text = "statusStrip1";

            // lblTrangThai
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(667, 20);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;

            // lblTongSo
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(142, 20);
            lblTongSo.Text = "Tổng số sinh viên : 0";
            lblTongSo.TextAlign = ContentAlignment.MiddleRight;

            // FormChinh
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(826, 849);
            Controls.Add(statusStrip1);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpThongTin);
            Controls.Add(pnlTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên";
            Load += FormChinh_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlTieuDe.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tệpToolStripMenuItem;
        private ToolStripMenuItem dữLiệuToolStripMenuItem;
        private ToolStripMenuItem mnuQuanlykhoa;
        private ToolStripMenuItem mnuTimKiem;
        private Panel pnlTieuDe;
        private GroupBox grpThongTin;
        private Button btnLamMoi;
        private TextBox txtMaSV;
        private Button btnThemKhoa;
        private TextBox txtHoten;
        private Label label6;
        private Label lblKhoa;
        private Label lblGioitinh;
        private Label lblMaSV;
        private Label lblHoten;
        private Label lblNgaysinh;
        private TextBox txtDiemTB;
        private ComboBox cboKhoa;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private DateTimePicker dtpNgaysinh;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridView dgvSinhVien;
        private Label lblTieuDe;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSo;
        private DataGridViewTextBoxColumn colMaSV;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colNgaySinh;
        private DataGridViewTextBoxColumn colGioiTinh;
        private DataGridViewTextBoxColumn colTenKhoa;
        private DataGridViewTextBoxColumn colDiemTB;
    }
}