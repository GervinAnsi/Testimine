using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System;

namespace SeleniumTest
{
    public class TestBase
    {
        protected IWebDriver Driver;
        protected string BaseUrl = "https://localhost:7042";

        [SetUp]
        public void Setup()
        {
            Driver = new FirefoxDriver();
            Driver.Manage().Window.Maximize();
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            Login();
        }

        [TearDown]
        public void TearDown()
        {
            Driver?.Quit();
            Driver?.Dispose();
        }

        protected void Login()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Accounts/Login");
            Driver.FindElement(By.Id("Email")).SendKeys("gervinansi123@gmail.com");
            Driver.FindElement(By.Id("Password")).SendKeys("ASas!@12");
            Driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.That(Driver.Url, Does.Not.Contain("Login"));
        }

        protected void GoToKindergartenIndex()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Kindergarten");
        }

        protected void GoToSpaceshipIndex()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Spaceships");
        }
    }
}
