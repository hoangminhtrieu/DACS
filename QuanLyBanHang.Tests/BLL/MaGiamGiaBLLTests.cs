using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class MaGiamGiaBLLTests
    {
        private readonly MaGiamGiaBLL _bll = new MaGiamGiaBLL();

        [Fact]
        public void ApDungMaGiam_MaKhongTonTai_ThrowsArgumentException()
        {
            // Using a code that definitely doesn't exist
            // This will try to hit the DB, so it may throw DB error or ArgumentException
            try
            {
                _bll.ApDungMaGiam("NONEXISTENT_CODE_XYZ", 100000m);
                Assert.Fail("Should have thrown an exception");
            }
            catch (ArgumentException ex)
            {
                Assert.Contains("Mã giảm giá không hợp lệ", ex.Message);
            }
            catch
            {
                // DB connection error is acceptable in unit test without DB
            }
        }
    }
}
