using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CountryExplorer.Tests
{
    [TestClass]
    public class CountryTests : PageTest
    {
        private string url = Environment.GetEnvironmentVariable("APP_URL")
            ?? "https://localhost:7198";

        [TestInitialize]
        public async Task Setup()
        {
            await Page.GotoAsync(url);

            await Expect(Page.Locator(".country-table"))
                .ToBeVisibleAsync(new() { Timeout = 30000 });
        }

        [TestMethod]
        public async Task TestPageLoads()
        {
            await Expect(Page.Locator("h1"))
                .ToHaveTextAsync("Country Explorer");

            await Expect(Page.Locator(".country-table tbody tr").First)
                .ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task TestSearchCountry()
        {
            await Page.Locator("#search").FillAsync("Ireland");

            await Expect(Page.Locator(".country-name")
                .GetByText("Ireland", new() { Exact = true }))
                .ToBeVisibleAsync();

            var names = await Page.Locator(".country-name")
                .AllTextContentsAsync();

            foreach (var name in names)
            {
                Assert.IsTrue(name.Contains("Ireland",
                    StringComparison.OrdinalIgnoreCase));
            }
        }

        [TestMethod]
        public async Task TestRegionFilter()
        {
            await Page.Locator("#region").SelectOptionAsync("Europe");

            var regions = await Page
                .Locator(".country-table tbody tr td:nth-child(4)")
                .AllTextContentsAsync();

            Assert.IsTrue(regions.Count > 0);

            foreach (var region in regions)
            {
                Assert.AreEqual("Europe", region.Trim());
            }
        }

        [TestMethod]
        public async Task TestPopulationSorting()
        {
            await Page.Locator("#sort")
                .SelectOptionAsync("populationDesc");

            var populations = await Page
                .Locator(".country-table tbody tr td:nth-child(5)")
                .AllTextContentsAsync();

            var numbers = populations
                .Where(p => p.Trim() != "N/A")
                .Select(p => long.Parse(p,
                    System.Globalization.NumberStyles.Number))
                .ToList();

            Assert.IsTrue(numbers.Count > 1);

            for (int i = 0; i < numbers.Count - 1; i++)
            {
                Assert.IsTrue(numbers[i] >= numbers[i + 1]);
            }
        }

        [TestMethod]
        public async Task TestInvalidSearch()
        {
            await Page.Locator("#search").FillAsync("12345");

            await Expect(Page.Locator(".alert-warning"))
                .ToHaveTextAsync("Please enter a valid country name.");
        }

        [TestMethod]
        public async Task TestNoMatchingCountries()
        {
            await Page.Locator("#search").FillAsync("zzzzzz");

            await Expect(Page.GetByText("No matching countries found."))
                .ToBeVisibleAsync();
        }

        [TestMethod]
        public async Task TestResetFilters()
        {
            int originalCount = await Page
                .Locator(".country-table tbody tr").CountAsync();

            await Page.Locator("#search").FillAsync("Ireland");

            await Page.GetByRole(AriaRole.Button,
                new() { Name = "Reset Filters" }).ClickAsync();

            await Expect(Page.Locator("#search"))
                .ToHaveValueAsync("");

            await Expect(Page.Locator("#region"))
                .ToHaveValueAsync("");

            await Expect(Page.Locator("#sort"))
                .ToHaveValueAsync("nameAsc");

            await Expect(Page.Locator(".country-table tbody tr"))
                .ToHaveCountAsync(originalCount);
        }
    }
}
