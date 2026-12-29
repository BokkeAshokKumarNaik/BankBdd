using Reqnroll;
using Reqnroll.BoDi;
using Microsoft.Playwright;
using Reqnroll.BoDi;


namespace BankBdd.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly IObjectContainer _container;

        public Hooks(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            //Create Playwright instance 
            var playwright = await Playwright.CreateAsync();

            //Create brower 
            var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false,
                });
            //Create context 
            var context = await browser.NewContextAsync();

            //Create Page
            var page = await context.NewPageAsync();

            // Register objects in scenario container
            _container.RegisterInstanceAs<IPlaywright>(playwright);
            _container.RegisterInstanceAs<IBrowser>(browser);
            _container.RegisterInstanceAs<IBrowserContext>(context);
            _container.RegisterInstanceAs<IPage>(page);

        }

        [AfterScenario]
        public async Task BeforeScenatio()
        {
            var playwrigth = _container.Resolve<IPlaywright>();
            var browser = _container.Resolve<IBrowser>();
            var context = _container.Resolve<IBrowserContext>();
            var page = _container.Resolve<IPage>();

            await page.CloseAsync();
            await context.CloseAsync();
            await browser.CloseAsync();
        }
    }
}
