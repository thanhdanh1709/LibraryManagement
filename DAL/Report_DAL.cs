using System; 
using System.Collections.Generic; 
using System.Data.SqlClient; 
using System.Data; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using DTO;

namespace DAL 
{
    public class Report_DAL : ConnectToSql
    {
        // Phương thức hiển thị danh sách sách đang được mượn
        public List<BorrowCard> ShowBorrowCard()
        {
            List<BorrowCard> dsbc = new List<BorrowCard>(); // Danh sách lưu trữ phiếu mượn
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            string query = "Get_Sach_ChiTietMuonTra"; // Stored procedure lấy thông tin sách đang mượn
            cmd.CommandText = query;
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                string maMT = reader.GetString(14); // Mã phiếu mượn
                string tensach = reader.GetString(1); // Tên sách
                string masach = reader.GetString(0); // Mã sách
                string tentl = reader.GetString(5); // Tên thể loại
                string ngaymuon = reader.GetString(15); // Ngày mượn
                string ngaytra = reader.GetString(16); // Ngày trả
                string tinhtrang; // Tình trạng sách
                if (!reader.IsDBNull(6)) // Kiểm tra nếu cột tình trạng không null
                {
                    tinhtrang = reader.GetString(17); // Lấy giá trị tình trạng
                }
                else
                {
                    tinhtrang = ""; // Gán giá trị mặc định nếu null
                }

                BorrowCard bc = new BorrowCard(); // Tạo đối tượng BorrowCard
                bc.idcart = maMT; // Gán mã phiếu mượn
                bc.namebook = tensach; // Gán tên sách
                bc.idbook = masach; // Gán mã sách
                bc.category = tentl; // Gán thể loại
                bc.dateborrow = ngaymuon; // Gán ngày mượn
                bc.dateReturn = ngaytra; // Gán ngày trả
                bc.bookstatus = tinhtrang; // Gán tình trạng sách
                dsbc.Add(bc); // Thêm phiếu mượn vào danh sách
            }
            reader.Close(); // Đóng reader
            return dsbc; // Trả về danh sách phiếu mượn
        }

        // Phương thức hiển thị danh sách sách trễ hạn
        public List<BorrowCard> ShowBookLate()
        {
            List<BorrowCard> dsbc = new List<BorrowCard>(); // Danh sách lưu trữ phiếu mượn
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "GetMuonTraDetails2"; // Stored procedure lấy thông tin sách trễ hạn
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read())
            {
                string maMT = reader.GetString(0); // Mã phiếu mượn
                string tensach = reader.GetString(1); // Tên sách
                string masach = reader.GetString(2); // Mã sách
                string tentl = reader.GetString(3); // Tên thể loại
                string ngaymuon = reader.GetString(4);
                string ngaytra = reader.GetString(5);

                string tinhtrang = "";
                if (!reader.IsDBNull(6))
                {
                    tinhtrang = reader.GetString(6);             // Tình trạng sách
                }

                int songaytrehen = 0;
                if (!reader.IsDBNull(7))
                {
                    songaytrehen = reader.GetInt32(7);           // Số ngày trễ hạn
                }


                BorrowCard bc = new BorrowCard();
                bc.idcart = maMT;
                bc.namebook = tensach;
                bc.idbook = masach;
                bc.category = tentl;
                bc.dateborrow = ngaymuon;
                bc.dateReturn = ngaytra;
                bc.bookstatus = tinhtrang;
                bc.DateLate = songaytrehen;
                int check = (int)bc.DateLate;
                if (check < 0)
                {
                    dsbc.Add(bc);
                }
            }
            reader.Close();
            return dsbc;
        }

        // Phương thức hiển thị danh sách sách đã trả
        public List<BorrowCard> ShowBookReturned()
        {
            List<BorrowCard> dsbc = new List<BorrowCard>(); // Danh sách lưu trữ phiếu mượn
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            string query = "usp_LayThongTinSachDaTra2"; // Stored procedure lấy thông tin sách đã trả
            cmd.CommandText = query;
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh

            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Đọc tất cả các bản ghi
            {
                string maMT = reader.GetString(reader.GetOrdinal("Ma_MT")); // Mã mượn trả gốc
                string masach = reader.GetString(reader.GetOrdinal("MaSach")); // Mã sách
                string ngaymuon = reader.GetString(reader.GetOrdinal("Ngay_Muon")); // Ngày mượn
                string ngaytra = reader.GetString(reader.GetOrdinal("Ngay_Tra_Thuc_Te")); // Ngày trả thực tế
                string tinhtrang = reader.IsDBNull(reader.GetOrdinal("Tinh_Trang_Sach")) ? "" : reader.GetString(reader.GetOrdinal("Tinh_Trang_Sach")); // Tình trạng sách

                BorrowCard bc = new BorrowCard(); // Tạo đối tượng BorrowCard
               bc.idcart = maMT; // G Każdy mã phiếu mượn
                bc.namebook = masach; // Tạm dùng mã sách làm tên sách (nếu có cột tên sách thì thay thế)
                bc.idbook = masach; // Gán mã sách
                bc.category = ""; // Không có thông tin thể loại, để trống
                bc.dateborrow = ngaymuon; // Gán ngày mượn
                bc.dateReturn = ngaytra; // Gán ngày trả
                bc.bookstatus = tinhtrang; // Gán tình trạng sách
                dsbc.Add(bc); // Thêm phiếu mượn vào danh sách
            }

            reader.Close(); // Đóng reader
            return dsbc; // Trả về danh sách sách đã trả
        }

        // Phương thức lấy thông tin tài khoản
        public List<Accounts> GetInfoAcc()
        {
            List<Accounts> ds = new List<Accounts>(); // Danh sách lưu trữ tài khoản
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "GetAllTaiKhoan"; // Stored procedure lấy tất cả tài khoản
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                Accounts acc = new Accounts(); // Tạo đối tượng Accounts
                string nameAcc = reader.GetString(0); // Tên tài khoản
                string pass = reader.GetString(1); // Mật khẩu

                acc.Ten_TK = nameAcc; // Gán tên tài khoản
                acc.password = pass; // Gán mật khẩu
                ds.Add(acc); // Thêm tài khoản vào danh sách
            }
            reader.Close(); // Đóng reader
            return ds; // Trả về danh sách tài khoản
        }
    }
}