namespace Recipes_Testing;

public sealed class CollectionsCrudTests : IDisposable
{
    private static readonly string BaseUrl =
        Environment.GetEnvironmentVariable("APP_URL") ?? "http://localhost:5173";

    private static readonly int StepDelayMs =
        int.TryParse(Environment.GetEnvironmentVariable("TEST_DELAY_MS"), out var ms) && ms > 0
            ? ms
            : 0;

    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public CollectionsCrudTests()
    {
        var options = new FirefoxOptions
        {
            AcceptInsecureCertificates = true
        };

        _driver = new FirefoxDriver(options);
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }

      public void Dispose()
    {
        try
        {
            _driver.Quit();
        }
        catch
        {
            
        }
    }

     [Fact]
 [Fact]
    public void Collection_CreateReadUpdateDelete_PersistsAcrossReload()
    {
        RunWithDiagnostics(nameof(Collection_CreateReadUpdateDelete_PersistsAcrossReload), () =>
        {
            var randomNumber = Random.Shared.Next(100000, 1000000);
            var email = $"col_{randomNumber}@example.com";
            const string password = "TestPass123!";
            var name = $"Test Collection {randomNumber}";
            var updatedName = $"{name} Edited";
            const string description = "Created by Selenium test";
            const string updatedDescription = "Updated by Selenium test";

             RegisterAndLogin($"col_{randomNumber}", email, password);

             _driver.Navigate().GoToUrl($"{BaseUrl}/collections");
            _wait.Until(d => d.Url.Contains("/collections", StringComparison.OrdinalIgnoreCase));
            Pause();

              RegisterAndLogin($"col_{randomNumber}", email, password);

            
            _driver.Navigate().GoToUrl($"{BaseUrl}/collections");
            _wait.Until(d => d.Url.Contains("/collections", StringComparison.OrdinalIgnoreCase));
            Pause();

            // CREATE AREA
            var newBtn = _wait.Until(d =>
                d.FindElements(By.CssSelector("#newCollectionButton, #newCollectionBtn, [data-testid='new-collection'], button"))
                    .FirstOrDefault(el => el.Displayed && el.Text.Contains("New collection", StringComparison.OrdinalIgnoreCase)));
            Assert.NotNull(newBtn);
            ClickElement(newBtn!);
            Pause();

            SubmitCollectionForm(name, description);
            Pause();

            // READ AREA
            OpenCollectionItem(name);
            Pause();

            var bodyText = _driver.FindElement(By.TagName("body")).Text;
            Assert.Contains(name, bodyText);

            // UPDATE AREA
            var editBtn = WaitForActionButton("editCollectionButton", "edit-collection", "Edit", "Update");
            ClickElement(editBtn);
            Pause();

            SubmitCollectionForm(updatedName, updatedDescription);
         
            _wait.Until(d => d.FindElements(By.Id("collectionDetailsName")).Any(e => e.Text.Trim() == updatedName));
            Pause();

        
            _driver.Navigate().Refresh();
            Pause();

            OpenCollectionItem(updatedName);
            Pause();

            var updatedBodyText = _driver.FindElement(By.TagName("body")).Text;
            Assert.Contains(updatedName, updatedBodyText);

            // DELETE AREA
            var deleteBtn = WaitForActionButton("deleteCollectionButton", "delete-collection", "Delete", "Remove");
            ClickElement(deleteBtn);
            AcceptAlertIfPresent();
            Pause();

            _wait.Until(d => FindCollectionItem(d, updatedName) is null);


     });
    }

    private static IWebElement? FindCollectionItem(IWebDriver driver, string name)
    {
        return driver.FindElements(By.CssSelector("[data-testid='collection-item-button']"))
            .FirstOrDefault(el =>
                el.Displayed && el.Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    private void OpenCollectionItem(string name)
    {
        var button = _wait.Until(d => FindCollectionItem(d, name));
        Assert.NotNull(button);
        ClickElement(button!);

        _wait.Until(d =>
        {
            var detailsName = d.FindElements(By.Id("collectionDetailsName")).FirstOrDefault();
            return detailsName is not null &&
                   detailsName.Displayed &&
                   detailsName.Text.Trim().Equals(name, StringComparison.OrdinalIgnoreCase);
        });
    }

    private IWebElement WaitForActionButton(string id, string testId, params string[] labels)
    {
        try
        {
            return _wait.Until(d =>
            {
                var byId = d.FindElements(By.CssSelector($"#{id}, [data-testid='{testId}']"))
                    .FirstOrDefault(el => el.Displayed && el.Enabled);
                if (byId is not null)
                {
                    return byId;
                }

                return d.FindElements(By.TagName("button"))
                    .FirstOrDefault(el =>
                        el.Displayed &&
                        el.Enabled &&
                        labels.Any(label =>
                            el.Text.Trim().Equals(label, StringComparison.OrdinalIgnoreCase) ||
                            el.Text.Contains(label, StringComparison.OrdinalIgnoreCase)));
            })!;
        }
        catch
        {
            var visibleButtons = _driver.FindElements(By.TagName("button"))
                .Where(b => b.Displayed)
                .Select(b => b.Text.Trim());
            Console.WriteLine($"Visible buttons: {string.Join(" | ", visibleButtons)}");
            throw;
        }
    }

    private void SubmitCollectionForm(string name, string description)
    {
        var nameInput = _wait.Until(d =>
            d.FindElements(By.CssSelector("#collectionName, [name='name'], input[type='text']"))
                .FirstOrDefault(el => el.Displayed));
        Assert.NotNull(nameInput);
        nameInput!.Clear();
        nameInput.SendKeys(name);

        var descInput = _driver.FindElements(By.CssSelector(
            "#collectionDescription, [name='description'], textarea"))
            .FirstOrDefault(el => el.Displayed);
        if (descInput is not null)
        {
            descInput.Clear();
            descInput.SendKeys(description);
        }

        var saveBtn = _driver.FindElements(By.CssSelector("#saveCollectionBtn, button[type='submit'], button"))
            .FirstOrDefault(el =>
                el.Displayed &&
                (el.Text.Contains("Save", StringComparison.OrdinalIgnoreCase) ||
                 el.Text.Contains("Create", StringComparison.OrdinalIgnoreCase) ||
                 el.Text.Contains("Update", StringComparison.OrdinalIgnoreCase)));
        Assert.NotNull(saveBtn);
        ClickElement(saveBtn!);
    }

    private void RegisterAndLogin(string userName, string email, string password)
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/register");
        Pause();

        var userInput = _wait.Until(d =>
            d.FindElements(By.CssSelector("#UserName, #username, input[name='UserName'], input[name='username']"))
                .FirstOrDefault(el => el.Displayed));
        Assert.NotNull(userInput);
        userInput!.Clear();
        userInput.SendKeys(userName);

        var emailInput = _driver.FindElement(By.CssSelector("input[type='email']"));
        emailInput.Clear();
        emailInput.SendKeys(email);

        var passwordInputs = _driver.FindElements(By.CssSelector("input[type='password']"));
        passwordInputs[0].Clear();
        passwordInputs[0].SendKeys(password);
        if (passwordInputs.Count > 1)
        {
            passwordInputs[1].Clear();
            passwordInputs[1].SendKeys(password);
        }

        ClickElement(_driver.FindElement(By.CssSelector("button[type='submit']")));
        _wait.Until(d =>
            d.Url.Contains("/login", StringComparison.OrdinalIgnoreCase) ||
            d.Url.Contains("/recipes", StringComparison.OrdinalIgnoreCase) ||
            d.Url.Contains("/collections", StringComparison.OrdinalIgnoreCase));
        Pause();

        if (_driver.Url.Contains("/login", StringComparison.OrdinalIgnoreCase))
        {
            var loginEmail = _wait.Until(d => d.FindElement(By.CssSelector("input[type='email']")));
            loginEmail.Clear();
            loginEmail.SendKeys(email);

            var loginPass = _driver.FindElement(By.CssSelector("input[type='password']"));
            loginPass.Clear();
            loginPass.SendKeys(password);

            ClickElement(_driver.FindElement(By.CssSelector("button[type='submit']")));
            _wait.Until(d => !d.Url.Contains("/login", StringComparison.OrdinalIgnoreCase));
            Pause();
        }
    }

     private void ClickElement(IWebElement element)
    {
        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", element);
        try
        {
            element.Click();
        }
        catch (ElementClickInterceptedException)
        {
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", element);
        }
    }

    private void AcceptAlertIfPresent()
    {
        try
        {
            _driver.SwitchTo().Alert().Accept();
        }
        catch (NoAlertPresentException)
        {
         
        }
    }

    private void Pause()
    {
        if (StepDelayMs > 0)
        {
            Thread.Sleep(StepDelayMs);
        }
    }

    private void RunWithDiagnostics(string testName, Action testBody)
    {
        try
        {
            testBody();
        }
        catch
        {
            try
            {
                if (_driver is ITakesScreenshot ts)
                {
                    var file = Path.Combine(
                        AppContext.BaseDirectory,
                        $"{testName}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}.png");
                    ts.GetScreenshot().SaveAsFile(file);
                    Console.WriteLine($"Saved failure screenshot: {file}");
                }
            }
            catch
            {
                
            }

            Console.WriteLine($"[{testName}] failed at URL: {_driver.Url}");
            throw;
        }
    }


}