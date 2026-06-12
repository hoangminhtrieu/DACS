namespace QuanLyBanHang.GUI;

static class Program
{
    [STAThread]
    static void Main()
    {
        // Thiết lập ngôn ngữ và định dạng tiền tệ Việt Nam (dấu chấm phân cách hàng nghìn)
        var culture = new System.Globalization.CultureInfo("vi-VN");
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
        System.Threading.Thread.CurrentThread.CurrentCulture = culture;
        System.Threading.Thread.CurrentThread.CurrentUICulture = culture;

        ApplicationConfiguration.Initialize();
        QuanLyBanHang.DAL.DatabaseHelper.InitUpdate_V3_1();
        Application.Run(new frmDangNhap());
    }
}