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



}