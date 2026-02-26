using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace UnitPro_HotelAutomation
{
    [TestClass]
    public class HotelLogin
    {
        private IWebDriver _driver;
        private By _usernme = By.Id("username");
        private By _password = By.Id("password");
        private By _login = By.Id("login");
        [TestInitialize]
        public void DriverSetup()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();
        }
        [TestCleanup]
        public void CloseDriver()
        {
            if(_driver!=null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
        [TestMethod]
        public void TC_LoginPass()
        {
            string _user = "nagalakshmin";
            string _pwd = "l@kshmin";
            WebDriverWait _wait=new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            _wait.Until(d => d.FindElement(By.Id("username")).Displayed);
            _driver.FindElement(_usernme).SendKeys(_user);
            _driver.FindElement(_password).SendKeys(_pwd);
            _driver.FindElement(_login).Click();
        }
        [TestMethod]
        public void TC_LoginFail()
        {
            string _user = "nagalakshmin";
            string _pwd = "lakshmin";
            WebDriverWait _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            _wait.Until(d => d.FindElement(By.Id("username")).Displayed);
            _driver.FindElement(_usernme).SendKeys(_user);
            _driver.FindElement(_password).SendKeys(_pwd);
            _driver.FindElement(_login).Click();
        }
    }
}
