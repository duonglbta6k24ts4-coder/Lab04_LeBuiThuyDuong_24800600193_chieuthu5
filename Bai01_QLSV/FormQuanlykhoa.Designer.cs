namespace Bai01_QLSV
{
    partial class FormQuanlykhoa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlTieuDe = new Panel();
            lblTieuDe = new Label();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSoKhoa = new ToolStripStatusLabel();
            grpThongTinKhoa = new GroupBox();
            tlpButtons = new TableLayoutPanel();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            chkGvChuaRo = new CheckBox();
            numTongSoGiangVien = new NumericUpDown();
            lblTongSoGiangVien = new Label();
            chkNamChuaRo = new CheckBox();
            numNamThanhLap = new NumericUpDown();
            lblNamThanhLap = new Label();
            txtTenKhoa = new TextBox();
            lblTenKhoa = new Label();
            dgvKhoa = new DataGridView();
            pnlTieuDe.SuspendLayout();
            statusStrip1.SuspendLayout();
            grpThongTinKhoa.SuspendLayout();
            tlpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTongSoGiangVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            SuspendLayout();
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.FromArgb(232, 240, 254);
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(753, 91);
            pnlTieuDe.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(11, 61, 145);
            lblTieuDe.Location = new Point(263, 26);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(203, 35);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ KHOA";
            lblTieuDe.TextAlign = ContentAlignment.TopCenter;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSoKhoa });
            statusStrip1.Location = new Point(0, 470);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(753, 26);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(621, 20);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongSoKhoa
            // 
            lblTongSoKhoa.Alignment = ToolStripItemAlignment.Right;
            lblTongSoKhoa.Name = "lblTongSoKhoa";
            lblTongSoKhoa.Overflow = ToolStripItemOverflow.Never;
            lblTongSoKhoa.Size = new Size(117, 20);
            lblTongSoKhoa.Text = "Tổng số khoa : 0";
            lblTongSoKhoa.TextAlign = ContentAlignment.MiddleRight;
            lblTongSoKhoa.Click += lblTongSoKhoa_Click;
            // 
            // grpThongTinKhoa
            // 
            grpThongTinKhoa.Controls.Add(tlpButtons);
            grpThongTinKhoa.Controls.Add(chkGvChuaRo);
            grpThongTinKhoa.Controls.Add(numTongSoGiangVien);
            grpThongTinKhoa.Controls.Add(lblTongSoGiangVien);
            grpThongTinKhoa.Controls.Add(chkNamChuaRo);
            grpThongTinKhoa.Controls.Add(numNamThanhLap);
            grpThongTinKhoa.Controls.Add(lblNamThanhLap);
            grpThongTinKhoa.Controls.Add(txtTenKhoa);
            grpThongTinKhoa.Controls.Add(lblTenKhoa);
            grpThongTinKhoa.Dock = DockStyle.Left;
            grpThongTinKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpThongTinKhoa.Location = new Point(0, 91);
            grpThongTinKhoa.Name = "grpThongTinKhoa";
            grpThongTinKhoa.Size = new Size(250, 379);
            grpThongTinKhoa.TabIndex = 2;
            grpThongTinKhoa.TabStop = false;
            grpThongTinKhoa.Text = "Thông Tin Khoa";
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 2;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.5614052F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.4385948F));
            tlpButtons.Controls.Add(btnThem, 0, 0);
            tlpButtons.Controls.Add(btnSua, 1, 0);
            tlpButtons.Controls.Add(btnXoa, 0, 1);
            tlpButtons.Controls.Add(btnLamMoi, 1, 1);
            tlpButtons.ForeColor = Color.White;
            tlpButtons.Location = new Point(16, 252);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.RowCount = 2;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpButtons.Size = new Size(228, 121);
            tlpButtons.TabIndex = 12;
            tlpButtons.Paint += tlpButtons_Paint;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.Dock = DockStyle.Fill;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(4, 4);
            btnThem.Margin = new Padding(4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 52);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.Dock = DockStyle.Fill;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.Location = new Point(117, 4);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(107, 52);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.Dock = DockStyle.Fill;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(4, 64);
            btnXoa.Margin = new Padding(4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(105, 53);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.Dock = DockStyle.Fill;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.Location = new Point(117, 64);
            btnLamMoi.Margin = new Padding(4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(107, 53);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // chkGvChuaRo
            // 
            chkGvChuaRo.AutoSize = true;
            chkGvChuaRo.Checked = true;
            chkGvChuaRo.CheckState = CheckState.Checked;
            chkGvChuaRo.Location = new Point(161, 202);
            chkGvChuaRo.Name = "chkGvChuaRo";
            chkGvChuaRo.Size = new Size(83, 24);
            chkGvChuaRo.TabIndex = 7;
            chkGvChuaRo.Text = "Chưa rõ";
            chkGvChuaRo.UseVisualStyleBackColor = true;
            chkGvChuaRo.CheckedChanged += chkGvChuaRo_CheckedChanged;
            // 
            // numTongSoGiangVien
            // 
            numTongSoGiangVien.Location = new Point(16, 202);
            numTongSoGiangVien.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numTongSoGiangVien.Name = "numTongSoGiangVien";
            numTongSoGiangVien.Size = new Size(129, 27);
            numTongSoGiangVien.TabIndex = 6;
            // 
            // lblTongSoGiangVien
            // 
            lblTongSoGiangVien.AutoSize = true;
            lblTongSoGiangVien.Location = new Point(16, 179);
            lblTongSoGiangVien.Name = "lblTongSoGiangVien";
            lblTongSoGiangVien.Size = new Size(140, 20);
            lblTongSoGiangVien.TabIndex = 5;
            lblTongSoGiangVien.Text = "Tổng Số Giảng Viên";
            // 
            // chkNamChuaRo
            // 
            chkNamChuaRo.AutoSize = true;
            chkNamChuaRo.Checked = true;
            chkNamChuaRo.CheckState = CheckState.Checked;
            chkNamChuaRo.Location = new Point(161, 127);
            chkNamChuaRo.Name = "chkNamChuaRo";
            chkNamChuaRo.Size = new Size(83, 24);
            chkNamChuaRo.TabIndex = 4;
            chkNamChuaRo.Text = "Chưa rõ";
            chkNamChuaRo.UseVisualStyleBackColor = true;
            chkNamChuaRo.CheckedChanged += chkNamChuaRo_CheckedChanged;
            // 
            // numNamThanhLap
            // 
            numNamThanhLap.Enabled = false;
            numNamThanhLap.Location = new Point(16, 124);
            numNamThanhLap.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numNamThanhLap.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numNamThanhLap.Name = "numNamThanhLap";
            numNamThanhLap.Size = new Size(129, 27);
            numNamThanhLap.TabIndex = 3;
            numNamThanhLap.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // lblNamThanhLap
            // 
            lblNamThanhLap.AutoSize = true;
            lblNamThanhLap.Location = new Point(16, 100);
            lblNamThanhLap.Name = "lblNamThanhLap";
            lblNamThanhLap.Size = new Size(113, 20);
            lblNamThanhLap.TabIndex = 2;
            lblNamThanhLap.Text = "Năm Thành Lập";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenKhoa.Location = new Point(18, 55);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(226, 27);
            txtTenKhoa.TabIndex = 1;
            // 
            // lblTenKhoa
            // 
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(16, 32);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(70, 20);
            lblTenKhoa.TabIndex = 0;
            lblTenKhoa.Text = "Tên Khoa";
            // 
            // dgvKhoa
            // 
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AllowUserToDeleteRows = false;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoa.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoa.Dock = DockStyle.Fill;
            dgvKhoa.EnableHeadersVisualStyles = false;
            dgvKhoa.Location = new Point(250, 91);
            dgvKhoa.MultiSelect = false;
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersVisible = false;
            dgvKhoa.RowHeadersWidth = 51;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(503, 379);
            dgvKhoa.TabIndex = 3;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            dgvKhoa.CellContentClick += dgvKhoa_CellContentClick;
            // 
            // FormQuanlykhoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 496);
            Controls.Add(dgvKhoa);
            Controls.Add(grpThongTinKhoa);
            Controls.Add(statusStrip1);
            Controls.Add(pnlTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormQuanlykhoa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khoa";
            Load += FormQuanlykhoa_Load;
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            grpThongTinKhoa.ResumeLayout(false);
            grpThongTinKhoa.PerformLayout();
            tlpButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numTongSoGiangVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTieuDe;
        private Label lblTieuDe;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSoKhoa;
        private GroupBox grpThongTinKhoa;
        private Label lblTenKhoa;
        private Label label1;
        private TextBox txtTenKhoa;
        private DataGridView dgvKhoa;
        private CheckBox chkGvChuaRo;
        private NumericUpDown numTongSoGiangVien;
        private Label lblTongSoGiangVien;
        private CheckBox chkNamChuaRo;
        private NumericUpDown numNamThanhLap;
        private Label lblNamThanhLap;
        private TableLayoutPanel tlpButtons;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button button2;
        private Button button3;
        private Button btnLamMoi;
        private EventHandler lblTongSoKhoa_Click;
        private PaintEventHandler tlpButtons_Paint;
        private DataGridViewCellEventHandler dgvKhoa_CellContentClick;
    }
}