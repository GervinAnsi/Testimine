using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace SeleniumTest
{
    [TestFixture]
    public class SpaceshipsTests : TestBase
    {
        private void AddValidSpaceship()
        {
            GoToSpaceshipIndex();

            // Click "Create" link to go to the create page
            Driver.FindElement(By.LinkText("Create")).Click();

            // Fill the form
            Driver.FindElement(By.Id("Name")).SendKeys("TestShip");
            Driver.FindElement(By.Id("Classification")).SendKeys("Explorer");
            var builtDate = Driver.FindElement(By.Id("BuiltDate"));
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "arguments[0].value = '2023-01-10T12:00';", builtDate);
            Driver.FindElement(By.Id("Crew")).SendKeys("12");
            Driver.FindElement(By.Id("EnginePower")).SendKeys("90000");

            // Click submit input
            Driver.FindElement(By.CssSelector("input[type='submit'][value='Create']")).Click();
        }

        private void EnsureSpaceshipExists()
        {
            GoToSpaceshipIndex();

            var rows = Driver.FindElements(By.CssSelector("table tbody tr"));
            if (rows.Count == 0)
            {
                AddValidSpaceship();
                GoToSpaceshipIndex();
                WaitForFirstRow();
            }
        }

        private IWebElement WaitForFirstRow()
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            return wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("table tbody tr")));
        }

        [Test]
        public void CanNavigateToSpaceshipPage()
        {
            GoToSpaceshipIndex();
            Assert.That(Driver.Url, Does.Contain("/Spaceships"));
        }

        [Test]
        public void CanAddValidSpaceship()
        {
            AddValidSpaceship();

            var firstRow = WaitForFirstRow();
            var cells = firstRow.FindElements(By.CssSelector("td"));
            var name = cells[1].Text; // Name column

            Assert.That(name, Is.EqualTo("TestShip"));
        }

        [Test]
        public void CannotAddInvalidSpaceship()
        {
            GoToSpaceshipIndex();
            Driver.FindElement(By.LinkText("Create")).Click();

            Driver.FindElement(By.Id("Name")).SendKeys("111");
            Driver.FindElement(By.Id("Classification")).SendKeys("123");
            Driver.FindElement(By.Id("BuiltDate")).SendKeys("homme");
            Driver.FindElement(By.Id("Crew")).SendKeys("kaksteist");
            Driver.FindElement(By.Id("EnginePower")).SendKeys("kesteab");

            Driver.FindElement(By.CssSelector("input[type='submit'][value='Create']")).Click();

            // Still on Create page
            Assert.That(
                Driver.Url.ToLower(),
                Does.Contain("create").Or.Contain("add")
            );
        }

        [Test]
        public void CanViewSpaceshipDetails()
        {
            EnsureSpaceshipExists();

            WaitForFirstRow().FindElement(By.LinkText("Details")).Click();

            var title = Driver.FindElement(By.TagName("h1")).Text;
            Assert.That(title, Does.Contain("Details"));
        }

        [Test]
        public void CanUpdateSpaceship()
        {
            EnsureSpaceshipExists();

            WaitForFirstRow().FindElement(By.LinkText("Update")).Click();

            var nameInput = Driver.FindElement(By.Id("Name"));
            nameInput.Clear();
            nameInput.SendKeys("UpdatedShip");

            Driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            GoToSpaceshipIndex();
            var firstRow = WaitForFirstRow();
            var cells = firstRow.FindElements(By.CssSelector("td"));
            var updatedName = cells[1].Text; // Name column

            Assert.That(updatedName, Is.EqualTo("UpdatedShip"));
        }

        [Test]
        public void CanDeleteSpaceship()
        {
            EnsureSpaceshipExists();

            GoToSpaceshipIndex();
            int before = Driver.FindElements(By.CssSelector("table tbody tr")).Count;

            WaitForFirstRow().FindElement(By.LinkText("Delete")).Click();
            Driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            int after = Driver.FindElements(By.CssSelector("table tbody tr")).Count;
            Assert.That(after, Is.LessThan(before));
        }
    }
}
