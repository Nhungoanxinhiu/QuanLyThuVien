using QuanLyThuVien.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLyThuVien
{
    //FontSize="28"
    //FontWeight="Bold"
    //thêm màu và tăng size chữ
    //AttachDbFilename=|DataDirectory|   Đường dẫn 
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Entities db = new Entities();
        public MainWindow()
        {
            InitializeComponent();
            // hiển thị thể loại
            cbTheLoai.ItemsSource = db.THELOAIs.ToList();
            cbTheLoai.DisplayMemberPath = "TenTL";

            // hiển thị sách
            dgSach.ItemsSource = db.SACHes.ToList();
        }

        private void DgSach_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSach.SelectedItem == null) return;

            SACH s = dgSach.SelectedItem as SACH;
            if (s == null) return;

            txtMasach.Text = s.MaSach;
            txtTuuSach.Text = s.TuaSach;
            txttacGia.Text = s.TacGia;
            dtNamXB.SelectedDate = s.NamXB;
            cbTheLoai.SelectedValue = s.MaTL;
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (txtMasach.Text == "")
            {
                MessageBox.Show("Mã sách không được rỗng");
                return;
            }
            if (cbTheLoai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Thể Loại");
                return;
            }

            SACH s = new SACH();

            s.MaSach = txtMasach.Text;
            s.TuaSach = txtTuuSach.Text;
            s.TacGia = txttacGia.Text;
            s.NamXB = dtNamXB.SelectedDate;
            s.MaTL = cbTheLoai.SelectedValue.ToString();

            db.SACHes.Add(s);
            db.SaveChanges();

            dgSach.ItemsSource = db.SACHes.ToList();
        }
        //NÚT SỬA VÀ NÚT CẬP NHẬT GIỐNG NHAU//
        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            string ma = txtMasach.Text;

            SACH s = db.SACHes.Find(ma);

            if (s == null) return;
            if (cbTheLoai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Thể Loại");
                return;
            }

            s.TuaSach = txtTuuSach.Text;
            s.TacGia = txttacGia.Text;
            s.NamXB = dtNamXB.SelectedDate;
            s.MaTL = cbTheLoai.SelectedValue.ToString();

            db.SaveChanges();

            dgSach.ItemsSource = db.SACHes.ToList();
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            string ma = txtMasach.Text;

            SACH s = db.SACHes.Find(ma);

            if (s == null) return;

            db.SACHes.Remove(s);
            db.SaveChanges();

            dgSach.ItemsSource = db.SACHes.ToList();
        }
        //NẾU CÓ NÚT LOAD LẠI THÌ VIẾT CODE NÚT LÀM MƠIS VÌ 2 CÁI GIỐNG NHAU//
        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            txtMasach.Text = "";
            txtTuuSach.Text = "";
            txttacGia.Text = "";
            txtTimKiem.Text = "";

            dtNamXB.SelectedDate = null;
            cbTheLoai.SelectedIndex = -1;

            dgSach.ItemsSource = db.SACHes.ToList();
        }

        private void BtnTimKiem_Click(object sender, RoutedEventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower();
            
            var ketQua = db.SACHes.Where(s => 
                (s.TuaSach != null && s.TuaSach.ToLower().Contains(tuKhoa)) || 
                (s.MaSach != null && s.MaSach.ToLower().Contains(tuKhoa))).ToList();
                 
            dgSach.ItemsSource = ketQua;
        }

        

        // CODE PHẦN NÚT THOÁT 
        //  private void btnThoat_Click(object sender, RoutedEventArgs e)
        //{
        //  this.Close();
        //}//

    }
    }

