using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiOnTap1
{
    /// <summary>
    /// Interface for Employee (inherits from INguoi)
    /// </summary>
    internal interface INhanVien : INguoi
    {
        // Additional Properties for Employee
        int MaNhanVien { get; set; }
        string ViTri { get; set; }
        decimal Luong { get; set; }
    }
}