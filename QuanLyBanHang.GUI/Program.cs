namespace QuanLyBanHang.GUI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        QuanLyBanHang.DAL.DatabaseHelper.InitUpdate_V3_1();
        Application.Run(new frmDangNhap());
    }
}