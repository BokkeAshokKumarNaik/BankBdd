using Microsoft.Playwright;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankBdd.Page
{
    [Binding]
    public class LoginPage
    {
        private readonly IPage _page;

        private ILocator username =>
            _page.Locator("//input[@id='user-name']");

        private ILocator password =>
            _page.Locator("//input[@id='password']");
        private ILocator LoginButton =>
            _page.Locator("//input[@id='login-button']");

        private ILocator ProductsPage =>
            _page.Locator("//span[contains(text(),'Products')]");

        private ILocator LoginErroe =>
            _page.Locator("//h3[contains(text(),'Epic sadface: Username and password do not match')]");

        public LoginPage(IPage page)
        {
            _page = page;
        }


        // Navigate to application
        public async Task NavigateApplication()
        {
            await _page.GotoAsync("https://www.saucedemo.com/");
        }

        //login with credentials 
        public async Task LoginWithCredentials(string user, string pass)
        {
            await username.FillAsync(user);
            await password.FillAsync(pass);  
        }

        public async Task ClickTheButton()
        {
            await LoginButton.ClickAsync();
            await _page.WaitForLoadStateAsync();
        }

        // Verify account overview
        public async Task<bool> ProductPageOfSwagLab()
        {
            return await ProductsPage.IsVisibleAsync()
                && await ProductsPage.InnerTextAsync() == "Products";
        } 
        // Get login error message
        public async Task<string> GetLoginErrorMessage()
        {
            return await LoginErroe.InnerTextAsync();
        }
    }
}
