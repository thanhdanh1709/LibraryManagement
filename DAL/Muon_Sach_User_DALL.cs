using DTO; 
using System; 
using System.Collections.Generic; 
using System.Data; 
using System.Data.SqlClient;
using System.Linq; 
using System.Text; 
using System.Threading.Tasks;

namespace DAL 
{
    public class Muon_Sach_User_DALL : ConnectToSql
    {
        // Phương thức lấy thông tin độc giả theo tên tài khoản
        public Reader GetInfoReader(string madocgia)
        {
            Reader rd = null; // Khởi tạo đối tượng Reader ban đầu là null
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "GetDocGiaByTenTK"; // Stored procedure lấy thông tin độc giả theo tên tài khoản
            cmd.Parameters.AddWithValue("@tentk", madocgia); // Tham số tên tài khoản
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            if (reader.Read()) // Nếu có dữ liệu trả về
            {
                rd = new Reader(); // Khởi tạo đối tượng Reader
                rd.ID = reader.GetString(reader.GetOrdinal("Ma_DG")); // Mã độc giả
                rd.name = reader.GetString(reader.GetOrdinal("Ten_DG")); // Tên độc giả
                rd.classMate = reader.GetString(reader.GetOrdinal("Lop")); // Lớp
                rd.phoneNumber = reader.GetString(reader.GetOrdinal("So_DT")); // Số điện thoại
            }
            reader.Close(); // Đóng reader
            return rd; // Trả về đối tượng Reader (hoặc null nếu không tìm thấy)
        }

        // Phương thức lấy thông tin sách theo mã sách
        public Book GetInfoBook(string idbook)
        {
            Book b = null; // Khởi tạo đối tượng Book ban đầu là null
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "GetBookInfo"; // Stored procedure lấy thông tin sách
            cmd.Parameters.AddWithValue("@masach", idbook); // Tham số mã sách
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            if (reader.Read()) // Nếu có dữ liệu trả về
            {
                b = new Book(); // Khởi tạo đối tượng Book
                b.namebook = reader.GetString(reader.GetOrdinal("TenSach")); // Tên sách
                b.category = reader.GetString(reader.GetOrdinal("Ten_TL")); // Thể loại
            }
            return b; // Trả về đối tượng Book (hoặc null nếu không tìm thấy)
        }

        // Phương thức tạo mã phiếu mượn tự động
        public string IdCard()
        {
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd1 = new SqlCommand("getLatestMaMT", sqlCon); // Lấy mã phiếu mượn lớn nhất
            cmd1.CommandType = CommandType.StoredProcedure;
            string lastestID = (string)cmd1.ExecuteScalar(); // Lấy mã lớn nhất
            int nextID = int.Parse(lastestID.Substring(2)) + 1; // Tăng giá trị số lên 1 (bỏ 2 ký tự đầu "MT")
            string nextID1 = "MT" + nextID.ToString("000"); // Tạo mã mới với định dạng 3 chữ số

            // Kiểm tra xem mã phiếu mượn tiếp theo đã được sử dụng chưa
            int count = 0;
            do
            {
                SqlCommand cmd2 = new SqlCommand("CountMuonTraByIdMT", sqlCon);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@idmt", nextID1); // Tham số mã phiếu mượn
                count = (int)cmd2.ExecuteScalar(); // Đếm số bản ghi trùng

                if (count > 0) // Nếu mã đã được sử dụng
                {
                    nextID++;
                    nextID1 = "MT" + nextID.ToString("000"); // Tạo mã mới
                }
            } while (count > 0); // Lặp lại cho đến khi tìm được mã duy nhất

            return ("Mã phiếu: " + nextID1); // Trả về mã phiếu mượn
        }

        // Phương thức thêm phiếu mượn mới
        public bool AddBorrowCard(BorrowCard bc)
        {
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd1 = new SqlCommand("GetLastMaMT", sqlCon); // Lấy mã phiếu mượn lớn nhất
            string lastestID = (string)cmd1.ExecuteScalar();
            int nextID = int.Parse(lastestID.Substring(2)) + 1; // Tăng giá trị số lên 1
            string nextID1 = "MT" + nextID.ToString("000"); // Tạo mã mới

            // Kiểm tra xem mã phiếu mượn tiếp theo đã được sử dụng chưa
            int count = 0;
            do
            {
                SqlCommand cmd0 = new SqlCommand("CountMuonTraByIdMT", sqlCon);
                cmd0.CommandType = CommandType.StoredProcedure;
                cmd0.Parameters.AddWithValue("@idmt", nextID1); // Tham số mã phiếu mượn
                count = (int)cmd0.ExecuteScalar(); // Đếm số bản ghi trùng

                if (count > 0) // Nếu mã đã được sử dụng
                {
                    nextID++;
                    nextID1 = "MT" + nextID.ToString("000"); // Tạo mã mới
                }
            } while (count > 0); // Lặp lại cho đến khi tìm được mã duy nhất

            // Lấy thông tin độc giả theo mã độc giả
            string madg = bc.idReader;
            SqlCommand cmd2 = new SqlCommand();
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.CommandText = "GetDocGiaByID"; // Lấy thông tin độc giả
            cmd2.Parameters.AddWithValue("@madg", madg); // Tham số mã độc giả
            cmd2.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd2.ExecuteReader();
            while (reader.Read())
            {
                bc.nameReader = reader.GetString(0); // Tên độc giả
                bc.classMate = reader.GetString(1); // Lớp
                bc.numberPhone = reader.GetString(2); // Số điện thoại
            }
            reader.Close();

            // Lấy thông tin sách theo mã sách
            string idbook = bc.idbook;
            SqlCommand cmd3 = new SqlCommand();
            cmd3.CommandType = CommandType.StoredProcedure;
            cmd3.CommandText = "GetBookInfor"; // Lấy thông tin sách
            cmd3.Parameters.AddWithValue("@mas", idbook); // Tham số mã sách
            cmd3.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader readerInfoBook = cmd3.ExecuteReader();
            while (readerInfoBook.Read())
            {
                bc.namebook = readerInfoBook.GetString(0); // Tên sách
                bc.category = readerInfoBook.GetString(1); // Thể loại
                bc.bookstatus = readerInfoBook.GetString(2); // Tình trạng sách
            }
            readerInfoBook.Close();

            string returned = bc.returned; // Trạng thái trả sách (không sử dụng trong mã này)
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Insert_MuonTra"; // Thêm phiếu mượn
            cmd.Parameters.AddWithValue("@idmt", nextID1); // Mã phiếu mượn
            cmd.Parameters.AddWithValue("@madg", madg); // Mã độc giả
            cmd.Parameters.AddWithValue("@tendg", bc.nameReader); // Tên độc giả
            cmd.Parameters.AddWithValue("@lop", bc.classMate); // Lớp
            cmd.Parameters.AddWithValue("@sdt", bc.numberPhone); // Số điện thoại
            cmd.Parameters.AddWithValue("@manv", "NV002"); // Mã nhân viên (mặc định)
            cmd.Parameters.AddWithValue("@tennv", "Online"); // Tên nhân viên (mặc định)
            cmd.Parameters.AddWithValue("@soluong", 1); // Số lượng (mặc định là 1)
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq = cmd.ExecuteNonQuery(); // Thực thi lệnh và lấy số hàng ảnh hưởng

            SqlCommand cmd4 = new SqlCommand();
            cmd4.CommandType = CommandType.StoredProcedure;
            cmd4.CommandText = "Insert_ChiTietMuonTra"; // Thêm chi tiết mượn trả
            cmd4.Parameters.AddWithValue("@ms", idbook); // Mã sách
            cmd4.Parameters.AddWithValue("@mmt", nextID1); // Mã phiếu mượn
            cmd4.Parameters.AddWithValue("@ngaymuon", bc.dateborrow); // Ngày mượn
            cmd4.Parameters.AddWithValue("@ngaytra", bc.dateReturn); // Ngày trả
            cmd4.Parameters.AddWithValue("@tts", bc.bookstatus); // Tình trạng sách
            cmd4.Parameters.AddWithValue("@datra", "Chưa trả"); // Trạng thái trả (mặc định)
            cmd4.Parameters.AddWithValue("@sl", 1); // Số lượng (mặc định là 1)
            cmd4.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq1 = cmd4.ExecuteNonQuery(); // Thực thi lệnh và lấy số hàng ảnh hưởng

            if (kq > 0 && kq1 > 0) // Nếu cả hai lệnh thực thi thành công
            {
                return true;
            }
            return false; // Nếu không thành công
        }

        // Phương thức cập nhật số lượng sách đã mượn và tồn kho
        public bool updateAmount(string idBook)
        {
            SqlCommand cmd1 = new SqlCommand();
            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.CommandText = "Update_DaMuon_Sach"; // Cập nhật số lượng đã mượn
            cmd1.Parameters.AddWithValue("@MaSach", idBook); // Tham số mã sách
            cmd1.Connection = sqlCon; // Gán kết nối cho lệnh
            cmd1.ExecuteNonQuery(); // Thực thi lệnh

            SqlCommand cmd2 = new SqlCommand();
            cmd2.CommandType = CommandType.Text; // Sử dụng câu lệnh SQL trực tiếp
            cmd2.CommandText = "UPDATE Sach SET Ton_Kho = CAST(So_Luong AS INT) - CAST(Da_Muon AS INT)"; // Cập nhật tồn kho
            cmd2.Connection = sqlCon; // Gán kết nối cho lệnh
            int update = cmd2.ExecuteNonQuery(); // Thực thi lệnh và lấy số hàng ảnh hưởng

            return true; // Trả về true (cần kiểm tra logic trả về)
        }
    }
}