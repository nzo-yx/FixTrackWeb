using FixTrack.AutomatedTests.Support;
using Microsoft.Playwright;
using NUnit.Framework;

namespace FixTrack.AutomatedTests.Tests;

[TestFixture]
public class OfficialReviewTests : FixTrackTestBase
{
    [Test] public async Task TC11_OfficialCanSwitchReportTabs() { await LoginOfficialAsync(); var url=await FirstReportDetailsUrlAsync(); await Page.GotoAsync(url); await Page.GetByRole(AriaRole.Tab,new(){Name="Priority"}).ClickAsync(); await Expect(Page.Locator("#panel-priority")).ToBeVisibleAsync(); }
    [Test] public async Task TC12_OfficialCanViewPriorityOverrideOptions() { await LoginOfficialAsync(); await Page.GotoAsync(await FirstReportDetailsUrlAsync()); await Page.GetByRole(AriaRole.Tab,new(){Name="Priority"}).ClickAsync(); await Expect(Page.Locator("#overridePriority")).ToBeVisibleAsync(); }
    [Test]
    public async Task TC13_ReviewInformationFormIsAvailable()
    {
        // Use a report created by this test so its status is known to be
        // Submitted. The dashboard's first report may already be Assigned,
        // In Progress, Resolved, or otherwise ineligible for initial review.
        await LoginResidentAsync();
        var reportId = await CreateReportIdAsync("TC13");
        await LogoutAsync();

        await LoginOfficialAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Details/{reportId}");
        await Page.Locator("#tab-actions").ClickAsync();

        var startReviewForm = Page.Locator(
            "#start-review form[action*='/Official/StartReview']");
        await Expect(startReviewForm).ToBeVisibleAsync();
        await Expect(startReviewForm.GetByRole(AriaRole.Button,
            new() { Name = "Start Review" })).ToBeVisibleAsync();
    }
    [Test] public async Task TC14_ResidentCannotAccessOfficialReview() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Reports"); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/(Account/AccessDenied|Account/Login).*")); }
    [Test] public async Task TC15_PriorityBadgesAreRenderedInReportList() { await LoginOfficialAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Index"); await Expect(Page.Locator("#priority-tab")).ToBeVisibleAsync(); await Page.Locator("#priority-tab").ClickAsync(); await Expect(Page.Locator("#priority-content")).ToBeVisibleAsync(); await Expect(Page.Locator(".official-priority-badge").First).ToBeVisibleAsync(); }
}
