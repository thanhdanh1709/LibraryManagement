using System; // Thư viện cơ bản của .NET
using System.Collections.Generic; // Thư viện hỗ trợ danh sách
using System.Linq; // Thư viện hỗ trợ truy vấn LINQ
using System.Text; // Thư viện hỗ trợ xử lý chuỗi
using System.Threading.Tasks; // Thư viện hỗ trợ lập trình bất đồng bộ
using System.Data; // Thư viện hỗ trợ làm việc với dữ liệu
using System.Data.SqlClient; // Thư viện để làm việc với SQL Server

namespace DAL // Namespace DAL (Data Access Layer) chứa các lớp xử lý truy cập dữ liệu
{
    // Định nghĩa lớp ConnectToSql để quản lý kết nối tới cơ sở dữ liệu SQL Server
    public class ConnectToSql
    {
        // Chuỗi kết nối tới cơ sở dữ liệu SQL Server
        // Data Source: tên máy chủ (DESKTOP-9FDV4GV)
        // Initial Catalog: tên cơ sở dữ liệu (qlThuVien)
        // User ID và Password: thông tin đăng nhập (sa/123456)
        string strCon = @"Data Source=DESKTOP-9FDV4GV;Initial Catalog=qlThuVien;User ID=sa;Password=123456";

        // Biến SqlConnection để quản lý kết nối tới cơ sở dữ liệu
        // Được khai báo public để các lớp khác có thể truy cập
        public SqlConnection sqlCon = null;

        // Phương thức mở kết nối tới cơ sở dữ liệu
        public void openConnection()
        {
            // Kiểm tra nếu đối tượng sqlCon chưa được khởi tạo
            if (sqlCon == null)
            {
                sqlCon = new SqlConnection(strCon); // Khởi tạo kết nối với chuỗi kết nối
            }

            // Kiểm tra trạng thái kết nối, nếu đang đóng thì mở kết nối
            if (sqlCon.State == ConnectionState.Closed)
            {
                sqlCon.Open(); // Mở kết nối
            }
        }

        // Phương thức đóng kết nối tới cơ sở dữ liệu
        public void closeConnection()
        {
            // Kiểm tra nếu đối tượng sqlCon đã được khởi tạo và đang mở
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
            {
                sqlCon.Close(); // Đóng kết nối
            }
        }
    }
}