using System;
using Xunit;
using OpenQA.Selenium.Appium.Windows;
using QuanLyBanHang.UITests.Helpers;

namespace QuanLyBanHang.UITests.UI
{
    public class LoginUITests : IDisposable
    {
        private readonly WinAppDriverSetup _setup;
        private readonly WindowsDriver<WindowsElement> _session;

        public LoginUITests()
        {
            _setup = new WinAppDriverSetup();
            _session = _setup.Session;
        }

        [Fact]
        public void TC_UI_01_Login_ValidCredentials_OpensMainForm()
        {
            // Wait for form to load
            System.Threading.Thread.Sleep(3000);
            
            // 1. Tìm các elements
            var txtUser = _session.FindElementByName("Username");
            var txtPass = _session.FindElementByName("Password");
            var btnLogin = _session.FindElementByName("Sign In");

            // 2. Tương tác (nhập thông tin)
            txtUser.Clear();
            txtUser.SendKeys("admin");
            
            txtPass.Clear();
            txtPass.SendKeys("123");

            // 3. Click nút Đăng Nhập
            btnLogin.Click();

            // 4. Verification: Chờ MainForm xuất hiện bằng cách tìm window có Name là "ANTIGRAVITY POS - Version 3.0"
            System.Threading.Thread.Sleep(2000); // Wait for animation
            
            var mainWindow = _session.FindElementByName("ANTIGRAVITY POS - Version 3.0");
            Assert.NotNull(mainWindow);
        }

        [Fact]
        public void TC_UI_02_Login_InvalidCredentials_ShowsErrorMessage()
        {
            // Wait for form to load
            System.Threading.Thread.Sleep(3000);

            var txtUser = _session.FindElementByName("Username");
            var txtPass = _session.FindElementByName("Password");
            var btnLogin = _session.FindElementByName("Sign In");

            txtUser.Clear();
            txtUser.SendKeys("wrong_user");
            
            txtPass.Clear();
            txtPass.SendKeys("wrong_pass");

            btnLogin.Click();

            // Chờ hộp thoại MessageBox xuất hiện (có tên là "Lỗi")
            System.Threading.Thread.Sleep(1000);
            
            var errorDialog = _session.FindElementByName("Lỗi");
            Assert.NotNull(errorDialog);
            
            // Đóng hộp thoại
            var btnOK = errorDialog.FindElementByName("OK");
            btnOK.Click();
        }

        public void Dispose()
        {
            _setup.Dispose();
        }
    }
}
