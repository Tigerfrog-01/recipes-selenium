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


}