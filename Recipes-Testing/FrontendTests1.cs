using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Text;

namespace Recipes_Testing
{
    [TestCaseOrderer("Recipes_Testing.PriorityOrderer", "Recipes_Testing")]
    public class FrontendTests1
    {
        [Fact] //siin on test
        [Order(1)] //järjekorranumber
        public void some_test()
        {
            IWebDriver driver = new FirefoxDriver();
            driver.Url = "https://localhost:5173";
            Thread.Sleep(200);

            IWebElement navigateToRecipes = driver.FindElement(By.Id("RL_Recipes"));
            navigateToRecipes.Click();
            Thread.Sleep(200);
            IWebElement navigateToCreateRecipes = driver.FindElement(By.Id("CreateRecipe"));
            navigateToCreateRecipes.Click();

            InputRecipeData(driver);

            IWebElement saveButton = driver.FindElement(By.Id("saveGame"));
            saveButton.Click();

            Thread.Sleep(250);

            IWebElement thisRecipeButton = driver.FindElement(By.XPath("//button[text()='SeleniumName']"));
            thisRecipeButton.Click();

            string recipeNameDetail = driver.FindElement(By.Id("recipeNameDetail")).Text;
            string recipeDescriptionDetail = driver.FindElement(By.Id("recipeDescriptionDetail")).Text;
            string recipeCategoryDetail = driver.FindElement(By.Id("recipeCategoryDetail")).Text;
            
            Assert.Equal("SeleniumName", "recipeNameDetail");
            Assert.Equal("SeleniumDescription", "recipeDescription");
            Assert.Equal("01a1eefd-fc43-7002-9f0d-32a441940735", "recipeCategoryDetail");


        }

        private static void InputRecipeData(IWebDriver driver)
        {
            IWebElement inputName = driver.FindElement(By.Id("recipeName"));
            inputName.SendKeys("SeleniumName");

            IWebElement inputDescription = driver.FindElement(By.Id("recipeDescription"));
            inputName.SendKeys("SeleniumDescription");

            IWebElement releaseDate = driver.FindElement(By.Id("releaseDate"));
            releaseDate.Click();
            releaseDate.SendKeys("11111111");

            IWebElement categoryId = driver.FindElement(By.Id("categoryId"));
            inputName.SendKeys("01a1eefd-fc43-7002-9f0d-32a441940735");

            IWebElement imageUrl = driver.FindElement(By.Id("imageUrl"));
            inputName.SendKeys("http://google.com");






        }
    }
}
