using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class PhieuTraForm : Form
    {
        BorrowCard_BLL bll = new BorrowCard_BLL();
        List<Book> borrowedBooks = new List<Book>();

        public PhieuTraForm()
        {
            InitializeComponent();
            SetupListView();
        }

        private void SetupListView()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.CheckBoxes = true;

            // Xóa các cột cũ nếu có
            listView1.Columns.Clear();

            // Thêm các cột theo đúng cấu trúc bảng CHI_TIET_MUON_TRA
            listView1.Columns.Add("Mã Sách", 100);
            listView1.Columns.Add("Mã MT", 80);
            listView1.Columns.Add("Ngày Mượn", 120);
            listView1.Columns.Add("Ngày Trả", 120);
            listView1.Columns.Add("Tình Trạng Sách", 150);
            listView1.Columns.Add("Số Lượng", 80);
            listView1.Columns.Add("Tiền Phạt", 100);
        }

        private void btnTraSach_Click(object sender, EventArgs e)
        {
            string idCard = txtMaPhieuMuon.Text.Trim();
            if (string.IsNullOrEmpty(idCard))
            {
                MessageBox.Show("Vui lòng nhập mã phiếu mượn.");
                return;
            }

            // Kiểm tra có sách nào được chọn không
            bool coSachDuocChon = false;
            foreach (ListViewItem item in listView1.Items)
            {
                if (item.Checked)
                {
                    coSachDuocChon = true;
                    break;
                }
            }

            if (!coSachDuocChon)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một cuốn sách để trả.");
                return;
            }

            try
            {
                double tongTienPhat = 0;
                int soSachTra = 0;

                // Tính tiền phạt cho các sách đã chọn
                foreach (ListViewItem item in listView1.Items)
                {
                    if (item.Checked)
                    {
                        soSachTra++;
                        string tienPhatText = item.SubItems[6].Text; // Cột tiền phạt
                        string soTien = tienPhatText.Replace(" VNĐ", "").Replace(",", "");
                        if (double.TryParse(soTien, out double tienPhat))
                        {
                            tongTienPhat += tienPhat;
                        }
                    }
                }

                // Xác nhận trả sách
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn trả {soSachTra} cuốn sách?\nTổng tiền phạt: {tongTienPhat:N0} VNĐ",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Cập nhật trạng thái sách và xóa phiếu trả (tuỳ yêu cầu)
                    bll.UpdateBookStatus(idCard);
                    // Xoá phiếu mượn nếu cần
                    bll.DeLeteBorrowCard(new BorrowCard { idcart = idCard });

                    lblTongTienPhat.Text = $"Tổng tiền phạt: {tongTienPhat:N0} VNĐ";
                    MessageBox.Show($"Trả sách thành công!\nSố sách đã trả: {soSachTra}\nTiền phạt: {tongTienPhat:N0} VNĐ");

                    // Làm mới danh sách
                    btnTimPhieu_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi trả sách: {ex.Message}");
            }
        }

        private void btnTimPhieu_Click(object sender, EventArgs e)
        {
            string idCard = txtMaPhieuMuon.Text.Trim();
            if (string.IsNullOrEmpty(idCard))
            {
                MessageBox.Show("Vui lòng nhập mã phiếu mượn.");
                return;
            }

            try
            {
                borrowedBooks = bll.GetBorrowedBooks(idCard);
                if (borrowedBooks.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sách đã mượn.");
                    listView1.Items.Clear();
                    lblTongTienPhat.Text = "Tổng tiền phạt: 0 VNĐ";
                    return;
                }

                HienThiDanhSachSach();
                TinhTongTienPhat();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        private void HienThiDanhSachSach()
        {
            listView1.Items.Clear();
            DateTime today = DateTime.Now;

            foreach (Book book in borrowedBooks)
            {
                ListViewItem item = new ListViewItem(book.idbook ?? "");
                item.SubItems.Add(book.idbook ?? "");

                // Xử lý Ngày Mượn
                DateTime ngayMuonDateTime = DateTime.MinValue;
                if (!string.IsNullOrEmpty(book.dateBorrow))
                {
                    if (TryParseDate(book.dateBorrow.Trim(), out ngayMuonDateTime))
                    {
                        item.SubItems.Add(ngayMuonDateTime.ToString("dd/MM/yyyy"));
                    }
                    else
                    {
                        item.SubItems.Add(book.dateBorrow);
                    }
                }
                else
                {
                    item.SubItems.Add("Chưa có");
                }

                // Xử lý Ngày Trả - SỬA LỖI CHÍNH TẠI ĐÂY
                DateTime ngayTraDateTime = DateTime.MinValue;
                string ngayTraDisplay = "Chưa có";
                bool ngayTraHopLe = false;

                if (!string.IsNullOrEmpty(book.dateReturn))
                {
                    // DEBUG: Kiểm tra dữ liệu thô
                    string debugInfo = $"Raw dateReturn: '{book.dateReturn}'\n" +
                                     $"Length: {book.dateReturn.Length}\n" +
                                     $"Trimmed: '{book.dateReturn.Trim()}'";
                    // MessageBox.Show(debugInfo, "Debug Date Info"); // Bỏ comment để debug

                    if (TryParseDate(book.dateReturn.Trim(), out ngayTraDateTime))
                    {
                        ngayTraDisplay = ngayTraDateTime.ToString("dd/MM/yyyy");
                        ngayTraHopLe = true;
                    }
                    else
                    {
                        ngayTraDisplay = book.dateReturn;
                        // MessageBox.Show($"Không parse được ngày: '{book.dateReturn}'", "Parse Error"); // Debug
                    }
                }

                item.SubItems.Add(ngayTraDisplay);

                // TÍNH TÌNH TRẠNG SÁCH VÀ TIỀN PHẠT - SỬA LỖI
                string tinhTrangSach = "Chưa xác định";
                double tienPhat = 0;

                if (ngayTraHopLe && ngayTraDateTime != DateTime.MinValue)
                {
                    int soNgayQuaHan = (today.Date - ngayTraDateTime.Date).Days;

                    // DEBUG: Kiểm tra tính toán
                    string debugTinhToan = $"Ngày trả: {ngayTraDateTime:dd/MM/yyyy}\n" +
                                         $"Hôm nay: {today:dd/MM/yyyy}\n" +
                                         $"Số ngày chênh lệch: {soNgayQuaHan}";
                    // MessageBox.Show(debugTinhToan, "Debug Calculation"); // Bỏ comment để debug

                    if (soNgayQuaHan > 0)
                    {
                        tinhTrangSach = $"Quá hạn {soNgayQuaHan} ngày";
                        tienPhat = soNgayQuaHan * 1000; // 1000 VNĐ mỗi ngày
                        item.BackColor = Color.LightPink;
                    }
                    else if (soNgayQuaHan == 0)
                    {
                        tinhTrangSach = "Hết hạn hôm nay";
                        item.BackColor = Color.LightYellow;
                    }
                    else
                    {
                        tinhTrangSach = $"Còn {Math.Abs(soNgayQuaHan)} ngày";
                        item.BackColor = Color.LightGreen;
                    }
                }
                else
                {
                    tinhTrangSach = "Chưa xác định ngày trả";
                    item.BackColor = Color.LightGray;
                }

                item.SubItems.Add(tinhTrangSach);
                item.SubItems.Add("1");
                item.SubItems.Add($"{tienPhat:N0} VNĐ");

                listView1.Items.Add(item);
            }
        }

        // HÀM MỚI: Parse ngày với nhiều format khác nhau
        private bool TryParseDate(string dateString, out DateTime result)
        {
            result = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(dateString))
                return false;

            // Danh sách các format có thể
            string[] formats = {
                "dd/MM/yyyy",
                "d/M/yyyy",
                "dd-MM-yyyy",
                "d-M-yyyy",
                "MM/dd/yyyy",
                "M/d/yyyy",
                "yyyy-MM-dd",
                "yyyy/MM/dd",
                "dd/MM/yy",
                "d/M/yy"
            };

            // Thử parse với các format cụ thể
            if (DateTime.TryParseExact(dateString, formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return true;
            }

            // Thử parse tự động
            if (DateTime.TryParse(dateString, out result))
            {
                return true;
            }

            return false;
        }

        private void TinhTongTienPhat()
        {
            double tongTienPhat = 0;
            DateTime today = DateTime.Now;

            foreach (Book book in borrowedBooks)
            {
                if (!string.IsNullOrEmpty(book.dateReturn))
                {
                    if (TryParseDate(book.dateReturn.Trim(), out DateTime ngayTra))
                    {
                        int soNgayQuaHan = (today.Date - ngayTra.Date).Days;
                        if (soNgayQuaHan > 0)
                        {
                            tongTienPhat += soNgayQuaHan * 1000;
                        }
                    }
                }
            }

            lblTongTienPhat.Text = $"Tổng tiền phạt: {tongTienPhat:N0} VNĐ";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Mian mu = new Mian();
            mu.Show();
            this.Hide();
        }

        private void lblTongTienPhat_Click(object sender, EventArgs e)
        {

        }

        private void dgvSachMuon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void listView1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Sử dụng BeginInvoke để đảm bảo state được cập nhật
            this.BeginInvoke(new MethodInvoker(() => {
                TinhTienPhatDaChon();
            }));
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                string maSach = selectedItem.SubItems[0].Text;
                string maMT = selectedItem.SubItems[1].Text;
                string ngayMuon = selectedItem.SubItems[2].Text;
                string ngayTra = selectedItem.SubItems[3].Text;
                string tinhTrang = selectedItem.SubItems[4].Text;
                string soLuong = selectedItem.SubItems[5].Text;
                string tienPhat = selectedItem.SubItems[6].Text;

                MessageBox.Show($"Chi tiết sách:\n" +
                              $"Mã sách: {maSach}\n" +
                              $"Mã MT: {maMT}\n" +
                              $"Ngày mượn: {ngayMuon}\n" +
                              $"Ngày trả: {ngayTra}\n" +
                              $"Số lượng: {soLuong}\n" +
                              $"Tình trạng: {tinhTrang}\n" +
                              $"Tiền phạt: {tienPhat}",
                              "Thông tin sách",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }

        // Xử lý phím Enter trong TextBox
        private void txtMaPhieuMuon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnTimPhieu_Click(sender, e);
            }
        }

        // Nút chọn tất cả
        private void ChonTatCa()
        {
            foreach (ListViewItem item in listView1.Items)
            {
                item.Checked = true;
            }
        }

        // Nút bỏ chọn tất cả
        private void BoChonTatCa()
        {
            foreach (ListViewItem item in listView1.Items)
            {
                item.Checked = false;
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TinhTienPhatDaChon()
        {
            double tongTienPhat = 0;
            int soSachDaChon = 0;

            foreach (ListViewItem item in listView1.Items)
            {
                if (item.Checked)
                {
                    soSachDaChon++;
                    string tienPhatText = item.SubItems[6].Text; // Cột tiền phạt
                    string soTien = tienPhatText.Replace(" VNĐ", "").Replace(",", "");
                    if (double.TryParse(soTien, out double tienPhat))
                    {
                        tongTienPhat += tienPhat;
                    }
                }
            }

            if (soSachDaChon > 0)
            {
                lblTongTienPhat.Text = $"Đã chọn {soSachDaChon} sách - Tiền phạt: {tongTienPhat:N0} VNĐ";
            }
            else
            {
                TinhTongTienPhat(); // Hiển thị tổng tiền phạt của tất cả sách
            }
        }
    }
}