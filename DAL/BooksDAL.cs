using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient; // Thư viện để làm việc với SQL Server
using DTO; // Namespace chứa lớp DTO (Data Transfer Object), ở đây là lớp Book
using System.Security.Claims;
using System.Xml.Linq;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
//using System.Windows.Forms; // Thư viện cho giao diện người dùng
using System.Drawing; // Thư viện xử lý hình ảnh

namespace DAL // Namespace DAL (Data Access Layer) chứa các lớp xử lý truy cập dữ liệu
{
    // Định nghĩa lớp BooksDAL kế thừa từ ConnectToSql (giả sử ConnectToSql cung cấp kết nối SQL cơ bản)
    public class BooksDAL : ConnectToSql
    {
        // Chuỗi kết nối tới cơ sở dữ liệu SQL Server
        // Data Source: tên máy chủ (DESKTOP-9FDV4GV)
        // Initial Catalog: tên cơ sở dữ liệu (qlThuVien)
        // User ID và Password: thông tin đăng nhập (sa/123456)
        private static string connectionString = "Data Source=DESKTOP-9FDV4GV;Initial Catalog=qlThuVien;User ID=sa;Password=123456;";

        // Phương thức tạo mã ID tự động dựa trên mã code, tên bảng và tên cột
        public string AutoID(string prefix, string tableName, string colName)
        {
            string query = $"SELECT TOP 1 {colName} FROM {tableName} WHERE {colName} LIKE '{prefix}%' ORDER BY {colName} DESC";
            SqlCommand cmd = new SqlCommand(query, sqlCon);
            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                string oldID = result.ToString();
                // Cắt lấy phần số: MS001 -> 001 -> tăng lên 002
                int number = int.Parse(oldID.Substring(prefix.Length)) + 1;
                return prefix + number.ToString("D3"); // D3: luôn có 3 chữ số (VD: MS002)
            }
            else
            {
                return prefix + "001"; // Nếu chưa có mã nào trong bảng
            }
        }


        // Phương thức tính toán số lượng sách (tổng, đã mượn, tồn kho)
        public bool amountCacul()
        {
            // Mở kết nối tới cơ sở dữ liệu
            openConnection();
            int total = 0; // Tổng số lượng
            int borrow = 0; // Số lượng đã mượn
            int rest = 0; // Số lượng tồn kho

            Book b1 = new Book(); // Tạo đối tượng Book để lưu thông tin
            SqlCommand cmdb = new SqlCommand();
            cmdb.CommandType = CommandType.StoredProcedure;
            cmdb.CommandText = "selectBook"; // Stored procedure lấy thông tin sách
            cmdb.Connection = sqlCon;
            cmdb.ExecuteNonQuery(); // Thực thi (hiện tại không cần vì dùng ExecuteReader sau)
            SqlDataReader reader = cmdb.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read())
            {
                b1.idbook = reader.GetString(0); // Lấy mã sách
                // total = int.Parse(b1.amount); // Chưa hoàn thiện, cần lấy tổng từ cột amount
            }
            reader.Close();

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "count_CHI_TIET_MUON_TRA"; // Đếm số lần mượn sách
            cmd.Parameters.AddWithValue("@maSach", b1.idbook); // Tham số mã sách
            cmd.Connection = sqlCon;
            SqlDataReader reader1 = cmd.ExecuteReader();
            while (reader1.Read())
            {
                borrow = reader1.GetInt32(0); // Lấy số lượng đã mượn
            }
            reader1.Close();

            SqlCommand cmd1 = new SqlCommand();
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandText = "UpdateDaMuon"; // Cập nhật số lượng đã mượn
            cmd1.Parameters.AddWithValue("@maSach", b1.idbook);
            cmd1.Parameters.AddWithValue("@Da_Muon", borrow);
            cmd1.Connection = sqlCon;
            cmd1.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand();
            string query = "getAmountBook"; // Lấy tổng số lượng sách
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.CommandText = query;
            cmd2.Parameters.AddWithValue("ms", b1.idbook);
            cmd2.Connection = sqlCon;
            cmd2.ExecuteNonQuery();
            SqlDataReader reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                rest = reader2.GetInt32(2); // Lấy số lượng tồn kho (cột thứ 3)
            }
            reader2.Close();

            SqlCommand cmd3 = new SqlCommand();
            cmd3.CommandType = CommandType.StoredProcedure;
            cmd3.CommandText = "UpdateTonKho"; // Cập nhật tồn kho
            cmd3.Parameters.AddWithValue("@maSach", b1.idbook);
            cmd3.Parameters.AddWithValue("@tonKho", rest);
            cmd3.Connection = sqlCon;
            cmd3.ExecuteNonQuery();

            return true; // Trả về true nếu thành công (cần kiểm tra logic)
        }

        // Phương thức hiển thị danh sách sách
        public List<Book> showListBook()
        {
            openConnection();
            List<Book> listBook = new List<Book>(); // Danh sách lưu trữ sách
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "get_SACH_TG_TL"; // Stored procedure lấy thông tin sách, tác giả, thể loại
            cmd.Connection = sqlCon;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string ID = reader.GetString(0); // Mã sách
                string tenSach = "";
                string tacGia = "";
                string theLoai = "";
                string NXB = "";
                string namXB = DateTime.MinValue.ToString("dd-MM-yyyy"); // Giá trị mặc định cho năm xuất bản
                string tinhTrang = "";
                string soLuong = "";
                string daMuon = "";
                string tonKho = "";

                if (!reader.IsDBNull(1)) { tenSach = reader.GetString(1); } // Tên sách
                if (!reader.IsDBNull(3)) { tacGia = reader.GetString(3); } // Tác giả
                if (!reader.IsDBNull(5)) { theLoai = reader.GetString(5); } // Thể loại
                if (!reader.IsDBNull(7)) { NXB = reader.GetString(7); } // Nhà xuất bản
                if (!reader.IsDBNull(8)) { namXB = reader.GetString(8); } // Năm xuất bản
                if (!reader.IsDBNull(9)) { tinhTrang = reader.GetString(9); } // Tình trạng
                if (!reader.IsDBNull(10)) { soLuong = reader.GetString(10); } // Số lượng
                if (!reader.IsDBNull(11)) { daMuon = reader.GetString(11); } // Đã mượn
                if (!reader.IsDBNull(12)) { tonKho = reader.GetString(12); } // Tồn kho

                Book book = new Book(); // Tạo đối tượng Book
                book.idbook = ID;
                book.namebook = tenSach;
                book.authorName = tacGia;
                book.category = theLoai;
                book.nxbName = NXB;
                book.nbxYear = namXB;
                book.status = tinhTrang;
                book.amount = soLuong;
                book.da_muon = daMuon.ToString();
                book.ton_kho = tonKho.ToString();

                listBook.Add(book); // Thêm sách vào danh sách
            }
            reader.Close();
            return listBook; // Trả về danh sách sách
        }

        // Phương thức thêm sách mới
        public bool addBook(Book obj)
        {
            openConnection();

            string tenSach = obj.namebook.Trim();
            string tacGia = obj.authorName.Trim();
            string theLoai = obj.category.Trim();
            string namXB = obj.nbxYear.Trim();
            string tenNXB = obj.nxbName.Trim();
            string soLuong = obj.amount.Trim();
            string daMuon = "0";

            string query = "count_book"; // Kiểm tra sách đã tồn tại chưa
            SqlCommand cmd0 = new SqlCommand(query, sqlCon);
            cmd0.CommandType = CommandType.StoredProcedure;
            cmd0.Parameters.AddWithValue("@ten", tenSach);
            cmd0.Parameters.AddWithValue("@tenTL", theLoai);
            cmd0.Parameters.AddWithValue("@tenNXB", tenNXB);
            cmd0.Parameters.AddWithValue("@tenTg", tacGia);
            int check = (int)cmd0.ExecuteScalar();

            if (check == 0) // Sách chưa tồn tại
            {
                // 👉 Lúc này mới tạo mã sách vì chắc chắn sẽ thêm mới
                string ID = AutoID("MS", "SACH", "MaSach");
                string idTG = AutoID("TG", "TAC_GIA", "Ma_TG");
                string idTL = AutoID("TL", "THE_LOAI", "Ma_TL");
                string maNXB = AutoID("XB", "NHA_XUAT_BAN", "Ma_NXB");

                SqlCommand cmd = new SqlCommand("Insert_TacGia", sqlCon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@maTG", idTG);
                cmd.Parameters.AddWithValue("@tenTG", tacGia);
                int kqtg = cmd.ExecuteNonQuery();

                SqlCommand cmd1 = new SqlCommand("Insert_THE_LOAI", sqlCon);
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@mtl", idTL);
                cmd1.Parameters.AddWithValue("@ttl", theLoai);
                int kqtl = cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand("insert_NXB", sqlCon);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@maNXB", maNXB);
                cmd2.Parameters.AddWithValue("@tenNXB", tenNXB);
                int kqnxb = cmd2.ExecuteNonQuery();

                SqlCommand cmd3 = new SqlCommand("InsertSach", sqlCon);
                cmd3.CommandType = CommandType.StoredProcedure;
                cmd3.Parameters.AddWithValue("@masach", ID);
                cmd3.Parameters.AddWithValue("@tensach", tenSach);
                cmd3.Parameters.AddWithValue("@maTG", idTG);
                cmd3.Parameters.AddWithValue("@ttg", tacGia);
                cmd3.Parameters.AddWithValue("@mtl", idTL);
                cmd3.Parameters.AddWithValue("@ttl", theLoai);
                cmd3.Parameters.AddWithValue("@mnxb", maNXB);
                cmd3.Parameters.AddWithValue("@tnxb", tenNXB);
                cmd3.Parameters.AddWithValue("@namxb", namXB);
                cmd3.Parameters.AddWithValue("@tts", "Mới");
                cmd3.Parameters.AddWithValue("@soLuong", soLuong);
                cmd3.Parameters.AddWithValue("@daMuon", daMuon);
                cmd3.Parameters.AddWithValue("@tonKho", soLuong);
                int kq = cmd3.ExecuteNonQuery();

                if (kqtg == 0 || kqtl == 0 || kqnxb == 0 || kq == 0)
                    return false;
            }
            else // Sách đã tồn tại
            {
                SqlCommand cmd4 = new SqlCommand("find_MaSach_by_TenSach", sqlCon);
                cmd4.CommandType = CommandType.StoredProcedure;
                cmd4.Parameters.AddWithValue("@tenSach", tenSach);
                string oldId = (string)cmd4.ExecuteScalar();

                SqlCommand cmd5 = new SqlCommand("updateSoLuongSach", sqlCon);
                cmd5.CommandType = CommandType.StoredProcedure;
                cmd5.Parameters.AddWithValue("@soluong", int.Parse(soLuong));
                cmd5.Parameters.AddWithValue("@MaSach", oldId);
                cmd5.ExecuteNonQuery();

                SqlCommand cmd6 = new SqlCommand("update_Ton_Kho", sqlCon);
                cmd6.CommandType = CommandType.StoredProcedure;
                cmd6.Parameters.AddWithValue("@soluong", int.Parse(soLuong));
                cmd6.Parameters.AddWithValue("@MaSach", oldId);
                cmd6.ExecuteNonQuery();
            }

            return true;
        }


        // Phương thức cập nhật thông tin sách
        public bool updateBook(Book obj)
        {
            string id = obj.idbook.Trim(); // Mã sách
            string tenSach = obj.namebook.Trim(); // Tên sách
            string tacGia = obj.authorName.Trim(); // Tác giả
            string theLoai = obj.category.Trim(); // Thể loại
            string namXB = obj.nbxYear.Trim(); // Năm xuất bản
            string trangThai = obj.status.Trim(); // Tình trạng
            string tenNXB = obj.nxbName.Trim(); // Nhà xuất bản
            string soLuong = obj.amount.Trim(); // Số lượng

            openConnection();
            string ms = obj.idbook.Trim(); // Mã sách
            string maTacGia = ""; // Mã tác giả
            string maTheLoai = ""; // Mã thể loại
            string maNXB = ""; // Mã NXB

            SqlCommand cmd_Mtg = new SqlCommand();
            cmd_Mtg.CommandType = CommandType.StoredProcedure;
            cmd_Mtg.CommandText = "get_MaTG"; // Lấy mã tác giả
            cmd_Mtg.Parameters.AddWithValue("@ms", ms);
            cmd_Mtg.Connection = sqlCon;
            SqlDataReader reader = cmd_Mtg.ExecuteReader();
            while (reader.Read()) { maTacGia = reader.GetString(0); }
            reader.Close();

            SqlCommand cmd_Mtl = new SqlCommand();
            cmd_Mtl.CommandType = CommandType.StoredProcedure;
            cmd_Mtl.CommandText = "GetMaTLFromSACH"; // Lấy mã thể loại
            cmd_Mtl.Parameters.AddWithValue("@ms", ms);
            cmd_Mtl.Connection = sqlCon;
            SqlDataReader reader1 = cmd_Mtl.ExecuteReader();
            while (reader1.Read()) { maTheLoai = reader1.GetString(0); }
            reader1.Close();

            SqlCommand cmd_Mnxb = new SqlCommand();
            cmd_Mnxb.CommandType = CommandType.StoredProcedure;
            cmd_Mnxb.CommandText = "get_MaNXB"; // Lấy mã NXB
            cmd_Mnxb.Parameters.AddWithValue("@ms", ms);
            cmd_Mnxb.Connection = sqlCon;
            SqlDataReader reader2 = cmd_Mnxb.ExecuteReader();
            while (reader2.Read()) { maNXB = reader2.GetString(0); }
            reader2.Close();

            SqlCommand cmd1 = new SqlCommand();
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandText = "update_TenTG"; // Cập nhật tên tác giả
            cmd1.Parameters.AddWithValue("@mtg", maTacGia);
            cmd1.Parameters.AddWithValue("@ttg", tacGia);
            cmd1.Connection = sqlCon;
            int kqtg = cmd1.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand();
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.CommandText = "update_Ten_TL_by_MaTL"; // Cập nhật tên thể loại
            cmd2.Parameters.AddWithValue("@mtl", maTheLoai);
            cmd2.Parameters.AddWithValue("@ttl", theLoai);
            cmd2.Connection = sqlCon;
            int kqtl = cmd2.ExecuteNonQuery();

            SqlCommand cmd3 = new SqlCommand();
            cmd3.CommandType = CommandType.StoredProcedure;
            cmd3.CommandText = "updateTenNXB"; // Cập nhật tên NXB
            cmd3.Parameters.AddWithValue("@maNXB", maNXB);
            cmd3.Parameters.AddWithValue("@tenNXB", tenNXB);
            cmd3.Connection = sqlCon;
            int kqnxb = cmd3.ExecuteNonQuery();

            SqlCommand cmd4 = new SqlCommand();
            cmd4.CommandType = CommandType.StoredProcedure;
            cmd4.CommandText = "UpdateSach"; // Cập nhật thông tin sách
            cmd4.Parameters.AddWithValue("@masach", id);
            cmd4.Parameters.AddWithValue("@tensach", tenSach);
            cmd4.Parameters.AddWithValue("@tenTG", tacGia);
            cmd4.Parameters.AddWithValue("@tenTL", theLoai);
            cmd4.Parameters.AddWithValue("@tenNXB", tenNXB);
            cmd4.Parameters.AddWithValue("@namXB", namXB);
            cmd4.Parameters.AddWithValue("@tinhtrang", trangThai);
            cmd4.Parameters.AddWithValue("@soLuong", soLuong);
            cmd4.Connection = sqlCon;
            int kq = cmd4.ExecuteNonQuery();

            SqlCommand cmd5 = new SqlCommand();
            cmd5.CommandType = CommandType.Text; // Sử dụng câu lệnh SQL trực tiếp
            cmd5.CommandText = "UPDATE Sach SET Ton_Kho = CAST(So_Luong AS INT) - CAST(Da_Muon AS INT)"; // Cập nhật tồn kho
            cmd5.Connection = sqlCon;
            int update = cmd5.ExecuteNonQuery();

            // Kiểm tra nếu tất cả lệnh thực thi thành công
            if (kqtg > 0 && kqtl > 0 && kqnxb > 0 && kq > 0)
            {
                return true;
            }
            return false;
        }

        // Phương thức xóa sách
        public bool deleteBook(Book obj)
        {
            openConnection();
            string ms = obj.idbook.Trim(); // Mã sách
            string maTacGia = ""; // Mã tác giả
            string maTheLoai = ""; // Mã thể loại
            string maNXB = ""; // Mã NXB

            // Lấy mã tác giả từ bảng sách
            SqlCommand cmd_mtg = new SqlCommand();
            cmd_mtg.CommandType = CommandType.StoredProcedure;
            cmd_mtg.CommandText = "GetMaTGByMaSach";
            cmd_mtg.Parameters.AddWithValue("@ms", ms);
            cmd_mtg.Connection = sqlCon;
            SqlDataReader reader = cmd_mtg.ExecuteReader();
            while (reader.Read()) { maTacGia = reader.GetString(0); }
            reader.Close();

            SqlCommand cmd_Mtl = new SqlCommand();
            cmd_Mtl.CommandType = CommandType.StoredProcedure;
            cmd_Mtl.CommandText = "GetMaTLByMaSach"; // Lấy mã thể loại
            cmd_Mtl.Parameters.AddWithValue("@ms", ms);
            cmd_Mtl.Connection = sqlCon;
            SqlDataReader reader2 = cmd_Mtl.ExecuteReader();
            while (reader2.Read()) { maTheLoai = reader2.GetString(0); }
            reader2.Close();

            SqlCommand cmd_Mnxb = new SqlCommand();
            cmd_Mnxb.CommandType = CommandType.StoredProcedure;
            cmd_Mnxb.CommandText = "GetMaNXBByMaSach"; // Lấy mã NXB
            cmd_Mnxb.Parameters.AddWithValue("@ms", ms);
            cmd_Mnxb.Connection = sqlCon;
            SqlDataReader reader3 = cmd_Mnxb.ExecuteReader();
            while (reader3.Read()) { maNXB = reader3.GetString(0); }
            reader3.Close();

            // Kiểm tra xem sách có đang mượn không
            SqlCommand cmd6 = new SqlCommand();
            cmd6.CommandType = CommandType.StoredProcedure;
            cmd6.CommandText = "CheckSachInCTMT"; // Kiểm tra sách trong chi tiết mượn trả
            cmd6.Parameters.AddWithValue("@maSach", ms);
            cmd6.Connection = sqlCon;
            int muonTra = (int)cmd6.ExecuteScalar(); // Đếm số lần mượn

            if (muonTra == 0) // Nếu sách không đang mượn
            {
                SqlCommand cmd3 = new SqlCommand();
                cmd3.CommandType = CommandType.StoredProcedure;
                cmd3.CommandText = "DeleteSach"; // Xóa sách
                cmd3.Parameters.AddWithValue("@ms", ms);
                cmd3.Connection = sqlCon;
                int kq = cmd3.ExecuteNonQuery();

                SqlCommand cmd_Mtg = new SqlCommand();
                cmd_Mtg.CommandType = CommandType.StoredProcedure;
                cmd_Mtg.CommandText = "DeleteTacGia"; // Xóa tác giả
                cmd_Mtg.Parameters.AddWithValue("@mtg", maTacGia);
                cmd_Mtg.Connection = sqlCon;
                int kqtq = cmd_Mtg.ExecuteNonQuery();

                SqlCommand cmd_mtl = new SqlCommand();
                cmd_mtl.CommandType = CommandType.StoredProcedure;
                cmd_mtl.CommandText = "DeleteTheLoai"; // Xóa thể loại
                cmd_mtl.Parameters.AddWithValue("@mtl", maTheLoai);
                cmd_mtl.Connection = sqlCon;
                int kqtl = cmd_mtl.ExecuteNonQuery();

                SqlCommand cmd_mnxb = new SqlCommand();
                cmd_mnxb.CommandType = CommandType.StoredProcedure;
                cmd_mnxb.CommandText = "DeleteNhaXuatBan"; // Xóa NXB
                cmd_mnxb.Parameters.AddWithValue("@mnxb", maNXB);
                cmd_mnxb.Connection = sqlCon;
                int kqmnxb = cmd_mnxb.ExecuteNonQuery();

                // Kiểm tra nếu tất cả lệnh thực thi thành công
                if (kq > 0 && kqtq > 0 && kqtl > 0 && kqmnxb > 0)
                {
                    return true;
                }
            }
            return false; // Trả về false nếu không xóa được
        }

        // Phương thức tìm kiếm sách
        public List<Book> search(string search)
        {
            List<Book> listBook = new List<Book>(); // Danh sách lưu trữ sách
            Book b = new Book(); // Đối tượng Book tạm thời
            string tmp = search.Trim(); // Chuỗi tìm kiếm được cắt khoảng trắng
            openConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "SearchSach"; // Stored procedure tìm kiếm sách
            cmd.Parameters.AddWithValue("@search", tmp); // Tham số tìm kiếm
            cmd.Connection = sqlCon;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                b.idbook = reader.GetString(0); // Mã sách
                b.namebook = reader.GetString(1); // Tên sách
                b.nxbName = reader.GetString(2); // Nhà xuất bản
                b.nbxYear = reader.GetString(3); // Năm xuất bản
                b.authorName = reader.GetString(4); // Tác giả
                b.category = reader.GetString(5); // Thể loại
                b.amount = reader.GetString(6); // Số lượng
                b.da_muon = reader.GetString(7); // Đã mượn
                b.ton_kho = reader.GetString(8); // Tồn kho
                listBook.Add(b); // Thêm sách vào danh sách
            }
            reader.Close();
            return listBook; // Trả về danh sách sách
        }
    }
}