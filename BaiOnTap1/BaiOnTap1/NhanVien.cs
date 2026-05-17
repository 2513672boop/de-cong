using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiOnTap1
{
    internal class NhanVien : Nguoi,INhanVien
    {
        public decimal Luong { get; set; }
        public int MaNhanVien { get; set; }
        public string ViTri { get; set; }
       
        public NhanVien(string ten, int tuoi, string diaChi, int maNV, decimal luong, string viTri): base (ten,tuoi,diaChi)
            
        {
            MaNhanVien = maNV ; Luong = luong; ViTri = viTri;
        }
        public NhanVien() { }
        public NhanVien(string a):base(a)
        {
            string[] s = a.Split(',');
            MaNhanVien = int.Parse(s[4].Trim());
            ViTri = s[5].Trim();
            Luong = int.Parse(s[6].Trim());
        }
        public override void HienThiThongTin()
        {
            Console.WriteLine(ToString());
        }
        public override void NhapThongTin()
        {
            base.NhapThongTin();
            Console.Write("Nhap ma nhan vien: "); MaNhanVien =int.Parse(Console.ReadLine());
            Console.Write("Nhap vi tri: "); ViTri = Console.ReadLine();
            Console.Write("Nhap luong: "); Luong = decimal.Parse(Console.ReadLine());   
        }
        public override string ToString()
        {
            return base.ToString() + $", MaNV: {MaNhanVien}, Luong: {Luong}, ViTri: {ViTri}";
        }
    }
}
