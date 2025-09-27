// Form1.Designer.cs
namespace StudentManagerApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSoDT = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtLop = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSoCMND = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radNu = new System.Windows.Forms.RadioButton();
            this.radNam = new System.Windows.Forms.RadioButton();
            this.txtHoVaTenLot = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMSSV = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkAnToanBaoMat = new System.Windows.Forms.CheckBox();
            this.chkLapTrinhTBDiDong = new System.Windows.Forms.CheckBox();
            this.chkPhuongPhapNCKH = new System.Windows.Forms.CheckBox();
            this.chkDoAnCoSo = new System.Windows.Forms.CheckBox();
            this.chkLapTrinhMang = new System.Windows.Forms.CheckBox();
            this.chkLapTrinhCSDL = new System.Windows.Forms.CheckBox();
            this.chkHeDieuHanh = new System.Windows.Forms.CheckBox();
            this.chkMangMayTinh = new System.Windows.Forms.CheckBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnThemMoi = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dgvDanhSachSV = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachSV)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtDiaChi);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtSoDT);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtLop);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtSoCMND);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.dtpNgaySinh);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtTen);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.txtHoVaTenLot);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtMSSV);
            this.groupBox1.Controls.Add(this.label2);

            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(958, 169);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nhập thông tin sinh viên";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(111, 129);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(827, 22);
            this.txtDiaChi.TabIndex = 16;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(16, 132);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 16);
            this.label9.TabIndex = 15;
            this.label9.Text = "Địa chỉ liên lạc:";
            // 
            // txtSoDT
            // 
            this.txtSoDT.Location = new System.Drawing.Point(748, 97);
            this.txtSoDT.Name = "txtSoDT";
            this.txtSoDT.Size = new System.Drawing.Size(190, 22);
            this.txtSoDT.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(694, 100);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 16);
            this.label8.TabIndex = 13;
            this.label8.Text = "Số ĐT:";
            // 
            // txtLop
            // 
            this.txtLop.Location = new System.Drawing.Point(748, 64);
            this.txtLop.Name = "txtLop";
            this.txtLop.Size = new System.Drawing.Size(190, 22);
            this.txtLop.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(694, 67);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(33, 16);
            this.label7.TabIndex = 11;
            this.label7.Text = "Lớp:";
            // 
            // txtSoCMND
            // 
            this.txtSoCMND.Location = new System.Drawing.Point(111, 97);
            this.txtSoCMND.Name = "txtSoCMND";
            this.txtSoCMND.Size = new System.Drawing.Size(262, 22);
            this.txtSoCMND.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Số CMND:";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(111, 64);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(262, 22);
            this.dtpNgaySinh.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Ngày sinh:";
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(748, 30);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(190, 22);
            this.txtTen.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(694, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Tên:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radNu);
            this.groupBox3.Controls.Add(this.radNam);
            this.groupBox3.Location = new System.Drawing.Point(395, 21);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(273, 52);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Giới tính";
            // 
            // radNu
            // 
            this.radNu.AutoSize = true;
            this.radNu.Location = new System.Drawing.Point(167, 21);
            this.radNu.Name = "radNu";
            this.radNu.Size = new System.Drawing.Size(45, 20);
            this.radNu.TabIndex = 1;
            this.radNu.Text = "Nữ";
            this.radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            this.radNam.AutoSize = true;
            this.radNam.Checked = true;
            this.radNam.Location = new System.Drawing.Point(58, 21);
            this.radNam.Name = "radNam";
            this.radNam.Size = new System.Drawing.Size(57, 20);
            this.radNam.TabIndex = 0;
            this.radNam.TabStop = true;
            this.radNam.Text = "Nam";
            this.radNam.UseVisualStyleBackColor = true;
            // 
            // txtHoVaTenLot
            // 
            this.txtHoVaTenLot.Location = new System.Drawing.Point(111, 30);
            this.txtHoVaTenLot.Name = "txtHoVaTenLot";
            this.txtHoVaTenLot.Size = new System.Drawing.Size(262, 22);
            this.txtHoVaTenLot.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Họ và tên lót:";
            // 
            // txtMSSV
            // 
            this.txtMSSV.Location = new System.Drawing.Point(459, -3);
            this.txtMSSV.Name = "txtMSSV";
            this.txtMSSV.Size = new System.Drawing.Size(209, 22);
            this.txtMSSV.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(392, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "MSSV:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkAnToanBaoMat);
            this.groupBox2.Controls.Add(this.chkLapTrinhTBDiDong);
            this.groupBox2.Controls.Add(this.chkPhuongPhapNCKH);
            this.groupBox2.Controls.Add(this.chkDoAnCoSo);
            this.groupBox2.Controls.Add(this.chkLapTrinhMang);
            this.groupBox2.Controls.Add(this.chkLapTrinhCSDL);
            this.groupBox2.Controls.Add(this.chkHeDieuHanh);
            this.groupBox2.Controls.Add(this.chkMangMayTinh);
            this.groupBox2.Location = new System.Drawing.Point(12, 187);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(958, 93);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Môn học đăng ký";
            // 
            // chkAnToanBaoMat
            // 
            this.chkAnToanBaoMat.AutoSize = true;
            this.chkAnToanBaoMat.Location = new System.Drawing.Point(748, 59);
            this.chkAnToanBaoMat.Name = "chkAnToanBaoMat";
            this.chkAnToanBaoMat.Size = new System.Drawing.Size(176, 20);
            this.chkAnToanBaoMat.TabIndex = 7;
            this.chkAnToanBaoMat.Text = "An toàn và bảo mật hệ thống";
            this.chkAnToanBaoMat.UseVisualStyleBackColor = true;
            // 
            // chkLapTrinhTBDiDong
            // 
            this.chkLapTrinhTBDiDong.AutoSize = true;
            this.chkLapTrinhTBDiDong.Location = new System.Drawing.Point(748, 28);
            this.chkLapTrinhTBDiDong.Name = "chkLapTrinhTBDiDong";
            this.chkLapTrinhTBDiDong.Size = new System.Drawing.Size(193, 20);
            this.chkLapTrinhTBDiDong.TabIndex = 6;
            this.chkLapTrinhTBDiDong.Text = "Lập trình trên thiết bị di động";
            this.chkLapTrinhTBDiDong.UseVisualStyleBackColor = true;
            // 
            // chkPhuongPhapNCKH
            // 
            this.chkPhuongPhapNCKH.AutoSize = true;
            this.chkPhuongPhapNCKH.Location = new System.Drawing.Point(459, 59);
            this.chkPhuongPhapNCKH.Name = "chkPhuongPhapNCKH";
            this.chkPhuongPhapNCKH.Size = new System.Drawing.Size(155, 20);
            this.chkPhuongPhapNCKH.TabIndex = 5;
            this.chkPhuongPhapNCKH.Text = "Phương pháp NCKH";
            this.chkPhuongPhapNCKH.UseVisualStyleBackColor = true;
            // 
            // chkDoAnCoSo
            // 
            this.chkDoAnCoSo.AutoSize = true;
            this.chkDoAnCoSo.Location = new System.Drawing.Point(459, 28);
            this.chkDoAnCoSo.Name = "chkDoAnCoSo";
            this.chkDoAnCoSo.Size = new System.Drawing.Size(100, 20);
            this.chkDoAnCoSo.TabIndex = 4;
            this.chkDoAnCoSo.Text = "Đồ án cơ sở";
            this.chkDoAnCoSo.UseVisualStyleBackColor = true;
            // 
            // chkLapTrinhMang
            // 
            this.chkLapTrinhMang.AutoSize = true;
            this.chkLapTrinhMang.Location = new System.Drawing.Point(220, 59);
            this.chkLapTrinhMang.Name = "chkLapTrinhMang";
            this.chkLapTrinhMang.Size = new System.Drawing.Size(115, 20);
            this.chkLapTrinhMang.TabIndex = 3;
            this.chkLapTrinhMang.Text = "Lập trình mạng";
            this.chkLapTrinhMang.UseVisualStyleBackColor = true;
            // 
            // chkLapTrinhCSDL
            // 
            this.chkLapTrinhCSDL.AutoSize = true;
            this.chkLapTrinhCSDL.Location = new System.Drawing.Point(220, 28);
            this.chkLapTrinhCSDL.Name = "chkLapTrinhCSDL";
            this.chkLapTrinhCSDL.Size = new System.Drawing.Size(120, 20);
            this.chkLapTrinhCSDL.TabIndex = 2;
            this.chkLapTrinhCSDL.Text = "Lập trình CSDL";
            this.chkLapTrinhCSDL.UseVisualStyleBackColor = true;
            // 
            // chkHeDieuHanh
            // 
            this.chkHeDieuHanh.AutoSize = true;
            this.chkHeDieuHanh.Location = new System.Drawing.Point(19, 59);
            this.chkHeDieuHanh.Name = "chkHeDieuHanh";
            this.chkHeDieuHanh.Size = new System.Drawing.Size(108, 20);
            this.chkHeDieuHanh.TabIndex = 1;
            this.chkHeDieuHanh.Text = "Hệ điều hành";
            this.chkHeDieuHanh.UseVisualStyleBackColor = true;
            // 
            // chkMangMayTinh
            // 
            this.chkMangMayTinh.AutoSize = true;
            this.chkMangMayTinh.Location = new System.Drawing.Point(19, 28);
            this.chkMangMayTinh.Name = "chkMangMayTinh";
            this.chkMangMayTinh.Size = new System.Drawing.Size(114, 20);
            this.chkMangMayTinh.TabIndex = 0;
            this.chkMangMayTinh.Text = "Mạng máy tính";
            this.chkMangMayTinh.UseVisualStyleBackColor = true;
            // 
            // DÁN TOÀN BỘ CỤM CODE NÀY VÀO `Form1.Designer.cs` ĐỂ THAY THẾ CÁC NÚT CŨ
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(403, 298);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(110, 35);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.Location = new System.Drawing.Point(519, 298);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(110, 35);
            this.btnThemMoi.TabIndex = 3;
            this.btnThemMoi.Text = "Thêm mới";
            this.btnThemMoi.UseVisualStyleBackColor = true;
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnCapNhat.Location = new System.Drawing.Point(635, 298);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(110, 35);
            this.btnCapNhat.TabIndex = 4;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnXoa.Location = new System.Drawing.Point(751, 298);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(110, 35);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(867, 298);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 35);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dgvDanhSachSV);
            this.groupBox4.Location = new System.Drawing.Point(12, 339);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(958, 258);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Danh sách sinh viên";
            // 
            // dgvDanhSachSV
            // 
            this.dgvDanhSachSV.AllowUserToAddRows = false;
            this.dgvDanhSachSV.AllowUserToDeleteRows = false;
            this.dgvDanhSachSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSachSV.Location = new System.Drawing.Point(3, 18);
            this.dgvDanhSachSV.MultiSelect = false;
            this.dgvDanhSachSV.Name = "dgvDanhSachSV";
            this.dgvDanhSachSV.ReadOnly = true;
            this.dgvDanhSachSV.RowHeadersWidth = 51;
            this.dgvDanhSachSV.RowTemplate.Height = 24;
            this.dgvDanhSachSV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachSV.Size = new System.Drawing.Size(952, 237);
            this.dgvDanhSachSV.TabIndex = 0;
            this.dgvDanhSachSV.SelectionChanged += new System.EventHandler(this.dgvDanhSachSV_SelectionChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 609);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.btnThemMoi);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhập thông tin sinh viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachSV)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtMSSV;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHoVaTenLot;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSoCMND;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtLop;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSoDT;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkMangMayTinh;
        private System.Windows.Forms.CheckBox chkAnToanBaoMat;
        private System.Windows.Forms.CheckBox chkLapTrinhTBDiDong;
        private System.Windows.Forms.CheckBox chkPhuongPhapNCKH;
        private System.Windows.Forms.CheckBox chkDoAnCoSo;
        private System.Windows.Forms.CheckBox chkLapTrinhMang;
        private System.Windows.Forms.CheckBox chkLapTrinhCSDL;
        private System.Windows.Forms.CheckBox chkHeDieuHanh;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dgvDanhSachSV;
       
    }
}