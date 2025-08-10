using System; // Thư viện cơ bản của .NET
using System.Collections.Generic; // Thư viện hỗ trợ danh sách
using System.Data; // Thư viện hỗ trợ làm việc với dữ liệu
using System.Data.SqlClient; // Thư viện để làm việc với SQL Server
using System.Linq; // Thư viện hỗ trợ truy vấn LINQ
using System.Text; // Thư viện hỗ trợ xử lý chuỗi
using System.Text.RegularExpressions; // Thư viện hỗ trợ biểu thức chính quy
using System.Threading.Tasks; // Thư viện hỗ trợ lập trình bất đồng bộ
using DTO; // Namespace chứa lớp DTO (Data Transfer Object), ở đây là lớp Book
using static System.Net.Mime.MediaTypeNames; // Thư viện hỗ trợ các kiểu MIME (không sử dụng trong mã này)

namespace DAL // Namespace DAL (Data Access Layer) chứa các lớp xử lý truy cập dữ liệu
{
    // Định nghĩa lớp Main_user_DAL kế thừa từ ConnectToSql (giả sử ConnectToSql cung cấp kết nối SQL cơ bản)
    public class Main_user_DAL : ConnectToSql
    {
        // Phương thức lấy danh sách tất cả sách từ cơ sở dữ liệu
        public List<Book> GetBooks()
        {
            List<Book> books = new List<Book>(); // Danh sách lưu trữ sách
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "SelectAllSach"; // Stored procedure lấy tất cả sách
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                string masach = reader.GetString(0); // Mã sách
                string tensach = reader.GetString(1); // Tên sách
                string tentg = reader.GetString(2); // Tên tác giả
                string tennxb = reader.GetString(3); // Tên nhà xuất bản
                string namxb = reader.GetString(4); // Năm xuất bản
                string tentl = reader.GetString(5); // Tên thể loại
                string tonkho; // Tồn kho
                if (!reader.IsDBNull(6)) // Kiểm tra nếu cột tồn kho không null
                {
                    tonkho = reader.GetString(6); // Lấy giá trị tồn kho
                }
                else
                {
                    tonkho = "0"; // Gán giá trị mặc định nếu tồn kho null
                }

                Book b = new Book(); // Tạo đối tượng Book
                b.idbook = masach; // Gán mã sách
                b.namebook = tensach; // Gán tên sách
                b.authorName = tentg; // Gán tên tác giả
                b.nxbName = tennxb; // Gán tên nhà xuất bản
                b.nbxYear = namxb; // Gán năm xuất bản
                b.category = tentl; // Gán thể loại
                b.ton_kho = tonkho; // Gán tồn kho
                books.Add(b); // Thêm sách vào danh sách
            }
            reader.Close(); // Đóng reader
            return books; // Trả về danh sách sách
        }

        // Phương thức tìm kiếm sách theo mã hoặc tên
        public Book SearchBook(string search, Book b)
        {
            string tmp = search.Trim(); // Chuỗi tìm kiếm được cắt khoảng trắng
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "SearchSachByMaOrTen"; // Stored procedure tìm kiếm sách
            cmd.Parameters.AddWithValue("@ma", tmp); // Tham số tìm kiếm (mã hoặc tên sách)
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi (thường chỉ có 1 bản ghi)
            {
                b.idbook = reader.GetString(0); // Mã sách
                b.namebook = reader.GetString(1); // Tên sách
                b.authorName = reader.GetString(3); // Tên tác giả
                b.nxbName = reader.GetString(7); // Tên nhà xuất bản
                b.nbxYear = reader.GetString(8); // Năm xuất bản
                b.category = reader.GetString(5); // Thể loại
                if (!reader.IsDBNull(12)) // Kiểm tra nếu cột tồn kho không null
                {
                    b.ton_kho = reader.GetString(12); // Lấy giá trị tồn kho
                }
                else
                {
                    b.ton_kho = "0"; // Gán giá trị mặc định nếu tồn kho null
                }
            }
            reader.Close(); // Đóng reader
            return b; // Trả về đối tượng Book đã được cập nhật thông tin
        }
    }
}