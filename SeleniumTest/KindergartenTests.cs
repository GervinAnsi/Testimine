using NUnit.Framework;
using OpenQA.Selenium;
using System.Linq;

namespace SeleniumTest
{
    [TestFixture]
    public class KindergartenTests : TestBase
    {
        private void AddValidKindergarten()
        {
            GoToKindergartenIndex();

            Driver.FindElement(By.LinkText("Create")).Click();
            Driver.FindElement(By.Id("KindergartenName")).SendKeys("TestKG");
            Driver.FindElement(By.Id("GroupName")).SendKeys("GroupA");
            Driver.FindElement(By.Id("TeacherName")).SendKeys("TeacherA");
            Driver.FindElement(By.Id("ChildrenCount")).SendKeys("22");
            Driver.FindElement(By.CssSelector("input[type='submit'][value='Create']")).Click();
        }

        private void EnsureKindergartenExists()
        {
            GoToKindergartenIndex();

            if (Driver.FindElements(By.CssSelector("table tbody tr")).Count == 0)
            {
                AddValidKindergarten();
                GoToKindergartenIndex();
            }
        }

        [Test]
        public void CanAddValidKindergarten()
        {
            AddValidKindergarten();

            var firstRow = Driver.FindElement(By.CssSelector("table tbody tr"));
            var name = firstRow.FindElements(By.CssSelector("td"))[3].Text;

            Assert.That(name, Is.EqualTo("TestKG"));
        }

        [Test]
        public void CannotAddInvalidKindergarten()
        {
            GoToKindergartenIndex();

            Driver.FindElement(By.LinkText("Create")).Click();
            Driver.FindElement(By.Id("KindergartenName")).SendKeys("111");
            Driver.FindElement(By.Id("GroupName")).SendKeys("123");
            Driver.FindElement(By.Id("TeacherName")).SendKeys("123");
            Driver.FindElement(By.Id("ChildrenCount")).SendKeys("kaksteist");
            Driver.FindElement(By.CssSelector("input[type='submit'][value='Create']")).Click();

            // Validation failed → still on Create page
            Assert.That(
                Driver.Url,
                Does.Contain("create").Or.Contain("add")
            );
        }

        [Test]
        public void CanViewKindergartenDetails()
        {
            EnsureKindergartenExists();

            Driver.FindElement(By.LinkText("Details")).Click();

            var title = Driver.FindElement(By.TagName("h1")).Text;
            Assert.That(title, Does.Contain("Details"));
        }

        [Test]
        public void CanUpdateKindergarten()
        {
            EnsureKindergartenExists();

            Driver.FindElement(By.LinkText("Update")).Click();

            var nameInput = Driver.FindElement(By.Id("KindergartenName"));
            nameInput.Clear();
            nameInput.SendKeys("UpdatedName");

            Driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            GoToKindergartenIndex();
            var firstRow = Driver.FindElement(By.CssSelector("table tbody tr"));
            var cells = firstRow.FindElements(By.CssSelector("td"));
            var updatedName = cells[3].Text;

            Assert.That(updatedName, Is.EqualTo("UpdatedName"));
        }

        [Test]
        public void CanDeleteKindergarten()
        {
            EnsureKindergartenExists();

            GoToKindergartenIndex();
            int before = Driver.FindElements(By.CssSelector("table tbody tr")).Count;

            Driver.FindElement(By.LinkText("Delete")).Click();
            Driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            int after = Driver.FindElements(By.CssSelector("table tbody tr")).Count;
            Assert.That(after, Is.LessThan(before));
        }
    }
}
