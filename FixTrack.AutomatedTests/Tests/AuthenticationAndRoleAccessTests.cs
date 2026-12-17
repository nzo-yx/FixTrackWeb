using FixTrack.AutomatedTests.Support;
using Microsoft.Playwright;
using NUnit.Framework;

namespace FixTrack.AutomatedTests.Tests;

[TestFixture]
public class AuthenticationAndRoleAccessTests : FixTrackTestBase
{
    [Test] public async Task TC01_ValidResidentCanSignIn() { await LoginResidentAsync(); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/(Resident|Report|Home).*")); }
    [Test] public async Task TC02_InvalidPasswordIsRejected() { await Page.GotoAsync($"{TestSettings.BaseUrl}/Account/Login"); await Page.GetByLabel("Email").FillAsync(TestSettings.ResidentEmail); await Page.GetByLabel("Password").FillAsync("Wrong-password-123!"); await Page.GetByRole(AriaRole.Button, new(){Name="Sign in",Exact=false}).ClickAsync(); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/Account/Login.*")); }
    [Test] public async Task TC03_EmptyCredentialIsRejected() { await Page.GotoAsync($"{TestSettings.BaseUrl}/Account/Login"); var email=Page.Locator("#Email"); var password=Page.Locator("#Password"); await Expect(email).ToBeVisibleAsync(); await Expect(password).ToBeVisibleAsync(); await Page.GetByRole(AriaRole.Button,new(){Name="Sign in",Exact=false}).ClickAsync(); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/Account/Login.*")); await Expect(Page.Locator("body")).ToContainTextAsync("Email"); }
    [Test] public async Task TC04_ResidentCannotOpenOfficialFunction() { await LoginResidentAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Official/Reports"); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/(Account/AccessDenied|Account/Login).*")); }
    [Test] public async Task TC05_LogoutProtectsResidentPage() { await LoginResidentAsync(); await Page.GetByRole(AriaRole.Button, new(){Name="Account"}).ClickAsync(); var logout=Page.Locator("form[action*='Logout'] button[type='submit']"); await Expect(logout).ToBeVisibleAsync(); await logout.ClickAsync(); await Page.GotoAsync($"{TestSettings.BaseUrl}/Resident/Index"); await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(".*/Account/Login.*")); }
}
