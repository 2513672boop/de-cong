using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiOnTap1
{
    internal class Nguoi:INguoi
    {
        public string DiaChi { get; set; }
        public string Ten {  get; set; }
        public int Tuoi {  get; set; }
        public Nguoi() { }
        public Nguoi(string ten, int tuoi, string diaChi)
        {
            Ten = ten; Tuoi = tuoi; DiaChi = diaChi;
        }
        public Nguoi (string a)
        {
            string[] s = a.Split(',');
            Ten = s[1].Trim();
            Tuoi = int.Parse(s[2].Trim());
            DiaChi = s[3].Trim();
        }
        public virtual void HienThiThongTin()
        {
            Console.WriteLine(ToString());
        }
        public virtual void NhapThongTin()
        {
            Console.Write("Ten: "); Ten = Console.ReadLine();
            Console.Write("Tuoi: "); Tuoi = int.Parse(Console.ReadLine());
            Console.Write("Dia chi: "); DiaChi = Console.ReadLine();
        }
        public override string ToString()
        {
            return $"Dia chi:{DiaChi}| Ten:{Ten}| Tuoi:{Tuoi}";
        }
    }
}
