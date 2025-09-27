// Form1.cs
using StudentManagerApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace StudentManagerApp
{
    public partial class Form1 : Form
    {
        private StudentManager _studentManager;
        private List<CheckBox> _monHocCheckBoxes;

        public Form1()
        {
            InitializeComponent();
            _studentManager = new StudentManager();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Nhóm các checkbox môn học lại để dễ quản lý
            _monHocCheckBoxes = new List<CheckBox>
            {
                chkMangMayTinh, chkHeDieuHanh, chkLapTrinhCSDL, chkLapTrinhMang,
                chkDoAnCoSo, chkPhuongPhapNCKH, chkLapTrinhTBDiDong, chkAnToanBaoMat
            };

            SetupDataGridView();
            RefreshDataGridView(_studentManager.StudentList);
        }

        private void SetupDataGridView()
        {
            dgvDanhSachSV.AutoGenerateColumns = false;
            dgvDanhSachSV.Columns.Clear();

            // Thêm các cột tương ứng với các thuộc tính của Student
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MSSV", HeaderText = "MSSV" });
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoVaTenLot", HeaderText = "Họ và tên lót", Width = 150 });
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ten", HeaderText = "Tên" });
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgaySinh", HeaderText = "Ngày sinh", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Lop", HeaderText = "Lớp" });
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoCMND", HeaderText = "Số CMND" });
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoDT", HeaderText = "Số điện thoại" });
            dgvDanhSachSV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiaChiLienLac", HeaderText = "Địa chỉ liên lạc", Width = 200 });
        }

        private void RefreshDataGridView(List<Student> students)
        {
            dgvDanhSachSV.DataSource = null;
            if (students != null && students.Any())
            {
                dgvDanhSachSV.DataSource = students;
            }
            ClearForm();
        }

        private void ClearForm()
        {
            txtMSSV.Clear();
            txtHoVaTenLot.Clear();
            txtTen.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            radNam.Checked = true;
            txtSoCMND.Clear();
            txtSoDT.Clear();
            txtLop.Clear();
            txtDiaChi.Clear();

            foreach (var chk in _monHocCheckBoxes)
            {
                chk.Checked = false;
            }

            txtMSSV.Enabled = true; // Cho phép nhập MSSV khi form trống
            dgvDanhSachSV.ClearSelection();
        }

        private void DisplayStudent(Student sv)
        {
            if (sv == null) return;

            txtMSSV.Text = sv.MSSV;
            txtHoVaTenLot.Text = sv.HoVaTenLot;
            txtTen.Text = sv.Ten;
            dtpNgaySinh.Value = sv.NgaySinh;
            radNam.Checked = (sv.GioiTinh == "Nam");
            radNu.Checked = (sv.GioiTinh == "Nữ");
            txtSoCMND.Text = sv.SoCMND;
            txtSoDT.Text = sv.SoDT;
            txtLop.Text = sv.Lop;
            txtDiaChi.Text = sv.DiaChiLienLac;

            // Đặt lại trạng thái checked cho các checkbox môn học
            foreach (var chk in _monHocCheckBoxes)
            {
                chk.Checked = sv.MonHocDangKy.Contains(chk.Text);
            }

            txtMSSV.Enabled = false; // Không cho sửa MSSV
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoVaTenLot.Text) ||
                string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(txtSoCMND.Text) ||
                string.IsNullOrWhiteSpace(txtLop.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ các trường thông tin bắt buộc (MSSV, Họ tên, Tên, Lớp, Số CMND).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void dgvDanhSachSV_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSachSV.SelectedRows.Count > 0)
            {
                var selectedRow = dgvDanhSachSV.SelectedRows[0];
                var selectedStudent = selectedRow.DataBoundItem as Student;
                DisplayStudent(selectedStudent);
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            var newStudent = new Student
            {
                MSSV = txtMSSV.Text,
                HoVaTenLot = txtHoVaTenLot.Text,
                Ten = txtTen.Text,
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                SoCMND = txtSoCMND.Text,
                SoDT = txtSoDT.Text,
                Lop = txtLop.Text,
                DiaChiLienLac = txtDiaChi.Text,
                MonHocDangKy = _monHocCheckBoxes.Where(chk => chk.Checked).Select(chk => chk.Text).ToList()
            };

            if (_studentManager.AddStudent(newStudent))
            {
                _studentManager.SaveToFile();
                RefreshDataGridView(_studentManager.StudentList);
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachSV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên từ danh sách để cập nhật.", "Chưa chọn sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            var updatedStudent = new Student
            {
                MSSV = txtMSSV.Text, // Lấy MSSV từ textbox (đã bị disable)
                HoVaTenLot = txtHoVaTenLot.Text,
                Ten = txtTen.Text,
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                SoCMND = txtSoCMND.Text,
                SoDT = txtSoDT.Text,
                Lop = txtLop.Text,
                DiaChiLienLac = txtDiaChi.Text,
                MonHocDangKy = _monHocCheckBoxes.Where(chk => chk.Checked).Select(chk => chk.Text).ToList()
            };

            if (_studentManager.UpdateStudent(updatedStudent))
            {
                _studentManager.SaveToFile();
                RefreshDataGridView(_studentManager.StudentList);
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Dán hàm này vào trong class Form1
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachSV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên từ danh sách để xóa.", "Chưa chọn sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedStudent = dgvDanhSachSV.SelectedRows[0].DataBoundItem as Student;
            if (selectedStudent == null) return;

            // Hiển thị hộp thoại xác nhận
            var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên '{selectedStudent.HoVaTenLot} {selectedStudent.Ten}' (MSSV: {selectedStudent.MSSV})?",
                                             "Xác nhận xóa",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                if (_studentManager.DeleteStudent(selectedStudent.MSSV))
                {
                    _studentManager.SaveToFile(); // Lưu lại danh sách sau khi xóa
                    RefreshDataGridView(_studentManager.StudentList);
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sinh viên để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Sử dụng chính textbox Họ và tên lót để tìm kiếm
            string keyword = txtHoVaTenLot.Text;
            var results = _studentManager.SearchStudent(keyword);
            RefreshDataGridView(results);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}