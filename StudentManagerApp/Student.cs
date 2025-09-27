using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerApp
{
    [Serializable] // Cần thiết cho XmlSerializer
    public class Student
    {
        public string MSSV { get; set; }
        public string HoVaTenLot { get; set; }
        public string Ten { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoCMND { get; set; }
        public string SoDT { get; set; }
        public string Lop { get; set; }
        public string DiaChiLienLac { get; set; }
        public List<string> MonHocDangKy { get; set; }

        public Student()
        {
            MonHocDangKy = new List<string>();
            NgaySinh = DateTime.Now;
        }
    }
}
