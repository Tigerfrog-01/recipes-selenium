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
            

     });
    }
}