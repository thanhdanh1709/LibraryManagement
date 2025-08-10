using DTO; 
using System;
using System.Collections.Generic; 
using System.Data; 
using System.Data.SqlClient; 
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL 
{
    public class BorrowCard_DAL : ConnectToSql
    {
        // Phương thức hiển thị danh sách phiếu mượn
        public List<BorrowCard> ShowBorrowCard()
        {
            List<BorrowCard> dsbc = new List<BorrowCard>(); // Danh sách lưu trữ phiếu mượn
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text; // Loại lệnh là câu lệnh SQL trực tiếp
            cmd.CommandText = "getMuonTra"; // Câu lệnh SQL hoặc stored procedure lấy danh sách phiếu mượn
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                string mant = reader.IsDBNull(0) ? string.Empty : reader.GetString(0); // Mã phiếu mượn
                string tendg = reader.IsDBNull(1) ? string.Empty : reader.GetString(1); // Tên độc giả
                string lop = reader.IsDBNull(2) ? string.Empty : reader.GetString(2); // Lớp
                string tennh = reader.IsDBNull(3) ? string.Empty : reader.GetString(3); // Số điện thoại
                string soluongStr = reader.IsDBNull(4) ? "0" : reader.GetString(4); // Số lượng (chuỗi)
                int soluong; // Số lượng (số nguyên)
                if (!int.TryParse(soluongStr, out soluong))
                {
                    soluong = 0; // Gán giá trị mặc định nếu không chuyển đổi được
                }

                BorrowCard bc = new BorrowCard(); // Tạo đối tượng BorrowCard
                bc.idcart = mant; // Gán mã phiếu mượn
                bc.nameReader = tendg; // Gán tên độc giả
                bc.classMate = lop; // Gán lớp
                bc.numberPhone = tennh; // Gán số điện thoại
                bc.amount = soluong; // Gán số lượng

                dsbc.Add(bc); // Thêm phiếu mượn vào danh sách
            }
            reader.Close(); // Đóng reader
            return dsbc; // Trả về danh sách phiếu mượn
        }

        // Phương thức lấy danh sách mã độc giả
        public List<Reader> AddIdReader()
        {
            List<Reader> readers = new List<Reader>(); // Danh sách lưu trữ độc giả
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "getDocGia"; // Stored procedure lấy danh sách độc giả
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                Reader reader1 = new Reader(); // Tạo đối tượng Reader
                reader1.ID = reader.GetString(0); // Lấy mã độc giả
                readers.Add(reader1); // Thêm độc giả vào danh sách
            }
            reader.Close(); // Đóng reader
            closeConnection(); // Đóng kết nối
            return readers; // Trả về danh sách độc giả
        }

        // Phương thức lấy danh sách mã nhân viên
        public List<Reader> AddIdStaff()
        {
            List<Reader> readers = new List<Reader>(); // Danh sách lưu trữ nhân viên
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "GetMaNV"; // Stored procedure lấy danh sách mã nhân viên
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                Reader reader1 = new Reader(); // Tạo đối tượng Reader
                reader1.ID = reader.GetString(0); // Lấy mã nhân viên
                readers.Add(reader1); // Thêm nhân viên vào danh sách
            }
            reader.Close(); // Đóng reader
            closeConnection(); // Đóng kết nối
            return readers; // Trả về danh sách nhân viên
        }

        // Phương thức lấy danh sách mã sách
        public List<Reader> AddIdBook()
        {
            List<Reader> readers = new List<Reader>(); // Danh sách lưu trữ sách
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "SP_GetAllMaSach"; // Stored procedure lấy danh sách mã sách
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                Reader reader1 = new Reader(); // Tạo đối tượng Reader
                reader1.ID = reader.GetString(0); // Lấy mã sách
                readers.Add(reader1); // Thêm sách vào danh sách
            }
            reader.Close(); // Đóng reader
            closeConnection(); // Đóng kết nối
            return readers; // Trả về danh sách sách
        }

        // Phương thức tạo mã ID tự động
        public string AutoID(string code, string tableName, string idColumn)
        {
            int count = 0; // Biến đếm số lần kiểm tra trùng lặp
            string nextID1 = ""; // Biến lưu trữ mã ID tiếp theo
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd0 = new SqlCommand("Select count(*) from " + tableName, sqlCon); // Đếm số bản ghi trong bảng
            int check = (int)cmd0.ExecuteScalar(); // Lấy số lượng bản ghi

            if (check > 0) // Nếu bảng có dữ liệu
            {
                SqlCommand cmd = new SqlCommand("SELECT TOP 1 " + idColumn + " FROM " + tableName + " ORDER BY " + idColumn + " DESC", sqlCon);
                // Lấy mã ID lớn nhất từ bảng
                string lastestID = (string)cmd.ExecuteScalar();
                int nextID = int.Parse(lastestID.Substring(2)) + 1; // Tăng giá trị số lên 1 (bỏ 2 ký tự đầu)
                nextID1 = code + nextID.ToString("000"); // Tạo mã mới với định dạng 3 chữ số

                do // Kiểm tra trùng lặp
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM " + tableName + " WHERE " + idColumn + " = @madg";
                    cmd.Parameters.Clear(); // Xóa tham số cũ
                    cmd.Parameters.AddWithValue("@madg", nextID1); // Thêm tham số mã ID
                    count = (int)cmd.ExecuteScalar(); // Đếm số bản ghi trùng

                    // Nếu mã đã được sử dụng, tăng giá trị số thứ tự lên và tạo mã mới
                    if (count > 0)
                    {
                        nextID++;
                        nextID1 = code + nextID.ToString("000");
                    }
                } while (count > 0); // Lặp lại cho đến khi tìm được mã duy nhất
            }
            else // Nếu bảng trống
            {
                int nextID = 1; // Bắt đầu từ 1
                nextID1 = code + nextID.ToString("000"); // Tạo mã mặc định
            }
            return nextID1; // Trả về mã ID tiếp theo
        }

        // Phương thức thêm phiếu mượn mới
        public bool AddBorrowCard(BorrowCard bc, string idCard)
        {
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            string nextID1 = ""; // Biến lưu trữ mã phiếu mượn tiếp theo

            SqlCommand cmd0 = new SqlCommand("CountMuonTra", sqlCon); // Đếm số phiếu mượn
            cmd0.CommandType = CommandType.StoredProcedure;
            int check = (int)cmd0.ExecuteScalar(); // Lấy số lượng phiếu mượn

            if (check == 0) // Nếu chưa có phiếu mượn nào
            {
                nextID1 = AutoID("MT", "MUON_TRA", "Ma_MT"); // Tạo mã mới
            }
            else // Nếu đã có phiếu mượn
            {
                SqlCommand cmd1 = new SqlCommand("getLatestMaMT", sqlCon); // Lấy mã phiếu mượn lớn nhất
                cmd1.CommandType = CommandType.StoredProcedure;
                string lastestID = (string)cmd1.ExecuteScalar();
                int nextID = int.Parse(lastestID.Substring(2)) + 1; // Tăng giá trị số lên 1
                nextID1 = "MT" + nextID.ToString("000"); // Tạo mã mới

                // Kiểm tra xem mã phiếu mượn tiếp theo đã được sử dụng chưa
                int count = 0;
                do
                {
                    SqlCommand cmdcheck = new SqlCommand("CountMuonTraByIdMT", sqlCon);
                    cmdcheck.CommandType = CommandType.StoredProcedure;
                    cmdcheck.Parameters.AddWithValue("@idmt", nextID1); // Tham số mã phiếu mượn
                    count = (int)cmdcheck.ExecuteScalar(); // Đếm số bản ghi trùng

                    if (count > 0) // Nếu mã đã được sử dụng
                    {
                        nextID++;
                        nextID1 = "MT" + nextID.ToString("000"); // Tạo mã mới
                    }
                } while (count > 0); // Lặp lại cho đến khi tìm được mã duy nhất
            }

            // Lấy thông tin độc giả theo mã độc giả
            string madg = bc.idReader;
            SqlCommand cmd2 = new SqlCommand();
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.CommandText = "GetDocGiaInfoById"; // Lấy thông tin độc giả
            cmd2.Parameters.AddWithValue("@madg", madg);
            cmd2.Connection = sqlCon;
            SqlDataReader reader = cmd2.ExecuteReader();
            while (reader.Read())
            {
                bc.nameReader = reader.GetString(0); // Tên độc giả
                bc.classMate = reader.GetString(1); // Lớp
                bc.numberPhone = reader.GetString(2); // Số điện thoại
            }
            reader.Close();

            // Lấy tên nhân viên theo mã nhân viên
            string idStaff = bc.idStaff;
            SqlCommand cmdibbook = new SqlCommand();
            cmdibbook.CommandType = CommandType.StoredProcedure;
            cmdibbook.CommandText = "GetTenNVById"; // Lấy tên nhân viên
            cmdibbook.Parameters.AddWithValue("@manv", idStaff);
            cmdibbook.Connection = sqlCon;
            SqlDataReader readeridbook = cmdibbook.ExecuteReader();
            while (readeridbook.Read())
            {
                bc.nameStaff = readeridbook.GetString(0); // Tên nhân viên
            }
            readeridbook.Close();

            SqlCommand cmdsl = new SqlCommand();
            cmdsl.CommandType = CommandType.StoredProcedure;
            cmdsl.CommandText = "SumSoluongByIdMT"; // Tính tổng số lượng theo mã phiếu mượn
            cmdsl.Parameters.AddWithValue("@mamt", idCard);
            cmdsl.Connection = sqlCon;
            int amount = (int)cmdsl.ExecuteScalar(); // Lấy tổng số lượng

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "UpdateMuonTra"; // Cập nhật thông tin phiếu mượn
            cmd.Parameters.AddWithValue("@mamt", idCard); // Mã phiếu mượn
            cmd.Parameters.AddWithValue("@madg", madg); // Mã độc giả
            cmd.Parameters.AddWithValue("@tendg", bc.nameReader); // Tên độc giả
            cmd.Parameters.AddWithValue("@lop", bc.classMate); // Lớp
            cmd.Parameters.AddWithValue("@sdt", bc.numberPhone); // Số điện thoại
            cmd.Parameters.AddWithValue("@manv", idStaff); // Mã nhân viên
            cmd.Parameters.AddWithValue("@tennv", bc.nameStaff); // Tên nhân viên
            cmd.Parameters.AddWithValue("@soluong", amount); // Số lượng
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq = cmd.ExecuteNonQuery(); // Thực thi lệnh

            if (kq > 0) // Nếu cập nhật thành công
            {
                return true;
            }
            else return false; // Nếu không thành công
        }

        // Phương thức lấy mã phiếu mượn
        public string IdCard()
        {
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "CountMuonTra"; // Đếm số phiếu mượn
            cmd.Connection = sqlCon;
            int check = (int)cmd.ExecuteScalar(); // Lấy số lượng phiếu mượn

            string lastestID = ""; // Mã phiếu mượn lớn nhất
            string nextID1 = ""; // Mã phiếu mượn tiếp theo

            SqlCommand cmd1 = new SqlCommand("GetLastMaMT", sqlCon); // Lấy mã phiếu mượn lớn nhất
            cmd1.CommandType = CommandType.StoredProcedure;
            lastestID = (string)cmd1.ExecuteScalar();
            int nextID = int.Parse(lastestID.Substring(2)) + 1; // Tăng giá trị số lên 1
            nextID1 = "MT" + nextID.ToString("000"); // Tạo mã mới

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

        // Phương thức cập nhật số lượng sách sau khi mượn
        public List<Book> updateAmountBook(string cardID)
        {
            List<Book> listbook = new List<Book>(); // Danh sách lưu trữ sách
            openConnection(); // Mở kết nối tới cơ sở dữ liệu
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "GetChiTietMuonTraByMaMT"; // Lấy chi tiết mượn trả theo mã phiếu
            cmd.Parameters.AddWithValue("@mamt", cardID); // Tham số mã phiếu mượn
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            cmd.ExecuteNonQuery(); // Thực thi (không cần thiết trước ExecuteReader)
            SqlDataReader reader = cmd.ExecuteReader(); // Đọc dữ liệu

            while (reader.Read()) // Duyệt qua từng bản ghi
            {
                Book book = new Book(); // Tạo đối tượng Book
                book.idbook = reader.GetString(0); // Mã sách
                book.amount = reader.GetInt32(6).ToString(); // Số lượng (chuyển thành chuỗi)
                listbook.Add(book); // Thêm sách vào danh sách
            }
            reader.Close(); // Đóng reader

            // Cập nhật số lượng sách trong cơ sở dữ liệu
            foreach (Book b in listbook)
            {
                SqlCommand cmd1 = new SqlCommand();
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.CommandText = "UpdateSachAfterMuon"; // Cập nhật sách sau khi mượn
                cmd1.Parameters.AddWithValue("@muon", int.Parse(b.amount.Trim())); // Số lượng mượn
                cmd1.Parameters.AddWithValue("@ms", b.idbook.Trim()); // Mã sách
                cmd1.Connection = sqlCon; // Gán kết nối cho lệnh
                cmd1.ExecuteNonQuery(); // Thực thi lệnh
            }

            return listbook; // Trả về danh sách sách
        }

        // Phương thức xóa phiếu mượn
        public bool DeleteBorrowCard(BorrowCard bc)
        {
            string id = bc.idcart.Trim(); // Mã phiếu mượn
            openConnection(); // Mở kết nối tới cơ sở dữ liệu

            SqlCommand cmd0 = new SqlCommand();
            cmd0.CommandType = CommandType.StoredProcedure;
            cmd0.CommandText = "DeleteChiTietMuonTraByMaMT"; // Xóa chi tiết mượn trả
            cmd0.Parameters.AddWithValue("@ma", id); // Tham số mã phiếu mượn
            cmd0.Connection = sqlCon; // Gán kết nối cho lệnh
            cmd0.ExecuteNonQuery(); // Thực thi lệnh

            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "DeleteMuonTra"; // Xóa phiếu mượn
            cmd.Parameters.AddWithValue("@ma", id); // Tham số mã phiếu mượn
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh
            int kq = cmd.ExecuteNonQuery(); // Thực thi lệnh và lấy số hàng ảnh hưởng

            if (kq > 0) // Nếu xóa thành công
            {
                return true;
            }
            else
            {
                return false; // Nếu không thành công
            }
        }

        // Phương thức xử lý chi tiết trả sách
        public bool detailPayDAL(List<BorrowCard> listBook, string idCard, BorrowCard bc)
        {
            try
            {
                openConnection(); // Mở kết nối tới cơ sở dữ liệu

                SqlCommand cmd0 = new SqlCommand();
                cmd0.CommandType = CommandType.StoredProcedure;
                cmd0.CommandText = "InsertMuonTra"; // Thêm phiếu mượn
                cmd0.Parameters.AddWithValue("@maMT", idCard); // Tham số mã phiếu mượn
                cmd0.Connection = sqlCon; // Gán kết nối cho lệnh
                cmd0.ExecuteNonQuery(); // Thực thi lệnh

                foreach (BorrowCard book in listBook) // Duyệt qua danh sách sách
                {
                    SqlCommand cmd1 = new SqlCommand();
                    cmd1.CommandType = CommandType.StoredProcedure;
                    cmd1.CommandText = "InsertChiTietMuonTra"; // Thêm chi tiết mượn trả
                    cmd1.Parameters.AddWithValue("@ms", book.idbook); // Mã sách
                    cmd1.Parameters.AddWithValue("@mmt", idCard); // Mã phiếu mượn
                    cmd1.Parameters.AddWithValue("@nm", bc.dateborrow); // Ngày mượn
                    cmd1.Parameters.AddWithValue("@nt", bc.dateReturn); // Ngày trả
                    cmd1.Parameters.AddWithValue("@tts", bc.bookstatus); // Tình trạng sách
                    cmd1.Parameters.AddWithValue("@dt", bc.DateLate); // Ngày trễ hạn
                    cmd1.Connection = sqlCon; // Gán kết nối cho lệnh
                    cmd1.ExecuteNonQuery(); // Thực thi lệnh

                    SqlCommand cmd2 = new SqlCommand();
                    cmd2.CommandType = CommandType.StoredProcedure;
                    cmd2.CommandText = "UPDATE_SoLuong_ChiTietMuonTra"; // Cập nhật số lượng chi tiết mượn trả
                    cmd2.Parameters.AddWithValue("@MaSach", book.idbook); // Mã sách
                    cmd2.Parameters.AddWithValue("@MaMT", idCard); // Mã phiếu mượn
                    cmd2.Parameters.AddWithValue("@SoLuong", book.amount); // Số lượng
                    cmd2.Connection = sqlCon; // Gán kết nối cho lệnh
                    cmd2.ExecuteNonQuery(); // Thực thi lệnh

                    SqlCommand cmd6 = new SqlCommand();
                    cmd6.CommandType = CommandType.StoredProcedure;
                    cmd6.CommandText = "UpdateSoLuongTonKho"; // Cập nhật tồn kho
                    cmd6.Parameters.AddWithValue("@SoLuong", book.amount); // Số lượng
                    cmd6.Parameters.AddWithValue("@MaSach", book.idbook); // Mã sách
                    cmd6.Connection = sqlCon; // Gán kết nối cho lệnh
                    cmd6.ExecuteNonQuery(); // Thực thi lệnh

                    SqlCommand cmd7 = new SqlCommand();
                    cmd7.CommandType = CommandType.StoredProcedure;
                    cmd7.CommandText = "Update_DaMuon"; // Cập nhật số lượng đã mượn
                    cmd7.Parameters.AddWithValue("@sluong", book.amount); // Số lượng
                    cmd7.Parameters.AddWithValue("@MaSach", book.idbook); // Mã sách
                    cmd7.Connection = sqlCon; // Gán kết nối cho lệnh
                    cmd7.ExecuteNonQuery(); // Thực thi lệnh
                }
                closeConnection(); // Đóng kết nối sau khi hoàn thành
                return true; // Trả về true nếu thành công
            }
            catch (Exception ex)
            {
                closeConnection(); // Đóng kết nối nếu có lỗi
               // MessageBox.Show($"Lỗi khi xử lý chi tiết trả sách: {ex.Message}");
                return false; // Trả về false nếu có lỗi
            }
        }

        // Phương thức thêm phiếu trả
        public bool AddReturnCard(BorrowCard bc)
        {
            try
            {
                openConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_AddReturnCard1";
                cmd.Parameters.AddWithValue("@IDCard", bc.idcart);
                cmd.Parameters.AddWithValue("@IDReader", bc.idReader);
                cmd.Parameters.AddWithValue("@IDStaff", bc.idStaff);
                cmd.Parameters.AddWithValue("@DateReturn", bc.dateReturn);
                cmd.Parameters.AddWithValue("@BookStatus", bc.bookstatus ?? string.Empty);
                cmd.Connection = sqlCon;
                int kq = cmd.ExecuteNonQuery();
                closeConnection(); // Đóng kết nối sau khi thực thi
                return kq > 0;
            }
            catch (Exception ex)
            {
                closeConnection(); // Đóng kết nối nếu có lỗi
                //MessageBox.Show($"Lỗi khi thêm phiếu trả: {ex.Message}");
                return false;
            }
        }

        // Phương thức xóa phiếu trả
        public bool DeLeteReturnCard(string idCard)
        {
            try
            {
                openConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_DeleteReturnCard1";
                cmd.Parameters.AddWithValue("@IDCard", idCard);
                cmd.Connection = sqlCon;
                int kq = cmd.ExecuteNonQuery();
                closeConnection(); // Đóng kết nối sau khi thực thi
                return kq > 0;
            }
            catch (Exception ex)
            {
                closeConnection(); // Đóng kết nối nếu có lỗi
                //MessageBox.Show($"Lỗi khi xóa phiếu trả: {ex.Message}");
                return false;
            }
        }

        // Phương thức cập nhật trạng thái sách sau khi trả
        public void UpdateBookStatus(string idCard)
        {
            try
            {
                openConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_GetBooksInBorrowCard";
                cmd.Parameters.AddWithValue("@IDCard", idCard);
                cmd.Connection = sqlCon;
                SqlDataReader reader = cmd.ExecuteReader();

                List<string> bookIDs = new List<string>();
                while (reader.Read())
                {
                    bookIDs.Add(reader.IsDBNull(0) ? string.Empty : reader.GetString(0));
                }
                reader.Close();

                foreach (string bookID in bookIDs)
                {
                    SqlCommand cmdUpdate = new SqlCommand();
                    cmdUpdate.CommandType = CommandType.StoredProcedure;
                    cmdUpdate.CommandText = "sp_UpdateBookQuantity";
                    cmdUpdate.Parameters.AddWithValue("@BookID", bookID);
                    cmdUpdate.Connection = sqlCon;
                    cmdUpdate.ExecuteNonQuery();
                }

                SqlCommand cmdDelete = new SqlCommand();
                cmdDelete.CommandType = CommandType.StoredProcedure;
                cmdDelete.CommandText = "sp_DeleteBorrowDetails";
                cmdDelete.Parameters.AddWithValue("@IDCard", idCard);
                cmdDelete.Connection = sqlCon;
                cmdDelete.ExecuteNonQuery();

                closeConnection(); // Đóng kết nối sau khi hoàn thành
            }
            catch (Exception ex)
            {
                closeConnection(); // Đóng kết nối nếu có lỗi
            }
        }
        // Phương thức lấy danh sách sách đã mượn theo mã phiếu
        public List<Book> GetBorrowedBooks(string idCard)
        {
            List<Book> books = new List<Book>();
            string query = "SELECT MaSach, MaMT, Ngay_Muon, Ngay_Tra FROM CHI_TIET_MUON_TRA WHERE MaMT = @idCard";

            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-9FDV4GV;Initial Catalog=qlThuVien;User ID=sa;Password=123456"))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idCard", idCard);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Book book = new Book();
                    book.idbook = reader["MaSach"].ToString();

                    // Lấy trực tiếp string từ database (vì là char(10))
                    book.dateBorrow = reader["Ngay_Muon"] != DBNull.Value ?
                        reader["Ngay_Muon"].ToString().Trim() : null;
                    book.dateReturn = reader["Ngay_Tra"] != DBNull.Value ?
                        reader["Ngay_Tra"].ToString().Trim() : null;

                    books.Add(book);
                }
                conn.Close();
            }
            return books;
        }

        }
}