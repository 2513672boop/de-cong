
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BaiOnTap1
{
    internal class QuanLyNhanVien
    {
        List<Nguoi> collection = new List<Nguoi>();
        public void Them(Nguoi n)
        {
            collection.Add(n);

        }
        public int LuaChonNhap()
        {
            Console.WriteLine("Chon vai tro: Nhan Vien(1) | Quan Ly(2)"); 
            int chon = int.Parse(Console.ReadLine());
            return chon;
        }
        public void NhapThongTin()
        {
            int chon = LuaChonNhap();
            if (chon == 1)
            {
                NhanVien nv = new NhanVien();
                nv.NhapThongTin();
                Them(nv);
            }
            else if (chon == 2)
            {
                QuanLy ql = new QuanLy();
                ql.NhapThongTin();
                Them(ql);
            }
            else Console.WriteLine("Lua chon khong hop le!");
        }
        public void XuatThongTin()
        {
            if (collection.Count == 0)
                Console.WriteLine("Danh sach trong");
            foreach (Nguoi n in collection)
                n.HienThiThongTin();
        }
        //private Nguoi PhanTichDong(string dong)
        // {
        //     string[] part = dong.Split(',');
        //     string ten = part[0].Trim();
        //     int tuoi = int.Parse(part[1].Trim());
        //     string diaChi = part[2].Trim();
        //     int maNV = int.Parse(part[3].Trim());
        //     decimal Luong = decimal.Parse(part[4].Trim());
        //     string viTri = part[5].Trim();
        //     string phong = part[6].Trim();
        //    
        //
        // }
        public void NhapTuFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"[Error] khong tim thay {filename}");
                return;
            }
                StreamReader sr = new StreamReader(filename);
                string line = "";
                while ((line = sr.ReadLine()) != null)
                {
                if (line.StartsWith("QL"))
                    collection.Add(new QuanLy(line));
                else 
                    collection.Add(new NhanVien(line));
                }
        }
       // public void NhapNhanVien()
       // {
       //     Console.Write("Ten: "); string tenNV = Console.ReadLine();
       //     Console.Write("Tuoi: "); int tuoiNV = int.Parse(Console.ReadLine());
       //     Console.Write("Dia chi: "); string dcNV = Console.ReadLine();
       //     Console.Write("Ma NV: "); int maNV = int.Parse( Console.ReadLine());
       //     Console.Write("Luong: "); decimal luongNV = decimal.Parse(Console.ReadLine());
       //     Console.Write("Vi tri: "); string viTriNV = Console.ReadLine();
       //     Them(new NhanVien(tenNV, tuoiNV, dcNV, maNV, luongNV, viTriNV));
       // }
       // public void NhapQuanLy()
       // {
       //     Console.Write("Ten: "); string tenNV = Console.ReadLine();
       //     Console.Write("Tuoi: "); int tuoiNV = int.Parse(Console.ReadLine());
       //     Console.Write("Dia chi: "); string dcNV = Console.ReadLine();
       //     Console.Write("Ma NV: "); int maNV = int.Parse( Console.ReadLine());
       //     Console.Write("Luong: "); decimal luongNV = decimal.Parse(Console.ReadLine());
       //     Console.Write("Vi tri: "); string viTriNV = Console.ReadLine();
       //     Console.WriteLine("Phong: "); string phong = Console.ReadLine();
       //     Them(new QuanLy(tenNV, tuoiNV, dcNV, maNV, luongNV, viTriNV,phong));
       // }
        public void TimQuanLyTheoPhong(string tenPhong)
        {
            bool found = false;
            foreach (Nguoi n in collection)
            {
                if (n is QuanLy)
                {
                    QuanLy ql = (QuanLy)n;
                    if (ql.Phong.Equals(tenPhong, StringComparison.OrdinalIgnoreCase))
                    {
                        ql.HienThiThongTin();
                        found = true;
                    }
                }
            }
            if (!found) Console.WriteLine("Khong tim thay quan ly thuoc phong nay.");
        }
        public void XoaQuanLyTheoPhong(string tenPhong)
        {
            int count = 0;
   
            for (int i = collection.Count - 1; i >= 0; i--)
            {
                if (collection[i] is QuanLy)
                {
                    QuanLy ql = (QuanLy)collection[i];
                    if (ql.Phong.Equals(tenPhong, StringComparison.OrdinalIgnoreCase))
                    {
                        collection.RemoveAt(i);
                        count++;
                    }
                }
            }
            Console.WriteLine($"Da xoa {count} quan ly thuoc phong {tenPhong}.");
        }
        public void SapXepTangTheoPhong()
        {
            for (int i = 0; i < collection.Count - 1; i++)
            {
                for (int j = i + 1; j < collection.Count; j++)
                {
                    string phongI = (collection[i] as QuanLy)?.Phong ?? "";
                    string phongJ = (collection[j] as QuanLy)?.Phong ?? "";

                    if (string.Compare(phongI, phongJ, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Đổi chỗ
                        Nguoi temp = collection[i];
                        collection[i] = collection[j];
                        collection[j] = temp;
                    }
                }
            }
            Console.WriteLine("Da sap xep xong!");
        }

        public void SapXepTheoTenTang()
        {
            for (int i = 0; i < collection.Count - 1; i++)
            {
                for (int j = i + 1; j < collection.Count; j++)
                {
                    string tenI = collection[i]?.Ten ?? "";
                    string tenJ = collection[j]?.Ten ?? "";

                    if (string.Compare(tenI, tenJ, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Nguoi temp = collection[i];
                        collection[i] = collection[j];
                        collection[j] = temp;
                    }
                }
            }
            Console.WriteLine("Da sap xep theo ten (tang)!");
        }

        public void SapXepTheoTenGiam()
        {
            for (int i = 0; i < collection.Count - 1; i++)
            {
                for (int j = i + 1; j < collection.Count; j++)
                {
                    string tenI = collection[i]?.Ten ?? "";
                    string tenJ = collection[j]?.Ten ?? "";

                    if (string.Compare(tenI, tenJ, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        Nguoi temp = collection[i];
                        collection[i] = collection[j];
                        collection[j] = temp;
                    }
                }
            }
            Console.WriteLine("Da sap xep theo ten (giam)!");
        }

        public void SapXepTheoMaNVTang()
        {
            for (int i = 0; i < collection.Count - 1; i++)
            {
                for (int j = i + 1; j < collection.Count; j++)
                {
                    int maI = (collection[i] as NhanVien)?.MaNhanVien ?? 0;
                    int maJ = (collection[j] as NhanVien)?.MaNhanVien ?? 0;

                    if (maI > maJ)
                    {
                        Nguoi temp = collection[i];
                        collection[i] = collection[j];
                        collection[j] = temp;
                    }
                }
            }
            Console.WriteLine("Da sap xep theo ma NV (tang)!");
        }

        public void SapXepTheoMaNVGiam()
        {
            for (int i = 0; i < collection.Count - 1; i++)
            {
                for (int j = i + 1; j < collection.Count; j++)
                {
                    int maI = (collection[i] as NhanVien)?.MaNhanVien ?? 0;
                    int maJ = (collection[j] as NhanVien)?.MaNhanVien ?? 0;

                    if (maI < maJ)
                    {
                        Nguoi temp = collection[i];
                        collection[i] = collection[j];
                        collection[j] = temp;
                    }
                }
            }
            Console.WriteLine("Da sap xep theo ma NV (giam)!");
        }

        // ===================== GENERIC SEARCH METHOD (DELEGATE APPROACH) =====================
        /// <summary>
        /// Generic search method using delegate - returns filtered results
        /// </summary>
        public List<Nguoi> TimKiem(Func<Nguoi, bool> dieukien)
        {
            List<Nguoi> ketQua = new List<Nguoi>();
            for (int i = 0; i < collection.Count; i++)
            {
                if (dieukien(collection[i]))
                    ketQua.Add(collection[i]);
            }
            return ketQua;
        }

        // ===================== SEARCH BY EMPLOYEE ID =====================
        /// <summary>
        /// Search employee by ID - prompts user for input
        /// </summary>
        public List<Nguoi> TimKiemMaNhanVien()
        {
            Console.Write("Nhap ma nhan vien can tim: ");
            if (!int.TryParse(Console.ReadLine(), out int maNV))
            {
                Console.WriteLine("Ma nhan vien khong hop le!");
                return new List<Nguoi>();
            }

            var ketQua = TimKiem
                (n => n is NhanVien nv && !(n is QuanLy) && nv.MaNhanVien == maNV);
            return ketQua;
        }

        // ===================== SEARCH BY NAME =====================
        /// <summary>
        /// Search employee by name - prompts user for input
        /// </summary>
        public List<Nguoi> TimKiemTheoTen()
        {
            Console.Write("Nhap ten nhan vien can tim: ");
            string ten = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ten))
            {
                Console.WriteLine("Ten khong duoc de trong!");
                return new List<Nguoi>();
            }

            var ketQua = TimKiem(n => 
                n is NhanVien nv && !(n is QuanLy) && 
                nv.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase)
            );
            return ketQua;
        }

        // ===================== SEARCH BY AGE =====================
        /// <summary>
        /// Search employee by age - prompts user for input
        /// </summary>
        public List<Nguoi> TimKiemTheoTuoi()
        {
            Console.Write("Nhap tuoi nhan vien can tim: ");
            if (!int.TryParse(Console.ReadLine(), out int tuoi))
            {
                Console.WriteLine("Tuoi khong hop le!");
                return new List<Nguoi>();
            }

            var ketQua = TimKiem(n => 
                n is NhanVien nv && !(n is QuanLy) && nv.Tuoi == tuoi
            );
            return ketQua;
        }

        // ===================== SEARCH BY POSITION =====================
        /// <summary>
        /// Search employee by position - prompts user for input
        /// </summary>
        public List<Nguoi> TimKiemTheoViTri()
        {
            Console.Write("Nhap vi tri can tim: ");
            string viTri = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(viTri))
            {
                Console.WriteLine("Vi tri khong duoc de trong!");
                return new List<Nguoi>();
            }

            var ketQua = TimKiem(n => 
                n is NhanVien nv && !(n is QuanLy) && 
                nv.ViTri.Equals(viTri, StringComparison.OrdinalIgnoreCase)
            );
            return ketQua;
        }

        // ===================== SEARCH MANAGER BY DEPARTMENT =====================
        /// <summary>
        /// Search manager by department - prompts user for input
        /// </summary>
        public List<Nguoi> TimKiemQuanLyTheoPhongUI()
        {
            Console.Write("Nhap ten phong can tim: ");
            string phong = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(phong))
            {
                Console.WriteLine("Ten phong khong duoc de trong!");
                return new List<Nguoi>();
            }

            var ketQua = TimKiem(n => 
                n is QuanLy ql && ql.Phong.Equals(phong, StringComparison.OrdinalIgnoreCase)
            );
            return ketQua;
        }

        // ===================== SEARCH BY DEPARTMENT (BOTH EMPLOYEES & MANAGERS) =====================
        /// <summary>
        /// Search all people (both employees and managers) in a specific department - prompts user for input
        /// </summary>
        public (List<Nguoi> Managers, List<Nguoi> Employees) TimKiemTheoPhong()
        {
            Console.Write("Nhap ten phong can tim: ");
            string phong = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(phong))
            {
                Console.WriteLine("Ten phong khong duoc de trong!");
                return (new List<Nguoi>(), new List<Nguoi>());
            }

            // Search for both managers and regular employees in that department
            var managers = TimKiem(n => 
                n is QuanLy ql && ql.Phong.Equals(phong, StringComparison.OrdinalIgnoreCase)
            );

            var employees = TimKiem(n => 
                n is NhanVien nv && !(n is QuanLy) && 
                nv.ViTri.Contains(phong, StringComparison.OrdinalIgnoreCase)
            );

            // Alternative: search by position containing phong name if needed
            // You can also use DiaChi if departments are location-based

            // Combine results
            List<Nguoi> allResults = new List<Nguoi>();
            allResults.AddRange(managers);
            allResults.AddRange(employees);

            return (managers, employees);
        }

        // ===================== DELETE METHODS - REUSING TIMKIEM SEARCH =====================

        // ===================== DELETE BY EMPLOYEE ID =====================
        /// <summary>
        /// Delete employee by ID - reuses TimKiem delegate to find then delete
        /// </summary>
        public void XoaMaNhanVien()
        {
            Console.Write("Nhap ma nhan vien can xoa: ");
            if (!int.TryParse(Console.ReadLine(), out int maNV))
            {
                Console.WriteLine("Ma nhan vien khong hop le!");
                return;
            }

            var ketQua = TimKiem(n =>
                n is NhanVien nv && !(n is QuanLy) && nv.MaNhanVien == maNV
            );

            if (ketQua.Count == 0)
            {
                Console.WriteLine($"Khong tim thay nhan vien voi ma: {maNV}");
                return;
            }

            Console.WriteLine($"Tim thay {ketQua.Count} nhan vien(s) can xoa:");
            for (int i = 0; i < ketQua.Count; i++)
                ketQua[i].HienThiThongTin();

            Console.Write("Ban chac chan muon xoa? (Y/N): ");

            if (!Console.ReadLine()?.Equals("Y", StringComparison.OrdinalIgnoreCase) ?? false)
            {
                Console.WriteLine("Huy phep xoa.");
                return;
            }

            int removed = collection.RemoveAll(item =>
                item is NhanVien nv &&
                !(item is QuanLy) &&
                nv.MaNhanVien == maNV);

            Console.WriteLine($"Da xoa {removed} nhan vien.");
        }

        // ===================== DELETE BY NAME =====================
        /// <summary>
        /// Delete employee by name - reuses TimKiem delegate to find then delete
        /// </summary>
        public void XoaTheoTen()
        {
            Console.Write("Nhap ten nhan vien can xoa: ");
            string ten = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ten))
            {
                Console.WriteLine("Ten khong duoc de trong!");
                return;
            }

            // Find employees to delete using TimKiem
            var ketQua = TimKiem(n => 
                n is NhanVien nv && !(n is QuanLy) && 
                nv.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase)
            );

            if (ketQua.Count == 0)
            {
                Console.WriteLine($"Khong tim thay nhan vien ten: {ten}");
                return;
            }

            Console.WriteLine($"Tim thay {ketQua.Count} nhan vien(s) can xoa:");
            for (int i = 0; i < ketQua.Count; i++)
                ketQua[i].HienThiThongTin();

            Console.Write("Ban chac chan muon xoa? (Y/N): ");
            string confirm = Console.ReadLine();

            if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                int count = 0;
                for (int i = collection.Count - 1; i >= 0; i--)
                {
                    if (collection[i] is NhanVien nv && !(collection[i] is QuanLy))
                    {
                        if (nv.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase))
                        {
                            collection.RemoveAt(i);
                            count++;
                        }
                    }
                }
                Console.WriteLine($"Da xoa {count} nhan vien.");
            }
            else
                Console.WriteLine("Huy phep xoa.");
        }

        public void XoaMaNhanVienDonGian()
        {
            Console.Write("Nhap ma nhan vien can xoa: ");
            if (!int.TryParse(Console.ReadLine(), out int maNV))
            {
                Console.WriteLine("Ma nhan vien khong hop le!");
                return;
            }

            int removed = collection.RemoveAll(item =>
                item is NhanVien nv && !(item is QuanLy) && nv.MaNhanVien == maNV);

            Console.WriteLine($"Da xoa {removed} nhan vien.");
        }

        public void XoaTheoTenDonGian()
        {
            Console.Write("Nhap ten nhan vien can xoa: ");
            string ten = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ten))
            {
                Console.WriteLine("Ten khong duoc de trong!");
                return;
            }

            int removed = collection.RemoveAll(item =>
                item is NhanVien nv && !(item is QuanLy) &&
                nv.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"Da xoa {removed} nhan vien.");
        }

        public void XoaTheoTuoiDonGian()
        {
            Console.Write("Nhap tuoi nhan vien can xoa: ");
            if (!int.TryParse(Console.ReadLine(), out int tuoi))
            {
                Console.WriteLine("Tuoi khong hop le!");
                return;
            }

            int removed = collection.RemoveAll(item =>
                item is NhanVien nv && !(item is QuanLy) && nv.Tuoi == tuoi);

            Console.WriteLine($"Da xoa {removed} nhan vien.");
        }

        public void XoaTheoViTriDonGian()
        {
            Console.Write("Nhap vi tri can xoa: ");
            string viTri = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(viTri))
            {
                Console.WriteLine("Vi tri khong duoc de trong!");
                return;
            }

            int removed = collection.RemoveAll(item =>
                item is NhanVien nv && !(item is QuanLy) &&
                nv.ViTri.Equals(viTri, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"Da xoa {removed} nhan vien.");
        }

        public void XoaTheoPhongDonGian()
        {
            Console.Write("Nhap ten phong can xoa: ");
            string phong = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(phong))
            {
                Console.WriteLine("Ten phong khong duoc de trong!");
                return;
            }

            int removed = collection.RemoveAll(item =>
                item is QuanLy ql && ql.Phong.Equals(phong, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"Da xoa {removed} quan ly.");
        }

        // ===================== DELETE BY AGE =====================
        /// <summary>
        /// Delete employee by age - reuses TimKiem delegate to find then delete
        /// </summary>
        public void XoaTheoTuoi()
        {
            Console.Write("Nhap tuoi nhan vien can xoa: ");
            if (!int.TryParse(Console.ReadLine(), out int tuoi))
            {
                Console.WriteLine("Tuoi khong hop le!");
                return;
            }

            // Find employees to delete using TimKiem
            var ketQua = TimKiem(n => 
                n is NhanVien nv && !(n is QuanLy) && nv.Tuoi == tuoi
            );

            if (ketQua.Count == 0)
            {
                Console.WriteLine($"Khong tim thay nhan vien tuoi: {tuoi}");
                return;
            }

            Console.WriteLine($"Tim thay {ketQua.Count} nhan vien(s) can xoa:");
            for (int i = 0; i < ketQua.Count; i++)
                ketQua[i].HienThiThongTin();

            Console.Write("Ban chac chan muon xoa? (Y/N): ");
            string confirm = Console.ReadLine();

            if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                int count = 0;
                for (int i = collection.Count - 1; i >= 0; i--)
                {
                    if (collection[i] is NhanVien nv && !(collection[i] is QuanLy))
                    {
                        if (nv.Tuoi == tuoi)
                        {
                            collection.RemoveAt(i);
                            count++;
                        }
                    }
                }
                Console.WriteLine($"Da xoa {count} nhan vien.");
            }
            else
                Console.WriteLine("Huy phep xoa.");
        }

        // ===================== DELETE BY POSITION =====================
        /// <summary>
        /// Delete employee by position - reuses TimKiem delegate to find then delete
        /// </summary>
        public void XoaTheoViTri()
        {
            Console.Write("Nhap vi tri can xoa: ");
            string viTri = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(viTri))
            {
                Console.WriteLine("Vi tri khong duoc de trong!");
                return;
            }

            // Find employees to delete using TimKiem
            var ketQua = TimKiem(n => 
                n is NhanVien nv && !(n is QuanLy) && 
                nv.ViTri.Equals(viTri, StringComparison.OrdinalIgnoreCase)
            );

            if (ketQua.Count == 0)
            {
                Console.WriteLine($"Khong tim thay nhan vien o vi tri: {viTri}");
                return;
            }

            Console.WriteLine($"Tim thay {ketQua.Count} nhan vien(s) can xoa:");
            for (int i = 0; i < ketQua.Count; i++)
                ketQua[i].HienThiThongTin();

            Console.Write("Ban chac chan muon xoa? (Y/N): ");
            string confirm = Console.ReadLine();

            if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                int count = 0;
                for (int i = collection.Count - 1; i >= 0; i--)
                {
                    if (collection[i] is NhanVien nv && !(collection[i] is QuanLy))
                    {
                        if (nv.ViTri.Equals(viTri, StringComparison.OrdinalIgnoreCase))
                        {
                            collection.RemoveAt(i);
                            count++;
                        }
                    }
                }
                Console.WriteLine($"Da xoa {count} nhan vien.");
            }
            else
                Console.WriteLine("Huy phep xoa.");
        }

        // ===================== DELETE MANAGER BY DEPARTMENT =====================
        /// <summary>
        /// Delete manager by department - reuses TimKiem delegate to find then delete
        /// </summary>
        public void XoaTheoPhong()
        {
            Console.Write("Nhap ten phong can xoa: ");
            string phong = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(phong))
            {
                Console.WriteLine("Ten phong khong duoc de trong!");
                return;
            }

            // Find managers to delete using TimKiem
            var ketQua = TimKiem(n => 
                n is QuanLy ql && ql.Phong.Equals(phong, StringComparison.OrdinalIgnoreCase)
            );

            if (ketQua.Count == 0)
            {
                Console.WriteLine($"Khong tim thay quan ly o phong: {phong}");
                return;
            }

            Console.WriteLine($"Tim thay {ketQua.Count} quan ly(s) can xoa:");
            for (int i = 0; i < ketQua.Count; i++)
                ketQua[i].HienThiThongTin();

            Console.Write("Ban chac chan muon xoa? (Y/N): ");
            string confirm = Console.ReadLine();

            if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                int count = 0;
                for (int i = collection.Count - 1; i >= 0; i--)
                {
                    if (collection[i] is QuanLy ql)
                    {
                        if (ql.Phong.Equals(phong, StringComparison.OrdinalIgnoreCase))
                        {
                            collection.RemoveAt(i);
                            count++;
                        }
                    }
                }
                Console.WriteLine($"Da xoa {count} quan ly.");
            }
            else
                Console.WriteLine("Huy phep xoa.");
        }
        // Add near other public methods in QuanLyNhanVien
        public void HienThiTongLuong()
        {
            decimal tongLuong = 0m;

            for (int i = 0; i < collection.Count; i++)
            {
                if (collection[i] is NhanVien nv)
                    tongLuong += nv.Luong;
            }

            Console.WriteLine($"Tong luong tat ca nhan vien: {tongLuong}");
        }

    }
}
