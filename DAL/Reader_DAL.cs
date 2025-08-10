using DTO;
using System; 
using System.Collections.Generic; 
using System.Data; 
using System.Data.SqlClient; 
using System.Linq; 
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks; 

namespace DAL 
{
    public class Reader_DAL : ConnectToSql
    {
        // Phương thức hiển thị danh sách tất cả độc giả
        public List<Reader> ShowListReader()
        {
            List<Reader> ds = new List<Reader>(); // Danh sách lưu trữ độc giả
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "Select_DocGia"; // Stored procedure lấy danh sách độc giả
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                string ma = reader.GetString(0); // Mã độc giả
                string ten = reader.GetString(1); // Tên độc giả
                string lop = reader.GetString(2); // Lớp
                string sdt = reader.GetString(3); // Số điện thoại
                string tentk; // Tên tài khoản
                if (!reader.IsDBNull(4)) // Kiểm tra nếu cột tên tài khoản không null
                {
                    tentk = reader.GetString(4); // Lấy giá trị tên tài khoản
                }
                else
                {
                    tentk = ""; // Gán giá trị mặc định nếu null
                }

                Reader rd = new Reader(); // Tạo đối tượng Reader
                rd.ID = ma; // Gán mã độc giả
                rd.name = ten; // Gán tên độc giả
                rd.classMate = lop; // Gán lớp
                rd.phoneNumber = sdt; // Gán số điện thoại
                rd.nameAcc = tentk; // Gán tên tài khoản
                ds.Add(rd); // Thêm độc giả vào danh sách
            }
            reader.Close(); // Đóng reader
            return ds; // Trả về danh sách độc giả
        }

        // Phương thức thêm độc giả mới
        public bool AddReader(Reader reader)
        {
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd1 = new SqlCommand("GetMaxMaDG", sqlCon); // Lấy mã độc giả lớn nhất
            cmd1.CommandType = CommandType.StoredProcedure;
            string lastestID = (string)cmd1.ExecuteScalar(); // Lấy mã lớn nhất

            // Tạo mã độc giả tiếp theo
            int nextID = int.Parse(lastestID.Substring(2)) + 1; // Tăng giá trị số lên 1 (bỏ 2 ký tự đầu "KH")
            string nextID1 = "KH" + nextID.ToString("000"); // Tạo mã mới với định dạng 3 chữ số

            // Kiểm tra xem mã độc giả tiếp theo đã được sử dụng chưa
            int count = 0;
            do
            {
                SqlCommand cmd2 = new SqlCommand("Check_DocGia_Exist", sqlCon);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@madg", nextID1); // Tham số mã độc giả
                count = (int)cmd2.ExecuteScalar(); // Đếm số bản ghi trùng

                if (count > 0) // Nếu mã đã được sử dụng
                {
                    nextID++;
                    nextID1 = "KH" + nextID.ToString("000"); // Tạo mã mới
                }
            } while (count > 0); // Lặp lại cho đến khi tìm được mã duy nhất

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Insert_DocGia"; // Stored procedure thêm độc giả
            cmd.Parameters.AddWithValue("@madg", nextID1); // Tham số mã độc giả
            SqlParameter parName = new SqlParameter("@tendg", SqlDbType.NVarChar); // Tham số tên độc giả
            parName.Value = reader.name; // Gán giá trị tên
            cmd.Parameters.Add(parName);
            SqlParameter parClass = new SqlParameter("@lop", SqlDbType.Char); // Tham số lớp
            parClass.Value = reader.classMate; // Gán giá trị lớp
            cmd.Parameters.Add(parClass);
            SqlParameter parSDT = new SqlParameter("@sdt", SqlDbType.Char); // Tham số số điện thoại
            parSDT.Value = reader.phoneNumber; // Gán giá trị số điện thoại
            cmd.Parameters.Add(parSDT);
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            int kt = cmd.ExecuteNonQuery(); // Thực thi lệnh và lấy số hàng ảnh hưởng

            if (kt > 0) // Nếu thêm thành công
            {
                return true;
            }
            else
            {
                return false; // Nếu không thành công
            }
        }

        // Phương thức sửa thông tin độc giả
        public bool FixReader(Reader rd)
        {
            string id = rd.ID.Trim(); // Mã độc giả
            string name = rd.name.Trim(); // Tên độc giả
            string lop = rd.classMate.Trim(); // Lớp
            string sdt = rd.phoneNumber.Trim(); // Số điện thoại
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Update_DocGia"; // Stored procedure cập nhật thông tin độc giả
            cmd.Parameters.AddWithValue("@ma", id); // Tham số mã độc giả
            cmd.Parameters.AddWithValue("@ten", name); // Tham số tên
            cmd.Parameters.AddWithValue("@lop", lop); // Tham số lớp
            cmd.Parameters.AddWithValue("@sdt", sdt); // Tham số số điện thoại
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            int k = cmd.ExecuteNonQuery(); // Thực thi lệnh và lấy số hàng ảnh hưởng

            if (k > 0) // Nếu cập nhật thành công
            {
                return true;
            }
            else
            {
                return false; // Nếu không thành công
            }
        }

        // Phương thức xóa độc giả
        public bool DeleteReader(Reader rd)
        {
            string id = rd.ID.Trim(); // Mã độc giả
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd2 = new SqlCommand();
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.CommandText = "Delete_TaiKhoan"; // Xóa tài khoản liên quan
            cmd2.Parameters.AddWithValue("@ma", id); // Tham số mã độc giả
            cmd2.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq2 = cmd2.ExecuteNonQuery(); // Thực thi lệnh

            SqlCommand cmd0 = new SqlCommand();
            cmd0.CommandType = CommandType.StoredProcedure;
            cmd0.CommandText = "Delete_ChiTietMuonTra_By_MaDG"; // Xóa chi tiết mượn trả
            cmd0.Parameters.AddWithValue("@ma", id); // Tham số mã độc giả
            cmd0.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq0 = cmd0.ExecuteNonQuery(); // Thực thi lệnh

            SqlCommand cmd1 = new SqlCommand();
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandText = "Delete_MuonTra_By_MaDG"; // Xóa phiếu mượn
            cmd1.Parameters.AddWithValue("@ma", id); // Tham số mã độc giả
            cmd1.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq1 = cmd1.ExecuteNonQuery(); // Thực thi lệnh

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Delete_DocGia"; // Xóa độc giả
            cmd.Parameters.AddWithValue("@ma", id); // Tham số mã độc giả
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq = cmd.ExecuteNonQuery(); // Thực thi lệnh

            if (kq2 > 0 && kq1 > 0 && kq > 0) // Nếu tất cả các lệnh thực thi thành công
            {
                return true;
            }
            return false; // Nếu không thành công
        }

        // Phương thức tìm kiếm độc giả
        public List<Reader> SearchReader(string search)
        {
            List<Reader> listReader = new List<Reader>(); // Danh sách lưu trữ độc giả
            Reader rd = new Reader(); // Đối tượng Reader tạm thời
            string tmp = search.Trim(); // Chuỗi tìm kiếm được cắt khoảng trắng
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Search_DOC_GIA"; // Stored procedure tìm kiếm độc giả
            cmd.Parameters.AddWithValue("@ma", tmp); // Tham số tìm kiếm
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                rd.ID = reader.GetString(0); // Mã độc giả
                rd.name = reader.GetString(1); // Tên độc giả
                rd.classMate = reader.GetString(2); // Lớp
                rd.phoneNumber = reader.GetString(3); // Số điện thoại
                listReader.Add(rd); // Thêm độc giả vào danh sách
            }
            reader.Close(); // Đóng reader
            return listReader; // Trả về danh sách độc giả
        }

        // Phương thức lấy mã độc giả tự động
        public string GetIdReader()
        {
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd1 = new SqlCommand("getFirstMaDG", sqlCon); // Lấy mã độc giả đầu tiên
            cmd1.CommandType = CommandType.StoredProcedure;
            string lastestID = (string)cmd1.ExecuteScalar(); // Lấy mã

            // Tạo mã độc giả tiếp theo
            int nextID = int.Parse(lastestID.Substring(2)) + 1; // Tăng giá trị số lên 1 (bỏ 2 ký tự đầu "KH")
            string nextID1 = "KH" + nextID.ToString("000"); // Tạo mã mới với định dạng 3 chữ số

            // Kiểm tra xem mã độc giả tiếp theo đã được sử dụng chưa
            int count = 0;
            do
            {
                SqlCommand cmd2 = new SqlCommand("count_DocGia", sqlCon);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@madg", nextID1); // Tham số mã độc giả
                count = (int)cmd2.ExecuteScalar(); // Đếm số bản ghi trùng

                if (count > 0) // Nếu mã đã được sử dụng
                {
                    nextID++;
                    nextID1 = "KH" + nextID.ToString("000"); // Tạo mã mới
                }
            } while (count > 0); // Lặp lại cho đến khi tìm được mã duy nhất

            return nextID1; // Trả về mã độc giả
        }
    }
}