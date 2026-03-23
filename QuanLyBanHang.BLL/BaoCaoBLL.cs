using QuanLyBanHang.DAL;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class BaoCaoBLL
    {
        private readonly BaoCaoDAL _dal = new BaoCaoDAL();

        public DataTable BaoCaoTonKho(DateTime tuNgay, DateTime denNgay) => _dal.BaoCaoTonKho(tuNgay, denNgay);
        public DataTable DoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay) => _dal.DoanhThuTheoNgay(tuNgay, denNgay);
        public DataTable DoanhThuTheoThang(int nam) => _dal.DoanhThuTheoThang(nam);
        public DataTable GetDashboardStats() => _dal.GetDashboardStats();
        public void BackupDatabase(string path) => _dal.BackupDatabase(path);
        public void RestoreDatabase(string path) => _dal.RestoreDatabase(path);
    }
}
