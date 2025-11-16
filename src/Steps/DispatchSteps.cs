using DemandStream.Automation.Pages;
using DemandStream.Automation.Support;
using Reqnroll;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace DemandStream.Automation.Steps
{
    [Binding]
    public class DispatchSteps
    {
        private readonly TestScenarioContext _scenarioContext;
        private DispatchBoardPage? _dispatchPage;
        private string? _selectedOrderText;

        public DispatchSteps(TestScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext ?? throw new ArgumentNullException(nameof(scenarioContext));
        }

        private DispatchBoardPage DispatchPage => _dispatchPage ??= new DispatchBoardPage(_scenarioContext.BrowserDriver.Page);

        [Given("the user navigates to the Dispatch Board page")]
        public async Task GivenUserNavigatesToDispatchBoardPage()
        {
            await DispatchPage.NavigateToDispatchBoardAsync();
        }

        [Then("the Order List grid contains at least one order")]
        public async Task ThenOrderListHasAtLeastOne()
        {
            var count = await DispatchPage.GetOrderCountAsync();
            if (count < 1)
                throw new Exception("Expected at least one order in the Order List, but none were found.");
        }

        [When("the user selects the first order")]
        public async Task WhenUserSelectsFirstOrder()
        {
            var id = await DispatchPage.SelectOrderAsync(0);
            if (string.IsNullOrEmpty(id))
                throw new Exception("Failed to select the first order (none found).");
            // store for later verification
            _selectedOrderText = id;
        }

        [When("the user drags the selected order onto the shift \"(.+)\" for today")]
        public async Task WhenUserDragsSelectedOrderToShift(string shiftName)
        {
            var selected = _selectedOrderText;
            if (string.IsNullOrEmpty(selected))
                throw new Exception("No selected order found in scenario context.");

            var ok = await DispatchPage.DragOrderToShiftAsync(selected, shiftName, DateTime.UtcNow.Date);
            if (!ok)
                throw new Exception("Drag and drop action failed.");
        }

        [Then("the order should be assigned to the \"(.+)\" shift for today")]
        public async Task ThenOrderShouldBeAssigned(string shiftName)
        {
            var selected = _selectedOrderText;
            if (string.IsNullOrEmpty(selected))
                throw new Exception("No selected order found in scenario context.");

            var assigned = await DispatchPage.IsOrderAssignedAsync(selected, shiftName, DateTime.UtcNow.Date);
            if (!assigned)
                throw new Exception($"Order was not found under the '{shiftName}' shift for today.");
        }

        [Then("a confirmation message should be displayed")]
        public async Task ThenConfirmationMessageShown()
        {
            var msg = await DispatchPage.GetConfirmationMessageAsync();
            if (string.IsNullOrWhiteSpace(msg))
                throw new Exception("Expected a confirmation message after assigning the order, but none was shown.");

            // write to test output/logs so it's visible in test results
            try
            {
                TestContext.Progress.WriteLine($"Confirmation message: {msg}");
            }
            catch
            {
                // fallback to console if NUnit TestContext isn't available or fails
                Console.WriteLine($"Confirmation message: {msg}");
            }
        }
    }
}
