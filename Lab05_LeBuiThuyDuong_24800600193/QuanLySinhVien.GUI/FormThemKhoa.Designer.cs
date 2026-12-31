
namespace QuanLySinhVien.GUI
{
    partial class FormThemKhoa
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
            lblTenKhoa = new Label();
            btnLuu = new Button();
            btnHuy = new Button();
            txtTenKhoa = new TextBox();
            SuspendLayout();
            // 
            // lblTenKhoa
            // 
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(36, 34);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(56, 15);
            lblTenKhoa.TabIndex = 0;
            lblTenKhoa.Text = "Tên Khoa";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.ForestGreen;
            btnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(109, 130);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(131, 52);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = SystemColors.ControlDark;
            btnHuy.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(246, 130);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(131, 52);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(36, 61);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(341, 23);
            txtTenKhoa.TabIndex = 3;
            // 
            // FormThemKhoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(427, 204);
            Controls.Add(txtTenKhoa);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(lblTenKhoa);
            Name = "FormThemKhoa";
            Text = "Thêm Khoa Mới";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button btnHuy;
        private TextBox txtTenKhoa;
        private Label lblTenKhoa;
        private Button btnLuu;
    }
}