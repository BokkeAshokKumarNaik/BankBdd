using System;
using BankBdd.Page;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.BoDi;

namespace BankBdd.StepDefinitions
{
    [Binding]
    public class LoginFunctionalityStepDefinitions
    {
        private readonly IObjectContainer _container;

        private LoginPage _page;

        public LoginFunctionalityStepDefinitions(IObjectContainer container, IPage page)
        {
            _container = container;
            _page = new LoginPage(page);
        }


        [Given("I navigate to the application")]
        public async Task GivenINavigateToTheApplication()
        {
            await _page.NavigateApplication();
        }

        [When("I enter the {string} and {string}")]
        public async Task WhenIEnterTheAnd(string usesrname, string password)
        {
            await _page.LoginWithCredentials(usesrname, password);
        }

        [When("I click the login button")]
        public async Task WhenIClickTheLoginButton()
        {
            await _page.ClickTheButton();
        }

        [Then("I should see the Product page")]
        public async Task ThenIShoudSeeTheProductPage()
        {
            bool result = await _page.ProductPageOfSwagLab();

            Assert.That(result, Is.True,"The Swag Lob product page is not displayed");
        }
        [Then("I should see an error message")]
        public async Task ThenIShouldSeeAnErrorMessage()
        {
            string errorMessage =
                await _page.GetLoginErrorMessage();

            Assert.That(errorMessage, Is.Not.Empty,
                "Login error message was not displayed.");

            Console.WriteLine("Assert.That(errorMessage, Is.Not.Empty,Login error message was not displayed.");
            Console.WriteLine("ashok");

        }

    }
}
