namespace QuanLySinhVien.GUI
{
        partial class FormTimKiemSinhVien
        {
            private System.ComponentModel.IContainer components = null;

            private Panel pnlHeader;
            private Label lblTieuDe;
            private Panel pnlBoLoc;
            private Label lblTuKhoa;
            private TextBox txtTuKhoa;
            private Label lblKhoa;
            private ComboBox cboKhoa;
            private Label lblDiemTu;
            private NumericUpDown nudDiemTu;
            private Label lblDiemDen;
            private NumericUpDown nudDiemDen;
            private CheckBox chkBaoGomChuaCoDiem;
            private Button btnXoaBoLoc;
            private Label lblKetQua;
            private DataGridView dgvKetQua;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
                this.pnlHeader = new Panel();
                this.lblTieuDe = new Label();
                this.pnlBoLoc = new Panel();
                this.lblTuKhoa = new Label();
                this.txtTuKhoa = new TextBox();
                this.lblKhoa = new Label();
                this.cboKhoa = new ComboBox();
                this.lblDiemTu = new Label();
                this.nudDiemTu = new NumericUpDown();
                this.lblDiemDen = new Label();
                this.nudDiemDen = new NumericUpDown();
                this.chkBaoGomChuaCoDiem = new CheckBox();
                this.btnXoaBoLoc = new Button();
                this.lblKetQua = new Label();
                this.dgvKetQua = new DataGridView();

                this.pnlHeader.SuspendLayout();
                this.pnlBoLoc.SuspendLayout();
                ((System.ComponentModel.ISupportInitialize)(this.nudDiemTu)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudDiemDen)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
                this.SuspendLayout();

                // pnlHeader
                this.pnlHeader.BackColor = Color.FromArgb(224, 236, 255);
                this.pnlHeader.Controls.Add(this.lblTieuDe);
                this.pnlHeader.Dock = DockStyle.Top;
                this.pnlHeader.Height = 64;

                // lblTieuDe
                this.lblTieuDe.Dock = DockStyle.Fill;
                this.lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                this.lblTieuDe.ForeColor = Color.FromArgb(15, 52, 138);
                this.lblTieuDe.Text = "🔍  TRA CỨU SINH VIÊN";
                this.lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

                // pnlBoLoc
                this.pnlBoLoc.BackColor = Color.White;
                this.pnlBoLoc.Dock = DockStyle.Top;
                this.pnlBoLoc.Height = 195;
                this.pnlBoLoc.Padding = new Padding(20, 14, 20, 10);
                this.pnlBoLoc.Controls.Add(this.lblTuKhoa);
                this.pnlBoLoc.Controls.Add(this.txtTuKhoa);
                this.pnlBoLoc.Controls.Add(this.lblKhoa);
                this.pnlBoLoc.Controls.Add(this.cboKhoa);
                this.pnlBoLoc.Controls.Add(this.lblDiemTu);
                this.pnlBoLoc.Controls.Add(this.nudDiemTu);
                this.pnlBoLoc.Controls.Add(this.lblDiemDen);
                this.pnlBoLoc.Controls.Add(this.nudDiemDen);
                this.pnlBoLoc.Controls.Add(this.chkBaoGomChuaCoDiem);
                this.pnlBoLoc.Controls.Add(this.btnXoaBoLoc);

                // lblTuKhoa
                this.lblTuKhoa.Location = new Point(20, 22);
                this.lblTuKhoa.Size = new Size(125, 24);
                this.lblTuKhoa.Text = "Mã SV / Họ tên:";
                this.lblTuKhoa.TextAlign = ContentAlignment.MiddleLeft;

                // txtTuKhoa
                this.txtTuKhoa.Location = new Point(155, 20);
                this.txtTuKhoa.Size = new Size(340, 28);
                this.txtTuKhoa.PlaceholderText = "Nhập Mã SV hoặc Họ tên...";
                this.txtTuKhoa.TextChanged += new EventHandler(this.txtTuKhoa_TextChanged);

                // lblKhoa
                this.lblKhoa.Location = new Point(20, 62);
                this.lblKhoa.Size = new Size(125, 24);
                this.lblKhoa.Text = "Khoa:";
                this.lblKhoa.TextAlign = ContentAlignment.MiddleLeft;

                // cboKhoa
                this.cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
                this.cboKhoa.Location = new Point(155, 60);
                this.cboKhoa.Size = new Size(340, 28);
                this.cboKhoa.SelectedIndexChanged += new EventHandler(this.cboKhoa_SelectedIndexChanged);

                // lblDiemTu
                this.lblDiemTu.Location = new Point(20, 104);
                this.lblDiemTu.Size = new Size(125, 24);
                this.lblDiemTu.Text = "Điểm TB từ:";
                this.lblDiemTu.TextAlign = ContentAlignment.MiddleLeft;

                // nudDiemTu
                this.nudDiemTu.DecimalPlaces = 1;
                this.nudDiemTu.Increment = 0.5M;
                this.nudDiemTu.Location = new Point(155, 102);
                this.nudDiemTu.Maximum = 10M;
                this.nudDiemTu.Size = new Size(85, 28);
                this.nudDiemTu.ValueChanged += new EventHandler(this.nudDiem_ValueChanged);

                // lblDiemDen
                this.lblDiemDen.Location = new Point(252, 104);
                this.lblDiemDen.Size = new Size(50, 24);
                this.lblDiemDen.Text = "đến:";
                this.lblDiemDen.TextAlign = ContentAlignment.MiddleCenter;

                // nudDiemDen
                this.nudDiemDen.DecimalPlaces = 1;
                this.nudDiemDen.Increment = 0.5M;
                this.nudDiemDen.Location = new Point(312, 102);
                this.nudDiemDen.Maximum = 10M;
                this.nudDiemDen.Size = new Size(85, 28);
                this.nudDiemDen.Value = 10M;
                this.nudDiemDen.ValueChanged += new EventHandler(this.nudDiem_ValueChanged);

                // chkBaoGomChuaCoDiem
                this.chkBaoGomChuaCoDiem.AutoSize = true;
                this.chkBaoGomChuaCoDiem.Checked = true;
                this.chkBaoGomChuaCoDiem.Location = new Point(20, 148);
                this.chkBaoGomChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
                this.chkBaoGomChuaCoDiem.CheckedChanged += new EventHandler(this.chkBaoGomChuaCoDiem_CheckedChanged);

                // btnXoaBoLoc
                this.btnXoaBoLoc.BackColor = Color.FromArgb(100, 110, 122);
                this.btnXoaBoLoc.FlatStyle = FlatStyle.Flat;
                this.btnXoaBoLoc.FlatAppearance.BorderSize = 0;
                this.btnXoaBoLoc.ForeColor = Color.White;
                this.btnXoaBoLoc.Location = new Point(235, 142);
                this.btnXoaBoLoc.Size = new Size(125, 34);
                this.btnXoaBoLoc.Text = "↺ Xóa bộ lọc";
                this.btnXoaBoLoc.UseVisualStyleBackColor = false;
                this.btnXoaBoLoc.Click += new EventHandler(this.btnXoaBoLoc_Click);

                // lblKetQua
                this.lblKetQua.BackColor = Color.FromArgb(248, 250, 252);
                this.lblKetQua.Dock = DockStyle.Top;
                this.lblKetQua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                this.lblKetQua.ForeColor = Color.FromArgb(24, 77, 173);
                this.lblKetQua.Height = 34;
                this.lblKetQua.Padding = new Padding(20, 8, 20, 0);
                this.lblKetQua.Text = "Tìm thấy: 0 sinh viên";

                // dgvKetQua
                this.dgvKetQua.BackgroundColor = Color.White;
                this.dgvKetQua.BorderStyle = BorderStyle.None;
                this.dgvKetQua.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 77, 173);
                this.dgvKetQua.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                this.dgvKetQua.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                this.dgvKetQua.ColumnHeadersHeight = 36;
                this.dgvKetQua.Dock = DockStyle.Fill;
                this.dgvKetQua.EnableHeadersVisualStyles = false;
                this.dgvKetQua.RowTemplate.Height = 30;

                // FormTraCuuSinhVien
                this.AutoScaleDimensions = new SizeF(7F, 15F);
                this.AutoScaleMode = AutoScaleMode.Font;
                this.BackColor = Color.FromArgb(248, 250, 252);
                this.ClientSize = new Size(860, 560);
                this.Controls.Add(this.dgvKetQua);
                this.Controls.Add(this.lblKetQua);
                this.Controls.Add(this.pnlBoLoc);
                this.Controls.Add(this.pnlHeader);
                this.Font = new Font("Segoe UI", 9.5F);
                this.Name = "FormTraCuuSinhVien";
                this.StartPosition = FormStartPosition.CenterParent;
                this.Text = "Tra cứu Sinh viên";
                this.Load += new EventHandler(this.FormTimKiemSinhVien_Load);

                this.pnlHeader.ResumeLayout(false);
                this.pnlBoLoc.ResumeLayout(false);
                this.pnlBoLoc.PerformLayout();
                ((System.ComponentModel.ISupportInitialize)(this.nudDiemTu)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.nudDiemDen)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
                this.ResumeLayout(false);
            }
        
    }
}