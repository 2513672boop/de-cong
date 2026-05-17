using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiOnTap1
{
    internal class QuanLy : NhanVien,IQuanLy
    {
        public string Phong { get; set; }
        public QuanLy() { }
        public QuanLy(string ten, int tuoi, string diaChi, int maNV, decimal luong, string viTri, string phong) : base(ten, tuoi, diaChi, maNV, luong, viTri)
        {
            Phong = phong;
        }
        public QuanLy (string b):base(b) 
        {
            string[] s = b.Split(',');
            Phong = s[7].Trim();
        }
        public override void HienThiThongTin()
        {
            Console.WriteLine(ToString());
        }
        public override void NhapThongTin()
        {
            base.NhapThongTin();
            Console.Write("Nhap phong: "); Phong = Console.ReadLine();
        }
        public override string ToString()
        {
            return base.ToString()+ $", Phong: {Phong}";
        }
    }
}
