namespace Bai01_QLSV
{
    partial class FormChinh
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
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tệpToolStripMenuItem, dữLiệuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(723, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // tệpToolStripMenuItem
            // 
            tệpToolStripMenuItem.Name = "tệpToolStripMenuItem";
            tệpToolStripMenuItem.Size = new Size(39, 20);
            tệpToolStripMenuItem.Text = "Tệp";
            // 
            // dữLiệuToolStripMenuItem
            // 
            dữLiệuToolStripMenuItem.Name = "dữLiệuToolStripMenuItem";
            dữLiệuToolStripMenuItem.Size = new Size(56, 20);
            dữLiệuToolStripMenuItem.Text = "Dữ liệu";
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Location = new Point(0, 27);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(723, 100);
            pnlTieuDe.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.MistyRose;
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(723, 100);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Quản Lý Thông Tin Sinh Viên";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            lblTieuDe.Click += FormChinh_Load;
            // 
            // grpThongTin
            // 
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
            grpThongTin.Location = new Point(0, 133);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(218, 459);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";
            grpThongTin.Enter += grpThongTin_Enter;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.SlateGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(118, 410);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 39);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Crimson;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(12, 410);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(99, 39);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(117, 362);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(95, 42);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.ForestGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(12, 362);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(99, 42);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(12, 317);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(200, 23);
            txtDiemTB.TabIndex = 13;
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(12, 258);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(154, 23);
            cboKhoa.TabIndex = 12;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(118, 205);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 11;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(12, 205);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 10;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // dtpNgaysinh
            // 
            dtpNgaysinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaysinh.Format = DateTimePickerFormat.Custom;
            dtpNgaysinh.Location = new Point(12, 143);
            dtpNgaysinh.Name = "dtpNgaysinh";
            dtpNgaysinh.Size = new Size(200, 23);
            dtpNgaysinh.TabIndex = 9;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(12, 89);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(200, 23);
            txtHoten.TabIndex = 8;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(12, 36);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(200, 23);
            txtMaSV.TabIndex = 7;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.Yellow;
            btnThemKhoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemKhoa.Location = new Point(172, 258);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(40, 33);
            btnThemKhoa.TabIndex = 6;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 299);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 5;
            label6.Text = "Điểm TB";
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(12, 240);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(34, 15);
            lblKhoa.TabIndex = 4;
            lblKhoa.Text = "Khoa";
            // 
            // lblGioitinh
            // 
            lblGioitinh.AutoSize = true;
            lblGioitinh.Location = new Point(12, 187);
            lblGioitinh.Name = "lblGioitinh";
            lblGioitinh.Size = new Size(52, 15);
            lblGioitinh.TabIndex = 3;
            lblGioitinh.Text = "Giới tính";
            // 
            // lblNgaysinh
            // 
            lblNgaysinh.AutoSize = true;
            lblNgaysinh.Location = new Point(12, 125);
            lblNgaysinh.Name = "lblNgaysinh";
            lblNgaysinh.Size = new Size(60, 15);
            lblNgaysinh.TabIndex = 2;
            lblNgaysinh.Text = "Ngày sinh";
            // 
            // lblHoten
            // 
            lblHoten.AutoSize = true;
            lblHoten.Location = new Point(12, 71);
            lblHoten.Name = "lblHoten";
            lblHoten.Size = new Size(43, 15);
            lblHoten.TabIndex = 1;
            lblHoten.Text = "Họ tên";
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(12, 18);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(40, 15);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV";
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { colMaSV, colHoTen, colNgaySinh, colGioiTinh, colTenKhoa, colDiemTB });
            dgvSinhVien.Location = new Point(224, 133);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(487, 444);
            dgvSinhVien.TabIndex = 3;
            dgvSinhVien.CellContentClick += dgvSinhVien_CellContentClick;
            // 
            // colMaSV
            // 
            colMaSV.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMaSV.HeaderText = "Mã SV";
            colMaSV.Name = "colMaSV";
            colMaSV.ReadOnly = true;
            // 
            // colHoTen
            // 
            colHoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colHoTen.HeaderText = "Họ Tên";
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colNgaySinh
            // 
            colNgaySinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNgaySinh.HeaderText = "Ngày Sinh";
            colNgaySinh.Name = "colNgaySinh";
            colNgaySinh.ReadOnly = true;
            // 
            // colGioiTinh
            // 
            colGioiTinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colGioiTinh.HeaderText = "Giới Tính";
            colGioiTinh.Name = "colGioiTinh";
            colGioiTinh.ReadOnly = true;
            // 
            // colTenKhoa
            // 
            colTenKhoa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTenKhoa.HeaderText = "Tên Khoa";
            colTenKhoa.Name = "colTenKhoa";
            colTenKhoa.ReadOnly = true;
            // 
            // colDiemTB
            // 
            colDiemTB.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDiemTB.HeaderText = "Điểm TB";
            colDiemTB.Name = "colDiemTB";
            colDiemTB.ReadOnly = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSo });
            statusStrip1.Location = new Point(0, 615);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(723, 22);
            statusStrip1.TabIndex = 4;
            statusStrip1.Text = "statusStrip1";
            statusStrip1.ItemClicked += statusStrip1_ItemClicked;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(593, 17);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            lblTrangThai.Click += toolStripStatusLabel1_Click;
            // 
            // lblTongSo
            // 
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(115, 17);
            lblTongSo.Text = "Tổng số sinh viên : 0";
            lblTongSo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(723, 637);
            Controls.Add(statusStrip1);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpThongTin);
            Controls.Add(pnlTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên";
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

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tệpToolStripMenuItem;
        private ToolStripMenuItem dữLiệuToolStripMenuItem;
        private Panel pnlTieuDe;
        private GroupBox grpThongTin;
        private Button btnLamMoi;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Button button1;
        private TextBox txtMaSV;
        private Button btnThemKhoa;
        private TextBox txtHoten;
        private Label label6;
        private Label lblKhoa;
        private Label lblGioitinh;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label lblMaSV;
        private Label lblHoten;
        private Label lblNgaysinh;
        private TextBox txtDiemTB;
        private ComboBox cboKhoa;
        private RadioButton rdoNu;
        private ComboBox comboBox1;
        private RadioButton radioButton2;
        private RadioButton rdoNam;
        private DateTimePicker dtpNgaysinh;
        private Button button5;
        private Button button4;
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
        private EventHandler btnThemKho_Click;
    }
}
