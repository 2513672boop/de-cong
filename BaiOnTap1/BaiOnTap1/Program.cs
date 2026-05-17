using BaiOnTap1;

internal class Program
{
    enum Menu
    {
        Thoat = 0,
        NhapTuFile = 1,
        XuatThongTin = 2,
        NhapThuCong = 3,
        TimMaNhanVien = 4,
        TimTheoTen = 5,
        TimTheoTuoi = 6,
        TimTheoViTri = 7,
        TimQuanLyTheoPhong = 8,
        TimTheoPhong = 9,
        SapXep = 15,
        SapXepTenTang = 16,
        SapXepTenGiam = 17,
        SapXepMaNVTang = 18,
        SapXepMaNVGiam = 19,
        XoaMaNhanVien = 10,
        XoaTheoTen = 11,
        XoaTheoTuoi = 12,
        XoaTheoViTri = 13,
        XoaTheoPhong = 14,
        XoaMaNhanVienDonGian = 20,
        XoaTheoTenDonGian = 21,
        XoaTheoTuoiDonGian = 22,
        XoaTheoViTriDonGian = 23,
        XoaTheoPhongDonGian = 24,
    }
    static void Main(string[] args)
    {
        QuanLyNhanVien ql = new QuanLyNhanVien();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== MENU QUAN LY NHAN VIEN ==========");
            Console.WriteLine("--- CAC PHEP TIM KIEM ---");
            Console.WriteLine($"{(int)Menu.NhapTuFile}. Nhap tu file");
            Console.WriteLine($"{(int)Menu.XuatThongTin}. Xuat Thong Tin");
            Console.WriteLine($"{(int)Menu.NhapThuCong}. Nhap thu cong");
            Console.WriteLine($"{(int)Menu.TimMaNhanVien}. Tim nhan vien theo ma");
            Console.WriteLine($"{(int)Menu.TimTheoTen}. Tim nhan vien theo ten");
            Console.WriteLine($"{(int)Menu.TimTheoTuoi}. Tim nhan vien theo tuoi");
            Console.WriteLine($"{(int)Menu.TimTheoViTri}. Tim nhan vien theo vi tri");
            Console.WriteLine($"{(int)Menu.TimQuanLyTheoPhong}. Tim quan ly theo phong");
            Console.WriteLine($"{(int)Menu.TimTheoPhong}. Tim theo phong (quan ly + nhan vien)");
            Console.WriteLine("--- CAC PHEP XOA ---");
            Console.WriteLine($"{(int)Menu.XoaMaNhanVien}. Xoa nhan vien theo ma");
            Console.WriteLine($"{(int)Menu.XoaTheoTen}. Xoa nhan vien theo ten");
            Console.WriteLine($"{(int)Menu.XoaTheoTuoi}. Xoa nhan vien theo tuoi");
            Console.WriteLine($"{(int)Menu.XoaTheoViTri}. Xoa nhan vien theo vi tri");
            Console.WriteLine($"{(int)Menu.XoaTheoPhong}. Xoa quan ly theo phong");
            Console.WriteLine($"{(int)Menu.XoaMaNhanVienDonGian}. Xoa nhan vien theo ma (don gian)");
            Console.WriteLine($"{(int)Menu.XoaTheoTenDonGian}. Xoa nhan vien theo ten (don gian)");
            Console.WriteLine($"{(int)Menu.XoaTheoTuoiDonGian}. Xoa nhan vien theo tuoi (don gian)");
            Console.WriteLine($"{(int)Menu.XoaTheoViTriDonGian}. Xoa nhan vien theo vi tri (don gian)");
            Console.WriteLine($"{(int)Menu.XoaTheoPhongDonGian}. Xoa quan ly theo phong (don gian)");
            Console.WriteLine($"{(int)Menu.SapXep}. Sap xep theo phong");
            Console.WriteLine($"{(int)Menu.SapXepTenTang}. Sap xep theo ten (tang)");
            Console.WriteLine($"{(int)Menu.SapXepTenGiam}. Sap xep theo ten (giam)");
            Console.WriteLine($"{(int)Menu.SapXepMaNVTang}. Sap xep theo ma NV (tang)");
            Console.WriteLine($"{(int)Menu.SapXepMaNVGiam}. Sap xep theo ma NV (giam)");
            Console.WriteLine($"{(int)Menu.Thoat}. Thoat chuong trinh");
            Console.WriteLine("==========================================");
            Console.Write("Chon chuc nang: ");
            if (!int.TryParse(Console.ReadLine(), out int chon))
                { 
                Console.WriteLine("Lua chon khong hop le!");
                continue;
                }
                Menu LuaChon = (Menu)chon;
        
            
            switch (LuaChon)
            {
                case Menu.Thoat:
                    Console.WriteLine("Dang thoat chuong trinh...");
                    return;

                case Menu.XuatThongTin:
                    ql.XuatThongTin();
                    break;

                case Menu.NhapTuFile:
                    ql.NhapTuFile("DanhSach.txt");
                    Console.WriteLine("Da nhap du lieu tu file!");
                    break;

                case Menu.NhapThuCong:
                    ql.NhapThongTin();
                    break;

                case Menu.TimMaNhanVien:
                {
                    var ketQua = ql.TimKiemMaNhanVien();
                    if (ketQua.Count == 0)
                        Console.WriteLine("Khong tim thay nhan vien theo ma!");
                    else
                    {
                        Console.WriteLine($"=== Tim thay {ketQua.Count} ket qua ===");
                        for (int i = 0; i < ketQua.Count; i++)
                            ketQua[i].HienThiThongTin();
                    }
                    break;
                }

                case Menu.TimTheoTen:
                {
                    var ketQua = ql.TimKiemTheoTen();
                    if (ketQua.Count == 0)
                        Console.WriteLine("Khong tim thay nhan vien theo ten!");
                    else
                    {
                        Console.WriteLine($"=== Tim thay {ketQua.Count} ket qua ===");
                        for (int i = 0; i < ketQua.Count; i++)
                            ketQua[i].HienThiThongTin();
                    }
                    break;
                }

                case Menu.TimTheoTuoi:
                {
                    var ketQua = ql.TimKiemTheoTuoi();
                    if (ketQua.Count == 0)
                        Console.WriteLine("Khong tim thay nhan vien theo tuoi!");
                    else
                    {
                        Console.WriteLine($"=== Tim thay {ketQua.Count} ket qua ===");
                        for (int i = 0; i < ketQua.Count; i++)
                            ketQua[i].HienThiThongTin();
                    }
                    break;
                }

                case Menu.TimTheoViTri:
                {
                    var ketQua = ql.TimKiemTheoViTri();
                    if (ketQua.Count == 0)
                        Console.WriteLine("Khong tim thay nhan vien theo vi tri!");
                    else
                    {
                        Console.WriteLine($"=== Tim thay {ketQua.Count} ket qua ===");
                        for (int i = 0; i < ketQua.Count; i++)
                            ketQua[i].HienThiThongTin();
                    }
                    break;
                }

                case Menu.TimQuanLyTheoPhong:
                {
                    var ketQua = ql.TimKiemQuanLyTheoPhongUI();
                    if (ketQua.Count == 0)
                        Console.WriteLine("Khong tim thay quan ly theo phong!");
                    else
                    {
                        Console.WriteLine($"=== Tim thay {ketQua.Count} quan ly ===");
                        for (int i = 0; i < ketQua.Count; i++)
                            ketQua[i].HienThiThongTin();
                    }
                    break;
                }

                case Menu.TimTheoPhong:
                {
                    var ketQua = ql.TimKiemTheoPhong();
                    int total = ketQua.Managers.Count + ketQua.Employees.Count;
                    if (total == 0)
                        Console.WriteLine("Khong tim thay nhan vien hoac quan ly theo phong!");
                    else
                    {
                        Console.WriteLine($"=== Tim thay {total} tong cong (Quan ly + Nhan vien) ===");
                        Console.WriteLine($"--- {ketQua.Managers.Count} Quan ly ---");
                        for (int i = 0; i < ketQua.Managers.Count; i++)
                            ketQua.Managers[i].HienThiThongTin();

                        Console.WriteLine($"--- {ketQua.Employees.Count} Nhan vien ---");
                        for (int i = 0; i < ketQua.Employees.Count; i++)
                            ketQua.Employees[i].HienThiThongTin();
                    }
                    break;
                }

                case Menu.XoaMaNhanVien:
                    ql.XoaMaNhanVien();
                    break;

                case Menu.XoaTheoTen:
                    ql.XoaTheoTen();
                    break;

                case Menu.XoaTheoTuoi:
                    ql.XoaTheoTuoi();
                    break;

                case Menu.XoaTheoViTri:
                    ql.XoaTheoViTri();
                    break;

                case Menu.XoaTheoPhong:
                    ql.XoaTheoPhong();
                    break;

                case Menu.XoaMaNhanVienDonGian:
                    ql.XoaMaNhanVienDonGian();
                    break;

                case Menu.XoaTheoTenDonGian:
                    ql.XoaTheoTenDonGian();
                    break;

                case Menu.XoaTheoTuoiDonGian:
                    ql.XoaTheoTuoiDonGian();
                    break;

                case Menu.XoaTheoViTriDonGian:
                    ql.XoaTheoViTriDonGian();
                    break;

                case Menu.XoaTheoPhongDonGian:
                    ql.XoaTheoPhongDonGian();
                    break;

                case Menu.SapXep:
                    ql.SapXepTangTheoPhong();
                    break;

                case Menu.SapXepTenTang:
                    ql.SapXepTheoTenTang();
                    break;

                case Menu.SapXepTenGiam:
                    ql.SapXepTheoTenGiam();
                    break;

                case Menu.SapXepMaNVTang:
                    ql.SapXepTheoMaNVTang();
                    break;

                case Menu.SapXepMaNVGiam:
                    ql.SapXepTheoMaNVGiam();
                    break;

                default:
                    Console.WriteLine("Khong co lua chon nay!");
                    break;
            }
            Console.WriteLine("\nBam phim bat ki de tiep tuc...");
            Console.ReadKey();
        }
    }


}