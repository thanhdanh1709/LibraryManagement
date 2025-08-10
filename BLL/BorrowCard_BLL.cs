using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BorrowCard_BLL
    {
        BorrowCard_DAL bcDAL = new BorrowCard_DAL();
        public List<BorrowCard> ShowBorrowCard()
        {
            return bcDAL.ShowBorrowCard();
        }
        public bool AddBorrowCard(BorrowCard bc, string idCard)
        {
            return bcDAL.AddBorrowCard(bc, idCard);
        }

        // Lấy mã khách hàng vào ccb
        public List<Reader> AddIDReader()
        {
            return bcDAL.AddIdReader();
        }

        // Lấy mã nhân viên vào ccb
        public List<Reader> AddIDStaff()
        {
            return bcDAL.AddIdStaff();
        }

        // Lấy mã sách vào ccb
        public List<Reader> AddIDBook()
        {
            return bcDAL.AddIdBook();
        }

        // Lấy mã phiếu
        public string GetIDCard()
        {
            return bcDAL.IdCard();
        }

        // Sửa phiếu mượn trả
        //public bool UpdateBorrowcard(BorrowCard bc)
        //{
        //    return bcDAL.FixBorrowcard(bc);
        //}



        // Xóa 
        public bool DeLeteBorrowCard(BorrowCard bc)
        {
            return bcDAL.DeleteBorrowCard(bc);
        }

        public bool detailPayBLL(List<BorrowCard> book, string idCard, BorrowCard bc)
        {
            return bcDAL.detailPayDAL(book, idCard, bc);
        }

        public List<Book> updateAmountBookBLL(string idCard)
        {
            return bcDAL.updateAmountBook(idCard);
        }
        // Phương thức thêm phiếu trả
        public bool AddReturnCard(BorrowCard bc)
        {
            // Kiểm tra các trường bắt buộc
            if (string.IsNullOrEmpty(bc.idcart) || string.IsNullOrEmpty(bc.idReader) ||
                string.IsNullOrEmpty(bc.idStaff) || string.IsNullOrEmpty(bc.dateReturn) ||
                string.IsNullOrEmpty(bc.bookstatus))
            {
                return false; // Trả về false nếu có trường nào rỗng
            }
            // Gọi phương thức từ DAL để thêm phiếu trả
            return bcDAL.AddReturnCard(bc);
        }

        // Phương thức xóa phiếu trả
        public bool DeLeteReturnCard(string idCard)
        {
            // Kiểm tra mã phiếu trả
            if (string.IsNullOrEmpty(idCard))
            {
                return false; // Trả về false nếu mã phiếu rỗng
            }
            // Gọi phương thức từ DAL để xóa phiếu trả
            return bcDAL.DeLeteReturnCard(idCard);
        }

        // Phương thức cập nhật trạng thái sách sau khi trả
        public void UpdateBookStatus(string idCard)
        {
            // Kiểm tra mã phiếu mượn
            if (string.IsNullOrEmpty(idCard))
            {
                return; // Thoát nếu mã phiếu rỗng
            }
            // Gọi phương thức từ DAL để cập nhật trạng thái sách
            bcDAL.UpdateBookStatus(idCard);
        }
        // Lấy danh sách sách đã mượn theo mã phiếu
        private BorrowCard_DAL dal = new BorrowCard_DAL();

        public List<Book> GetBorrowedBooks(string idCard)
        {
            try
            {
                // Gọi phương thức từ DAL
                List<Book> borrowedBooks = dal.GetBorrowedBooks(idCard);
                return borrowedBooks;
            }
            catch (Exception ex)
            {
                // Xử lý lỗi (có thể log hoặc ném lại tùy ý)
                throw new Exception("Lỗi khi lấy danh sách sách đã mượn: " + ex.Message);
            }
        }

    }
}
