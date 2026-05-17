using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiOnTap1
{
    /// <summary>
    /// Interface for Person (base interface)
    /// </summary>
    internal interface INguoi
    {
        // Properties
        string DiaChi { get; set; }
        string Ten { get; set; }
        int Tuoi { get; set; }

        // Methods
        void HienThiThongTin();
        void NhapThongTin();
    }
}