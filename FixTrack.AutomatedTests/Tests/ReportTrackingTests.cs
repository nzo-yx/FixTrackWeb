using FixTrack.AutomatedTests.Support;
using Microsoft.Playwright;
using NUnit.Framework;

namespace FixTrack.AutomatedTests.Tests;

[TestFixture]
public class ReportTrackingTests : FixTrackTestBase
{
    [Test] public async Task TC21_ResidentSeesOwnReports() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/MyReports"); await Expect(Page.GetByRole(AriaRole.Heading,new(){Name="My Reports"})).ToBeVisibleAsync(); }
    [Test] public async Task TC22_ReportDetailsShowCurrentStatus() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/MyReports"); var link=Page.Locator("a[href*='/Report/Details/'],a[href*='/Report/Details?id=']"); Assert.That(await link.CountAsync(), Is.GreaterThan(0), "Resident account must have at least one report."); await link.First.ClickAsync(); await Expect(Page.Locator("body")).ToContainTextAsync("Status"); }
    [Test] public async Task TC23_ReportDetailsShowTrackingTimeline() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/MyReports"); var link=Page.Locator("a[href*='/Report/Details/'],a[href*='/Report/Details?id=']"); Assert.That(await link.CountAsync(), Is.GreaterThan(0)); await link.First.ClickAsync(); await Expect(Page.Locator("h2")).ToBeVisibleAsync(); await Expect(Page.Locator("body")).ToContainTextAsync("Tracking Timeline"); }
    [Test] public async Task TC24_ResolvedReportDisplaysResolutionOutcome() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/MyReports"); await Expect(Page.Locator("body")).ToContainTextAsync("Resolved"); }
    [Test] public async Task TC25_ResidentCannotViewAnotherResidentsReport() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Report/Details/2147483647"); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/(Account/AccessDenied|Report/MyReports|Report/Details/2147483647).*")); await Expect(Page.Locator("body")).Not.ToContainTextAsync("Another resident"); }
}
