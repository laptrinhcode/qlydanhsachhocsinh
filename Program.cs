using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BaiTapB2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Student> students = new List<Student>
            {
                new Student(1, "An", 16),
                new Student(2, "Bình", 14),
                new Student(3, "Anh", 18),
                new Student(4, "Cường", 15),
                new Student(5, "Dũng", 19)
            };

            // a. In danh sach toan bo hoc sinh
            Console.WriteLine("a. Danh sách học sinh:");
            foreach (var s in students)
            {
                s.Xuat();
            }

            // b. Hoc sinh co tuoi tu 15 den 18
            Console.WriteLine("\nb. Học sinh có tuổi từ 15 đến 18:");
            var dsTuoi15Den18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in dsTuoi15Den18)
            {
                s.Xuat();
            }

            // c. Hoc sinh co ten bat dau bang chu "A"
            Console.WriteLine("\nc. Học sinh có tên bắt đầu bằng chữ A:");
            var dsTenA = students.Where(s => s.Name.StartsWith("A"));
            foreach (var s in dsTenA)
            {
                s.Xuat();
            }

            // d. Tong tuoi cua tat ca hoc sinh
            int tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine("\nd. Tổng tuổi của tất cả học sinh: " + tongTuoi);

            // e. Hoc sinh co tuoi lon nhat
            Console.WriteLine("\ne. Học sinh có tuổi lớn nhất:");
            int maxAge = students.Max(s => s.Age);
            var dsLonTuoiNhat = students.Where(s => s.Age == maxAge);
            foreach (var s in dsLonTuoiNhat)
            {
                s.Xuat();
            }

            // f. Sap xep theo tuoi tang dan
            Console.WriteLine("\nf. Danh sách học sinh theo tuổi tăng dần:");
            var dsSapXep = students.OrderBy(s => s.Age);
            foreach (var s in dsSapXep)
            {
                s.Xuat();
            }

            Console.ReadKey();
        }
    }
}
