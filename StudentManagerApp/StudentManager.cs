using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace StudentManagerApp
{
    public class StudentManager
    {
        private List<Student> _studentList;
        private const string DefaultFileName = "students_data.json";

        public List<Student> StudentList => _studentList;

        public StudentManager()
        {
            _studentList = new List<Student>();
            LoadFromFile(); // Tự động tải dữ liệu khi khởi tạo
        }

        public bool AddStudent(Student student)
        {
            if (_studentList.Any(s => s.MSSV.Equals(student.MSSV, System.StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Lỗi: Mã số sinh viên đã tồn tại!", "Trùng MSSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            _studentList.Add(student);
            return true;
        }

        public bool UpdateStudent(Student updatedStudent)
        {
            var existingStudent = _studentList.FirstOrDefault(s => s.MSSV == updatedStudent.MSSV);
            if (existingStudent != null)
            {
                existingStudent.HoVaTenLot = updatedStudent.HoVaTenLot;
                existingStudent.Ten = updatedStudent.Ten;
                existingStudent.NgaySinh = updatedStudent.NgaySinh;
                existingStudent.GioiTinh = updatedStudent.GioiTinh;
                existingStudent.SoCMND = updatedStudent.SoCMND;
                existingStudent.SoDT = updatedStudent.SoDT;
                existingStudent.Lop = updatedStudent.Lop;
                existingStudent.DiaChiLienLac = updatedStudent.DiaChiLienLac;
                existingStudent.MonHocDangKy = updatedStudent.MonHocDangKy;
                return true;
            }
            return false;
        }

        public List<Student> SearchStudent(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _studentList;
            }
            string lowerKeyword = keyword.ToLower();
            return _studentList.Where(s =>
                s.MSSV.ToLower().Contains(lowerKeyword) ||
                (s.HoVaTenLot + " " + s.Ten).ToLower().Contains(lowerKeyword) ||
                s.Lop.ToLower().Contains(lowerKeyword)
            ).ToList();
        }

        public void LoadFromFile(string filePath = DefaultFileName)
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                _studentList = JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
            }
        }

        public void SaveToFile(string filePath = DefaultFileName)
        {
            var json = JsonConvert.SerializeObject(_studentList, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
        // Dán hàm này vào trong class StudentManager
        public bool DeleteStudent(string mssv)
        {
            var studentToRemove = _studentList.FirstOrDefault(s => s.MSSV == mssv);
            if (studentToRemove != null)
            {
                _studentList.Remove(studentToRemove);
                return true;
            }
            return false;
        }
    }
}
