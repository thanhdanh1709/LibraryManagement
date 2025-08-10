using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO; // Namespace chứa lớp DTO (Data Transfer Object), ở đây là lớp Accounts
using System.Data;
using System.Data.SqlClient;
using System.Security.Principal;
using System.Collections;

namespace DAL // Namespace DAL (Data Access Layer) chứa các lớp xử lý truy cập dữ liệu
{
    // Định nghĩa lớp AccountDAL kế thừa từ ConnectToSql (giả sử ConnectToSql cung cấp kết nối SQL cơ bản)
    public class AccountDAL : ConnectToSql
    {
        // Phương thức kiểm tra tài khoản có tồn tại hay không
        public bool accountCheck(Accounts a)
        {
            // Lấy tên đăng nhập và mật khẩu từ đối tượng Accounts
            string name = a.nameUser;
            string pass = a.password;

            // Mở kết nối tới cơ sở dữ liệu
            openConnection();

            // Tạo đối tượng SqlCommand để gọi stored procedure
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "checkAccount"; // Tên stored procedure kiểm tra tài khoản
            cmd.Parameters.AddWithValue("@username", name); // Thêm tham số username
            cmd.Parameters.AddWithValue("@password", pass); // Thêm tham số password
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh

            // Thực thi stored procedure và lấy số lượng bản ghi khớp (dùng ExecuteScalar)
            int k = (int)cmd.ExecuteScalar();

            // Nếu có bản ghi khớp (k > 0), trả về true, ngược lại trả về false
            if (k > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Phương thức lấy họ tên người dùng dựa trên tên đăng nhập để hiển thị trên form Main
        public string getUserName(Accounts a)
        {
            // Lấy tên đăng nhập và mật khẩu từ đối tượng Accounts
            string name = a.nameUser;
            string pass = a.password;
            string fullname = null; // Biến lưu trữ họ tên

            // Mở kết nối tới cơ sở dữ liệu
            openConnection();

            // Tạo đối tượng SqlCommand để gọi stored procedure
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "getUserName"; // Tên stored procedure lấy họ tên
            cmd.Parameters.AddWithValue("@tendn", name); // Thêm tham số tên đăng nhập
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh

            // Thực thi stored procedure và đọc kết quả bằng SqlDataReader
            SqlDataReader reader = cmd.ExecuteReader();

            // Nếu có dữ liệu trả về
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    // Lấy giá trị cột thứ 5 (index 4) chứa họ tên
                    fullname = reader.GetString(4);
                }
            }
            else
            {
                // Nếu không có dữ liệu, trả về "exit"
                return "exit";
            }

            // Đóng reader (nên đóng trước khi trả về)
            reader.Close();

            // Trả về họ tên
            return fullname;
        }

        // Phương thức gọi getUserName để lấy họ tên
        public string getUser(Accounts a)
        {
            // Gọi phương thức getUserName để lấy họ tên
            string fullname = getUserName(a);
            return fullname;
        }

        // Phương thức tạo tài khoản trực tuyến
        public bool accountCreate(Accounts a)
        {
            // Lấy thông tin từ đối tượng Accounts
            string name = a.nameUser; // Tên đăng nhập
            string pass = a.password; // Mật khẩu
            int quyen = a.quyen; // Quyền truy cập
            string id = a.id; // Mã ID
            string fullname = a.fullName; // Họ tên
            string Class = a.Class; // Lớp
            string NumberPhone = a.numberPhone; // Số điện thoại
            string Ten_TK = name; // Tên tài khoản (giống tên đăng nhập)

            // Mở kết nối tới cơ sở dữ liệu
            openConnection();

            // Tạo đối tượng SqlCommand để gọi stored procedure
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "createAcount"; // Tên stored procedure tạo tài khoản
            cmd.Parameters.AddWithValue("@username", name); // Thêm tham số username
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh

            // Thực thi stored procedure và lấy số lượng bản ghi bị ảnh hưởng
            int k = (int)cmd.ExecuteScalar();

            // Nếu có bản ghi được thêm (k > 0), trả về true, ngược lại trả về false
            if (k > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Phương thức kiểm tra quyền truy cập của tài khoản
        public int CheckPermission(Accounts a)
        {
            // Mở kết nối tới cơ sở dữ liệu
            openConnection();

            int quyen = 0; // Biến lưu trữ quyền truy cập
            string tentk = a.nameUser; // Lấy tên đăng nhập

            // Tạo đối tượng SqlCommand để gọi stored procedure
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "checkPermission"; // Tên stored procedure kiểm tra quyền
            cmd.Parameters.AddWithValue("@tentk", tentk); // Thêm tham số tên tài khoản
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh

            // Thực thi stored procedure và đọc kết quả bằng SqlDataReader
            SqlDataReader reader = cmd.ExecuteReader();

            // Đọc dữ liệu trả về
            while (reader.Read())
            {
                // Lấy giá trị quyền truy cập từ cột đầu tiên (index 0)
                quyen = reader.GetInt32(0);
            }

            // Đóng reader
            reader.Close();

            // Trả về quyền truy cập
            return quyen;
        }

        // Phương thức kiểm tra khách hàng đã có tài khoản chưa
        public bool CheckUserAcc(Accounts a)
        {
            // Lấy thông tin từ đối tượng Accounts
            string name = a.nameUser; // Tên đăng nhập
            string pass = a.password; // Mật khẩu
            int quyen = a.quyen; // Quyền truy cập
            string id = a.id; // Mã ID
            string fullname = a.fullName; // Họ tên
            string Class = a.Class; // Lớp
            string NumberPhone = a.numberPhone; // Số điện thoại
            string Ten_TK = name; // Tên tài khoản (giống tên đăng nhập)

            // Mở kết nối tới cơ sở dữ liệu
            openConnection();

            // Tạo đối tượng SqlCommand để gọi stored procedure
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
            cmd.CommandText = "checkUserAccount"; // Tên stored procedure kiểm tra tài khoản
            cmd.Parameters.AddWithValue("@sodt", NumberPhone); // Thêm tham số số điện thoại
            cmd.Connection = sqlCon; // Gán kết nối cho lệnh

            // Thực thi stored procedure và lấy số lượng bản ghi khớp
            int k = (int)cmd.ExecuteScalar();

            // Nếu đã có tài khoản (k > 0), trả về true
            if (k > 0)
            {
                return true;
            }
            else
            {
                // Nếu chưa có tài khoản, tạo mã độc giả tự động

                // Tạo đối tượng SqlCommand để lấy mã độc giả cuối cùng
                SqlCommand cmd1 = new SqlCommand();
                cmd1.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
                cmd1.CommandText = "getFirstMaDG"; // Tên stored procedure lấy mã độc giả cuối cùng
                cmd1.Connection = sqlCon; // Gán kết nối cho lệnh

                // Lấy mã độc giả cuối cùng
                string lastestID = (string)cmd1.ExecuteScalar();

                // Tạo mã độc giả tiếp theo
                // Substring(2) lấy phần số từ vị trí thứ 3 (bỏ "KH"), ví dụ "KH001" -> "001"
                int nextID = int.Parse(lastestID.Substring(2)) + 1;
                // Định dạng mã mới: "KH" + số thứ tự (3 chữ số), ví dụ: "KH002"
                string nextID1 = "KH" + nextID.ToString("000");

                // Kiểm tra xem mã độc giả tiếp theo đã được sử dụng chưa
                int count = 0;
                do
                {
                    cmd1.Parameters.Clear(); // Xóa tham số trước đó
                    cmd1.CommandText = "count_DocGia"; // Tên stored procedure đếm số độc giả với mã cụ thể
                    cmd1.Parameters.AddWithValue("@madg", nextID1); // Thêm tham số mã độc giả
                    count = (int)cmd1.ExecuteScalar(); // Đếm số lượng bản ghi với mã này

                    // Nếu mã đã được sử dụng, tăng số thứ tự lên và tạo mã mới
                    if (count > 0)
                    {
                        nextID++;
                        nextID1 = "KH" + nextID.ToString("000");
                    }
                }
                while (count > 0); // Lặp lại cho đến khi tìm được mã chưa sử dụng

                // Thêm tài khoản vào bảng tài khoản
                SqlCommand cmd0 = new SqlCommand();
                cmd0.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
                cmd0.CommandText = "addAccount"; // Tên stored procedure thêm tài khoản
                cmd0.Parameters.AddWithValue("@tentk", name); // Thêm tham số tên tài khoản
                cmd0.Parameters.AddWithValue("@matkhau", pass); // Thêm tham số mật khẩu
                cmd0.Parameters.AddWithValue("@quyen", 1); // Quyền mặc định là 1
                cmd0.Connection = sqlCon; // Gán kết nối cho lệnh
                cmd0.ExecuteNonQuery(); // Thực thi lệnh

                // Thêm thông tin độc giả vào bảng độc giả
                SqlCommand cmd2 = new SqlCommand();
                cmd2.CommandType = CommandType.StoredProcedure; // Loại lệnh là Stored Procedure
                cmd2.CommandText = "addReader"; // Tên stored procedure thêm độc giả
                cmd2.Parameters.AddWithValue("@madg", nextID1); // Thêm tham số mã độc giả
                cmd2.Parameters.AddWithValue("@tendg", fullname); // Thêm tham số tên độc giả
                cmd2.Parameters.AddWithValue("@lop", Class); // Thêm tham số lớp
                cmd2.Parameters.AddWithValue("@sdt", NumberPhone); // Thêm tham số số điện thoại
                cmd2.Parameters.AddWithValue("@tendn", Ten_TK); // Thêm tham số tên đăng nhập
                cmd2.Connection = sqlCon; // Gán kết nối cho lệnh
                cmd2.ExecuteNonQuery(); // Thực thi lệnh

                // Trả về false vì tài khoản chưa tồn tại và đã được tạo mới
                return false;
            }
        }
    }
}