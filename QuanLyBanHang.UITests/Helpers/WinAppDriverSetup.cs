using System;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;

namespace QuanLyBanHang.UITests.Helpers
{
    public class WinAppDriverSetup : IDisposable
    {
        private const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723";
        // Path to the actual GUI app executable
        private const string AppId = @"D:\DACS\QuanLyBanHang.GUI\bin\Debug\net8.0-windows\QuanLyBanHang.GUI.exe";
        
        public WindowsDriver<WindowsElement> Session { get; private set; }

        public WinAppDriverSetup()
        {
            var appiumOptions = new AppiumOptions();
            appiumOptions.AddAdditionalCapability("app", AppId);
            appiumOptions.AddAdditionalCapability("deviceName", "WindowsPC");
            
            // Khởi tạo connection tới WinAppDriver Server
            Session = new WindowsDriver<WindowsElement>(new Uri(WindowsApplicationDriverUrl), appiumOptions);
            
            // Thời gian chờ ngầm định khi tìm phần tử
            Session.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        public void Dispose()
        {
            if (Session != null)
            {
                Session.Quit();
                Session = null;
            }
        }
    }
}
