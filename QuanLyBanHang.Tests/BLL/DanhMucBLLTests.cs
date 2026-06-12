using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class DanhMucBLLTests
    {
        private readonly DanhMucBLL _bll = new DanhMucBLL();

        [Fact]
        public void Insert_MaDanhMucEmpty_ThrowsArgumentException()
        {
            var dm = new DanhMucDTO { MaDanhMuc = "", TenDanhMuc = "Test" };
            Assert.Throws<ArgumentException>(() => _bll.Insert(dm));
        }

        [Fact]
        public void Insert_TenDanhMucEmpty_ThrowsArgumentException()
        {
            var dm = new DanhMucDTO { MaDanhMuc = "DM99", TenDanhMuc = "" };
            Assert.Throws<ArgumentException>(() => _bll.Insert(dm));
        }

        [Fact]
        public void Update_TenDanhMucEmpty_ThrowsArgumentException()
        {
            var dm = new DanhMucDTO { MaDanhMuc = "DM01", TenDanhMuc = "" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(dm));
            Assert.Contains("Tên danh mục không được trống", ex.Message);
        }

        [Fact]
        public void Delete_DanhMucMacDinh_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _bll.Delete("DM00"));
            Assert.Contains("Không thể xóa danh mục mặc định", ex.Message);
        }

        [Fact]
        public void Delete_DanhMucKhac_DoesNotThrowValidationError()
        {
            // Non-default category should pass validation
            try { _bll.Delete("DM99"); } catch (ArgumentException) { throw; } catch { /* DB error OK */ }
        }
    }
}
