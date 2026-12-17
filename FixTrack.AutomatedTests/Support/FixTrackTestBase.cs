using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Text.RegularExpressions;

namespace FixTrack.AutomatedTests.Support;

public abstract class FixTrackTestBase : PageTest
{
    protected async Task LoginAsync(string email, string password)
    {
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Account/Login");
        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Sign in", Exact = false }).ClickAsync();
        await Expect(Page).Not.ToHaveURLAsync(new Regex(".*/Account/Login.*"));
    }

    protected async Task LogoutAsync()
    {
        var account = Page.Locator("button.account-dropdown-toggle");
        if (await account.CountAsync() > 0)
            await account.ClickAsync();
        var logout = Page.Locator("form[action*='/Account/Logout'] button[type='submit']");
        await Expect(logout).ToBeVisibleAsync();
        await logout.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // FixTrack may redirect a successful logout to the site root instead of
        // /Account/Login. Verify the session is cleared by opening the login page
        // and checking that its credential fields are available.
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Account/Login");
        await Expect(Page.GetByLabel("Email")).ToBeVisibleAsync();
        await Expect(Page.GetByLabel("Password")).ToBeVisibleAsync();
    }

    protected Task LoginResidentAsync() => LoginAsync(TestSettings.ResidentEmail, TestSettings.ResidentPassword);
    protected Task LoginOfficialAsync() => LoginAsync(TestSettings.OfficialEmail, TestSettings.OfficialPassword);
    protected Task LoginMaintenanceAsync() => LoginAsync(TestSettings.MaintenanceEmail, TestSettings.MaintenancePassword);
    protected Task LoginAdminAsync() => LoginAsync(TestSettings.AdminEmail, TestSettings.AdminPassword);

    // Opens the official dashboard and returns the first report-details URL.
    // The dashboard renders report links with the .official-view-link class.
    protected async Task<string> FirstReportDetailsUrlAsync()
    {
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Index");
        var firstReportLink = Page.Locator("a.official-view-link").First;
        await Expect(firstReportLink).ToBeVisibleAsync();
        var href = await firstReportLink.GetAttributeAsync("href");
        Assert.That(href, Is.Not.Null.And.Not.Empty,
            "The official dashboard should provide a link to a report's details.");
        return new Uri(new Uri(TestSettings.BaseUrl), href!).ToString();
    }

    protected async Task<int> CreateReportIdAsync(string suffix)
    {
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/Create");
        var category = Page.Locator("#CategoryId");
        await Expect(category).ToBeVisibleAsync();
        var options = await category.Locator("option").EvaluateAllAsync<string[]>("els => els.map(e => e.value).filter(v => v && v !== '0')");
        Assert.That(options, Is.Not.Empty, "At least one active report category must be available.");
        await category.SelectOptionAsync(options[0]);
        var hazard = Page.Locator("#HazardLevel");
        if (await hazard.CountAsync() > 0)
        {
            var vals = await hazard.Locator("option").EvaluateAllAsync<string[]>("els => els.map(e => e.value).filter(v => v)");
            if (vals.Length > 0) await hazard.SelectOptionAsync(vals[0]);
        }
        var zone = Page.Locator("#PurokZoneId");
        if (await zone.CountAsync() > 0)
        {
            var vals = await zone.Locator("option").EvaluateAllAsync<string[]>("els => els.map(e => e.value).filter(v => v)");
            if (vals.Length > 0) await zone.SelectOptionAsync(vals[0]);
        }
        var street = $"Test Street {suffix}";
        var description = $"Automated test report {suffix} {Guid.NewGuid():N}";
        await Page.Locator("#LandmarkOrStreet").FillAsync(street);
        // Map selection handler writes these hidden coordinates. This deterministic
        // map point represents a real map selection for repeatable browser testing.
        await Page.Locator("#Latitude").EvaluateAsync<bool>("(e,v) => { e.value=v; e.dispatchEvent(new Event('input',{bubbles:true})); e.dispatchEvent(new Event('change',{bubbles:true})); return true; }", "10.3157");
        await Page.Locator("#Longitude").EvaluateAsync<bool>("(e,v) => { e.value=v; e.dispatchEvent(new Event('input',{bubbles:true})); e.dispatchEvent(new Event('change',{bubbles:true})); return true; }", "123.8854");
        await Page.Locator("#Description").FillAsync(description);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit Report", Exact = false }).ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Expect(Page.Locator("body")).ToContainTextAsync(description);
        var match = Regex.Match(Page.Url, @"/Report/Details/(\d+)", RegexOptions.IgnoreCase);
        if (!match.Success)
            Assert.Fail($"Report submission did not navigate to a report details URL. Current URL: {Page.Url}");
        return int.Parse(match.Groups[1].Value);
    }

    protected async Task<string> CreateReportAsync(string suffix)
    {
        var id = await CreateReportIdAsync(suffix);
        return $"{TestSettings.BaseUrl}/Report/Details/{id}";
    }

    protected async Task<int> CreateAndAssignReportAsync(string suffix)
    {
        await LoginResidentAsync();
        var id = await CreateReportIdAsync(suffix);
        await LogoutAsync();

        await LoginOfficialAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Details/{id}");
        // The Start Review action is inside the Actions tab.
        await Page.Locator("#tab-actions").ClickAsync();
        var startReview = Page.Locator("form[action*='/Official/StartReview'] button[type='submit']");
        if (await startReview.CountAsync() > 0)
        {
            await startReview.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
        // The page reloads after the status transition; reopen Actions to assign.
        await Page.Locator("#tab-actions").ClickAsync();
        var worker = Page.Locator("#maintenanceUserId");
        await Expect(worker).ToBeVisibleAsync();
        var workerValues = await worker.Locator("option").EvaluateAllAsync<string[]>("els => els.map(e => e.value).filter(v => v)");
        Assert.That(workerValues, Is.Not.Empty, "An active maintenance worker must be available for assignment.");
        var preferred = workerValues[0];
        await worker.SelectOptionAsync(preferred);
        await Page.Locator("form[action*='/Official/AssignMaintenance'] button[type='submit']").ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        return id;
    }

    protected async Task PrepareInProgressReportAsync(string suffix)
    {
        var id = await CreateAndAssignReportAsync(suffix);
        await LogoutAsync();
        await LoginMaintenanceAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Maintenance/Verify/{id}");
        await Page.Locator("select[name='RecommendedHazardLevel']").SelectOptionAsync("2");
        await Page.Locator("#verificationFindings").FillAsync("Inspection confirms visible infrastructure damage and a potential safety concern. This is an automated test verification.");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit Verification", Exact = false }).ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await LogoutAsync();

        await LoginOfficialAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Details/{id}");
        await Page.Locator("#tab-evidence").ClickAsync();
        var confirm = Page.Locator("form[action*='/Official/ConfirmHazardLevel']");
        await Expect(confirm).ToBeVisibleAsync();
        await confirm.Locator("select[name='confirmedHazardLevel']").SelectOptionAsync("2");
        await confirm.Locator("button[type='submit']").ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await LogoutAsync();

        await LoginMaintenanceAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Maintenance/Details/{id}");
        var startWork = Page.Locator("form[action*='/Maintenance/StartWork'] button[type='submit']");
        await Expect(startWork).ToBeVisibleAsync();

        // The FixTrack view asks for confirmation before starting work.
        // Accept the browser dialog so the form is actually submitted.
        Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

        await startWork.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Expect(Page.Locator("body")).ToContainTextAsync("In Progress");
    }
}
