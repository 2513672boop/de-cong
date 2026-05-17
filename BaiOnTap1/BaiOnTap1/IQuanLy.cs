using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiOnTap1
{
    /// <summary>
    /// Interface for Manager (inherits from INhanVien)
    /// </summary>
    internal interface IQuanLy : INhanVien
    {
        // Additional Properties for Manager
        string Phong { get; set; }
    }
}