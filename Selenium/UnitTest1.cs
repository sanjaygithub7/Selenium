using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace Selenium
{
    [TestClass]
    public class UnitTest1
    {
        private IWebDriver driver;

        [TestInitialize]
        public void Initialize()
        {
            
            driver = new ChromeDriver();
        }

        [TestMethod]
        public void TestMethod1()
        {
            

            driver.Navigate().GoToUrl("https://www.google.com");
            driver.Manage().Window.Maximize();


            Assert.AreEqual("Google", driver.Title);

            
            
        }

        //handling alerts
        [TestMethod]

        public void TestMethod2()
        {
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("http://demoqa.com/alerts");
            driver.Manage().Window.Maximize();

            IWebElement element = driver.FindElement(By.XPath("//button[@id='alertButton']"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);


            driver.FindElement(By.XPath("//button[@id='alertButton']")).Click();
            IAlert alert = driver.SwitchTo().Alert();

            string message = "You clicked a button";
            Assert.AreEqual(message, alert.Text);

            alert.Accept();

        }

        [TestMethod]

        public void testmethod3()

        {
            driver.Navigate().GoToUrl("http://demoqa.com/alerts");
            driver.Manage().Window.Maximize();

            IWebElement element = driver.FindElement(By.XPath("//button[@id='timerAlertButton']"));
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);

            driver.FindElement(By.XPath("//button[@id='timerAlertButton']")).Click();
            Thread.Sleep(5000);

            IAlert alert = driver.SwitchTo().Alert();

            alert.Accept();

          

            


        }


        [TestCleanup]
        public void close()
        {
            Console.WriteLine("close");
           
        }
    }
}
