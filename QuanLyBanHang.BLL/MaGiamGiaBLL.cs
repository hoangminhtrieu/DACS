using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class MaGiamGiaBLL
    {
        private readonly MaGiamGiaDAL _dal = new MaGiamGiaDAL();

        public DataTable GetAll() => _dal.GetAll();

        /// <summary>
        /// Áp dụng mã giảm giá. Trả về số tiền được giảm.
        /// </summary>
        public decimal ApDungMaGiam(string maGiam, decimal tongTien)
        {
            DataTable dt = _dal.GetByMa(maGiam);
            if (dt.Rows.Count == 0)
                throw new ArgumentException("Mã giảm giá không hợp lệ hoặc đã hết hạn.");

            var row = dt.Rows[0];
            string loai = row["LoaiGiam"].ToString()!;
            decimal giaTri = Convert.ToDecimal(row["GiaTri"]);

            if (loai == "PhanTram")
                return tongTien * giaTri / 100;
            else // SoTien
                return Math.Min(giaTri, tongTien);
        }

        public int Insert(MaGiamGiaDTO mg) => _dal.Insert(mg);
        public int Delete(string maGiam) => _dal.Delete(maGiam);
    }
}
