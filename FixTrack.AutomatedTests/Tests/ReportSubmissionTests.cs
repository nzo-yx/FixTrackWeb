using FixTrack.AutomatedTests.Support;
using Microsoft.Playwright;
using NUnit.Framework;

namespace FixTrack.AutomatedTests.Tests;

[TestFixture]
public class ReportSubmissionTests : FixTrackTestBase
{
    [Test] public async Task TC06_ResidentCanSubmitReport() { await LoginResidentAsync(); var url=await CreateReportAsync("TC06"); Assert.That(url, Does.Contain("/Report/")); }
    [Test] public async Task TC07_RequiredReportFieldsPreventEmptySubmission() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/Create"); var description=Page.Locator("#Description"); await Expect(description).ToBeVisibleAsync(); await Page.GetByRole(AriaRole.Button,new(){Name="Submit Report",Exact=false}).ClickAsync(); Assert.That(await description.EvaluateAsync<bool>("e => !e.checkValidity() || e.value.trim().length === 0"), Is.True, "An empty required description must not be accepted."); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/Report/Create.*")); }
    [Test] public async Task TC08_SavedDescriptionAndLocationAppearInDetails() { await LoginResidentAsync(); var url=await CreateReportAsync("TC08-unique"); await Page.GotoAsync(url); await Expect(Page.Locator("body")).ToContainTextAsync("Test Street"); await Expect(Page.Locator("body")).ToContainTextAsync("Automated test report TC08-unique"); }
    [Test] public async Task TC09_SupportedPhotoCanBeAttached() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/Create"); var input=Page.Locator("#Photos"); await Expect(input).ToBeAttachedAsync(); await Expect(input).ToHaveAttributeAsync("type","file"); }
    [Test] public async Task TC10_SubmittedReportAppearsInMyReports() { await LoginResidentAsync(); await CreateReportAsync("TC10-unique"); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/MyReports"); await Expect(Page.Locator("body")).ToContainTextAsync("Test Street TC10-unique");
        var reportLink = Page.Locator("a[href*='/Report/Details']").First;
        await Expect(reportLink).ToBeVisibleAsync();
        await reportLink.ClickAsync();
        await Expect(Page.Locator("body")).ToContainTextAsync("Automated test report TC10-unique"); }
}
