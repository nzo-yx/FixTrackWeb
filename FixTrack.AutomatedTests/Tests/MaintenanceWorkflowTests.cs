using FixTrack.AutomatedTests.Support;
using Microsoft.Playwright;
using NUnit.Framework;

namespace FixTrack.AutomatedTests.Tests;

[TestFixture]
public class MaintenanceWorkflowTests : FixTrackTestBase
{
    [Test]
    public async Task TC16_OfficialCanAssignMaintenanceWorker()
    {
        var id = await CreateAndAssignReportAsync("TC16");
        await LogoutAsync();
        await LoginMaintenanceAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Maintenance/Assignments");
        await Expect(Page.Locator($"a[href*='/Maintenance/Details/{id}']")).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC17_MaintenanceCanViewAssignments()
    {
        await LoginMaintenanceAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Maintenance/Assignments");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "My Assignments" })).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC18_StartWorkRequiresVerificationAndOfficialConfirmation()
    {
        var id = await CreateAndAssignReportAsync("TC18");
        await LogoutAsync();
        await LoginMaintenanceAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Maintenance/Details/{id}");
        // Before field verification and official confirmation, Start Work is not offered.
        await Expect(Page.Locator("form[action*='/Maintenance/StartWork'] button[type='submit']")).ToHaveCountAsync(0);
        await Expect(Page.Locator($"a[href*='/Maintenance/Verify/{id}']")).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC19_CompletionFormAcceptsCompletionNotesAndPhotoField()
    {
        await PrepareInProgressReportAsync("TC19");
        var completeLink = Page.Locator("a[href*='/Maintenance/Complete/']");
        await Expect(completeLink).ToBeVisibleAsync();
        await completeLink.ClickAsync();
        await Expect(Page.Locator("textarea[name='CompletionNotes']")).ToBeVisibleAsync();
        await Expect(Page.Locator("input[name='Photos'][type='file']")).ToBeAttachedAsync();
    }

    [Test]
    public async Task TC20_OfficialCanReviewCompletionEvidence()
    {
        await PrepareInProgressReportAsync("TC20");
        var idMatch = System.Text.RegularExpressions.Regex.Match(Page.Url, @"/Maintenance/Details/(\d+)");
        Assert.That(idMatch.Success, Is.True, "The prepared in-progress report URL should include its ID.");
        var id = idMatch.Groups[1].Value;
        await LogoutAsync();
        await LoginOfficialAsync();
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Reports?status=InProgress");
        await Expect(Page.Locator("body")).ToContainTextAsync("Reports In Progress");
        await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Details/{id}");
        await Page.Locator("#tab-evidence").ClickAsync();
        await Expect(Page.Locator("#repair-completion")).ToBeVisibleAsync();
    }
}
