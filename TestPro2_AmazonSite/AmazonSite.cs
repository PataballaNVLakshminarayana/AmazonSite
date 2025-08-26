using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;
using System;

namespace TestPro2_AmazonSite
{
    [TestClass]
    public class AmazonSite
    {
        private static IWebDriver _driver;
        [TestMethod]
        public void TC_IPhone()
        {
            try
            {
                _driver = new ChromeDriver();
                _driver.Manage().Window.Maximize();
                _driver.Navigate().GoToUrl("https://www.amazon.in/");
                IWebElement _element = _driver.FindElement(By.XPath("//input[@id='twotabsearchtextbox']"));
                _element.SendKeys("IPhone");
                _element.Submit();
                Thread.Sleep(10000);
                int _currentPage = 1;
                int _expectedItemsperPage = -1;
                while (true)
                {
                    Console.WriteLine($"Checking Page {_currentPage}");
                    var _productElements = _driver.FindElements(By.CssSelector("div.s-main-slot > div[data-component-type='s-search-result']"));
                    int _productCount = _productElements.Count;
                    Console.WriteLine($"Product count on page {_currentPage}:{_productCount}");
                    if (_expectedItemsperPage == -1)
                    {
                        _expectedItemsperPage = _productCount;
                    }
                    else
                    {
                        if (_productCount != _expectedItemsperPage)
                        {
                            Console.WriteLine($"Mismatch on page{_currentPage}:expected {_expectedItemsperPage},fount{_productCount}");
                            break;
                        }
                    }
                    var _nextButton = _driver.FindElements(By.CssSelector("a.s-pagination-next"));
                    if (_nextButton.Count != 0 && _nextButton[0].Enabled)
                    {
                        _nextButton[0].Click();
                        Thread.Sleep(10000);
                        _currentPage++;
                    }
                    else
                    {
                        Console.WriteLine($"Pagenation test completed. All pages have consistent page count");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occured" + ex.Message);
            }
            finally
            {
                _driver.Quit();
            }
        }
    }
}
    