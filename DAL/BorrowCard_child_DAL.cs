using DTO; 
using System;
using System.Collections.Generic; 
using System.Data.SqlClient; 
using System.Data; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL 
{
    
    public class BorrowCard_child_DAL : ConnectToSql
    {
        // Phương thức hiển thị danh sách tất cả sách
        public List<Book> showListBook()
        {
            // Mở kết nối tới cơ sở dữ liệu
            openConnection();
            List<Book> listBook = new List<Book>(); // Danh sách lưu trữ sách
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "get_SACH_TG_TL"; // Stored procedure lấy thông tin sách, tác giả, thể loại
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                string ID = reader.GetString(0); // Mã sách
                string tenSach = ""; // Tên sách
                string tacGia = ""; // Tác giả
                string theLoai = ""; // Thể loại
                string NXB = ""; // Nhà xuất bản
                string namXB = DateTime.MinValue.ToString("dd-MM-yyyy"); // Giá trị mặc định cho năm xuất bản
                string tinhTrang = ""; // Tình trạng
                string soLuong = ""; // Số lượng
                string daMuon = ""; // Đã mượn
                string tonKho = ""; // Tồn kho

                // Kiểm tra và gán giá trị từ reader, tránh lỗi nếu giá trị null
                if (!reader.IsDBNull(1)) { tenSach = reader.GetString(1); }
                if (!reader.IsDBNull(3)) { tacGia = reader.GetString(3); }
                if (!reader.IsDBNull(5)) { theLoai = reader.GetString(5); }
                if (!reader.IsDBNull(7)) { NXB = reader.GetString(7); }
                if (!reader.IsDBNull(8)) { namXB = reader.GetString(8); }
                if (!reader.IsDBNull(9)) { tinhTrang = reader.GetString(9); }
                if (!reader.IsDBNull(10)) { soLuong = reader.GetString(10); }
                if (!reader.IsDBNull(11)) { daMuon = reader.GetString(11); }
                if (!reader.IsDBNull(12)) { tonKho = reader.GetString(12); }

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
            reader.Close(); // Đóng reader
            return listBook; // Trả về danh sách sách
        }

        // Phương thức hiển thị chi tiết sách dựa trên mã phiếu mượn
        public List<Book> showDetailBook(string cardID)
        {
            // Mở kết nối tới cơ sở dữ liệu
            openConnection();
            List<Book> listBook = new List<Book>(); // Danh sách lưu trữ sách
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "GetBookAndLoanDetailByMT"; // Stored procedure lấy chi tiết sách và mượn trả
            cmd.Parameters.AddWithValue("@mmt", cardID); // Tham số mã phiếu mượn
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                string ID = reader.GetString(0); // Mã sách
                string tenSach = ""; // Tên sách
                string tacGia = ""; // Tác giả
                string theLoai = ""; // Thể loại
                string NXB = ""; // Nhà xuất bản
                string namXB = DateTime.MinValue.ToString("dd-MM-yyyy"); // Giá trị mặc định cho năm xuất bản
                string soLuong = ""; // Số lượng
                string tonKho = ""; // Tồn kho
                string ngayMuon = ""; // Ngày mượn
                string ngayTra = ""; // Ngày trả

                // Gán giá trị trực tiếp (giả sử không null dựa trên logic hiện tại)
                tenSach = reader.GetString(1);
                tacGia = reader.GetString(3);
                theLoai = reader.GetString(5);
                NXB = reader.GetString(7);
                namXB = reader.GetString(8);
                tonKho = reader.GetString(12);
                ngayMuon = reader.GetString(15);
                ngayTra = reader.GetString(16);
                soLuong = reader.GetInt32(19).ToString(); // Chuyển số lượng thành chuỗi

                Book book = new Book(); // Tạo đối tượng Book
                book.idbook = ID;
                book.namebook = tenSach;
                book.authorName = tacGia;
                book.category = theLoai;
                book.nxbName = NXB;
                book.nbxYear = namXB;
                book.amount = soLuong;
                book.ton_kho = tonKho.ToString();
                book.dateBorrow = ngayMuon; // Ngày mượn
                book.dateReturn = ngayTra; // Ngày trả
                listBook.Add(book); // Thêm sách vào danh sách
            }
            reader.Close(); // Đóng reader
            return listBook; // Trả về danh sách chi tiết sách
        }

        // Phương thức tìm kiếm sách
        public List<Book> searchcu(string search)
        {
            List<Book> listBook = new List<Book>(); // Danh sách lưu trữ sách

            string tmp = search.Trim(); // Chuỗi tìm kiếm được cắt khoảng trắng
            openConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "SearchSach"; // Stored procedure tìm kiếm sách
            cmd.Parameters.AddWithValue("@search", tmp); // Tham số tìm kiếm
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                Book b = new Book(); // Tạo đối tượng Book mới cho mỗi bản ghi
                b.idbook = reader.GetString(0); // Mã sách
                b.namebook = reader.GetString(1); // Tên sách
                b.nxbName = reader.GetString(7); // Nhà xuất bản
                b.nbxYear = reader.GetString(8); // Năm xuất bản
                b.authorName = reader.GetString(3); // Tác giả
                b.category = reader.GetString(5); // Thể loại
                b.ton_kho = reader.GetString(12); // Tồn kho
                listBook.Add(b); // Thêm sách vào danh sách
            }
            reader.Close(); // Đóng reader
            return listBook; // Trả về danh sách sách
        }
    }
}