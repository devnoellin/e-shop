using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EShop.Application.Features.Auth;
using EShop.Application.Features.Members;
using EShop.Domain.Common;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace EShop.Domain.Tests;

public sealed class ApiIntegrationTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public ApiIntegrationTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetHealth_ShouldReturnOkWithSecurityHeaders()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.GetAsync("/api/v1/health");
        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertSecurityHeaders(response);

        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;

        Assert.True(root.GetProperty("success").GetBoolean());
        Assert.Equal("Healthy", root.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("Connected", root.GetProperty("data").GetProperty("database").GetString());
    }

    [Fact]
    public async Task ProtectedMemberAndAuthEndpoints_WithoutJwt_ShouldReturnUnauthorized()
    {
        using HttpClient client = _factory.CreateClient();

        using HttpResponseMessage authMeResponse = await client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, authMeResponse.StatusCode);
        AssertSecurityHeaders(authMeResponse);

        using HttpResponseMessage addressesResponse = await client.GetAsync("/api/v1/members/addresses");
        Assert.Equal(HttpStatusCode.Unauthorized, addressesResponse.StatusCode);
        AssertSecurityHeaders(addressesResponse);
    }

    [Fact]
    public async Task RegisterAndAccessAuthenticatedEndpoints_WithJwt_ShouldReturnStandardApiResponse()
    {
        using HttpClient client = _factory.CreateClient();
        string email = $"member-{Guid.NewGuid():N}@example.com";
        RegisterRequest registerPayload = new(email, "範例會員A", "0900-000-001", "SecurePass123!");

        using HttpResponseMessage registerResponse = await client.PostAsJsonAsync("/api/v1/auth/register", registerPayload);
        string registerBody = await registerResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        AssertSecurityHeaders(registerResponse);

        string accessToken;
        using (JsonDocument registerDocument = JsonDocument.Parse(registerBody))
        {
            JsonElement root = registerDocument.RootElement;
            Assert.True(root.GetProperty("success").GetBoolean());
            accessToken = root.GetProperty("data").GetProperty("accessToken").GetString() ?? string.Empty;
        }

        Assert.False(string.IsNullOrWhiteSpace(accessToken));

        using HttpRequestMessage meRequest = new(HttpMethod.Get, "/api/v1/auth/me");
        meRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using HttpResponseMessage meResponse = await client.SendAsync(meRequest);
        string meBody = await meResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
        AssertSecurityHeaders(meResponse);

        using (JsonDocument meDocument = JsonDocument.Parse(meBody))
        {
            JsonElement meRoot = meDocument.RootElement;
            Assert.True(meRoot.GetProperty("success").GetBoolean());
            Assert.Equal(email, meRoot.GetProperty("data").GetProperty("email").GetString());
            Assert.Equal("範例會員A", meRoot.GetProperty("data").GetProperty("displayName").GetString());
        }

        using HttpRequestMessage updateProfileRequest = new(HttpMethod.Put, "/api/v1/members/profile")
        {
            Content = JsonContent.Create(new UpdateProfileRequest("範例會員A更新", "0900-000-009"))
        };
        updateProfileRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using HttpResponseMessage updateResponse = await client.SendAsync(updateProfileRequest);
        string updateBody = await updateResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        AssertSecurityHeaders(updateResponse);

        using JsonDocument updateDocument = JsonDocument.Parse(updateBody);
        JsonElement updateRoot = updateDocument.RootElement;

        Assert.True(updateRoot.GetProperty("success").GetBoolean());
        Assert.Equal("範例會員A更新", updateRoot.GetProperty("data").GetProperty("displayName").GetString());
    }

    [Fact]
    public async Task GetProductBySlug_WhenNotFound_ShouldReturnStandardizedErrorResponse()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.GetAsync("/api/v1/products/non-existent-item");
        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        AssertSecurityHeaders(response);

        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(ErrorCodes.NotFound, root.GetProperty("error").GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("error").GetProperty("message").GetString()));
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ShouldReturnStandardizedErrorResponse()
    {
        using HttpClient client = _factory.CreateClient();
        LoginRequest invalidLogin = new("unknown@example.com", "WrongPass123!");

        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/login", invalidLogin);
        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        AssertSecurityHeaders(response);

        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(ErrorCodes.InvalidCredentials, root.GetProperty("error").GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("error").GetProperty("message").GetString()));
    }

    [Fact]
    public async Task Requests_ShouldEchoOrGenerateCorrelationIdHeader()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage generatedResponse = await client.GetAsync("/api/v1/health");

        Assert.Equal(HttpStatusCode.OK, generatedResponse.StatusCode);
        Assert.True(
            generatedResponse.Headers.TryGetValues("X-Correlation-Id", out IEnumerable<string>? generatedValues),
            "回應缺少 X-Correlation-Id 標頭");
        Assert.False(string.IsNullOrWhiteSpace(Assert.Single(generatedValues)));

        const string customCorrelationId = "eshop_trace-2026-01";
        using HttpRequestMessage customRequest = new(HttpMethod.Get, "/api/v1/health");
        customRequest.Headers.Add("X-Correlation-Id", customCorrelationId);

        using HttpResponseMessage echoedResponse = await client.SendAsync(customRequest);

        Assert.Equal(HttpStatusCode.OK, echoedResponse.StatusCode);
        AssertHeaderValue(echoedResponse, "X-Correlation-Id", customCorrelationId);
    }

    [Fact]
    public async Task SensitiveAuthEndpoints_ShouldIncludeNoStoreCacheHeaders()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.GetAsync("/api/v1/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        AssertSecurityHeaders(response);
        Assert.True(response.Headers.CacheControl?.NoStore ?? false, "敏感端點必須回傳 Cache-Control: no-store");
        AssertHeaderValue(response, "Pragma", "no-cache");
    }

    [Fact]
    public async Task Register_WithInvalidDtoPayload_ShouldTriggerUnifiedModelStateValidationEnvelope()
    {
        using HttpClient client = _factory.CreateClient();
        RegisterRequest invalidDto = new("not-an-email", "A", "0900-000-001", "123");

        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/register", invalidDto);
        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertSecurityHeaders(response);

        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;

        Assert.False(root.GetProperty("success").GetBoolean());
        Assert.Equal(ErrorCodes.ValidationError, root.GetProperty("error").GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("error").GetProperty("message").GetString()));
    }

    [Fact]
    public async Task RegisterAndLogin_ShouldSetHttpOnlyRefreshCookieWithoutLeakingInJson()
    {
        using HttpClient client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        string email = $"cookie-{Guid.NewGuid():N}@example.com";
        RegisterRequest registerPayload = new(email, "範例會員B", "0900-000-002", "SecurePass123!");

        using HttpResponseMessage registerResponse = await client.PostAsJsonAsync("/api/v1/auth/register", registerPayload);
        string registerBody = await registerResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        string registerCookie = ExtractCookieValue(registerResponse, "eshop_rt");
        Assert.False(string.IsNullOrWhiteSpace(registerCookie));

        using (JsonDocument registerDoc = JsonDocument.Parse(registerBody))
        {
            JsonElement registerData = registerDoc.RootElement.GetProperty("data");
            Assert.False(string.IsNullOrWhiteSpace(registerData.GetProperty("accessToken").GetString()));
            Assert.False(registerData.TryGetProperty("refreshToken", out _));
        }

        LoginRequest loginPayload = new(email, "SecurePass123!");
        using HttpResponseMessage loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", loginPayload);
        string loginBody = await loginResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        string loginCookie = ExtractCookieValue(loginResponse, "eshop_rt");
        Assert.False(string.IsNullOrWhiteSpace(loginCookie));
        Assert.NotEqual(registerCookie, loginCookie);

        using JsonDocument loginDoc = JsonDocument.Parse(loginBody);
        JsonElement loginData = loginDoc.RootElement.GetProperty("data");

        Assert.False(string.IsNullOrWhiteSpace(loginData.GetProperty("accessToken").GetString()));
        Assert.False(loginData.TryGetProperty("refreshToken", out _));
    }

    [Fact]
    public async Task SessionStatus_ShouldReflectPresenceOfRefreshCookie()
    {
        using HttpClient client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        using HttpResponseMessage guestResponse = await client.GetAsync("/api/v1/auth/session-status");
        string guestBody = await guestResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, guestResponse.StatusCode);

        using (JsonDocument guestDoc = JsonDocument.Parse(guestBody))
        {
            Assert.True(guestDoc.RootElement.GetProperty("success").GetBoolean());
            Assert.False(guestDoc.RootElement.GetProperty("data").GetProperty("hasSession").GetBoolean());
        }

        string email = $"status-{Guid.NewGuid():N}@example.com";
        using HttpResponseMessage registerResponse = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new RegisterRequest(email, "範例會員C", "0900-000-003", "SecurePass123!"));
        string cookieValue = ExtractCookieValue(registerResponse, "eshop_rt");

        using HttpRequestMessage statusRequest = new(HttpMethod.Get, "/api/v1/auth/session-status");
        statusRequest.Headers.Add("Cookie", $"eshop_rt={cookieValue}");

        using HttpResponseMessage authStatusResponse = await client.SendAsync(statusRequest);
        string authStatusBody = await authStatusResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, authStatusResponse.StatusCode);

        using JsonDocument authStatusDoc = JsonDocument.Parse(authStatusBody);

        Assert.True(authStatusDoc.RootElement.GetProperty("success").GetBoolean());
        Assert.True(authStatusDoc.RootElement.GetProperty("data").GetProperty("hasSession").GetBoolean());
    }

    [Fact]
    public async Task RefreshAndLogout_ShouldRotateCookieRejectReplayAndRevokeOnLogout()
    {
        using HttpClient client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        string email = $"rotate-{Guid.NewGuid():N}@example.com";
        using HttpResponseMessage registerResponse = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new RegisterRequest(email, "範例會員D", "0900-000-004", "SecurePass123!"));
        string initialCookie = ExtractCookieValue(registerResponse, "eshop_rt");

        using HttpRequestMessage refreshRequest = new(HttpMethod.Post, "/api/v1/auth/refresh");
        refreshRequest.Headers.Add("Cookie", $"eshop_rt={initialCookie}");

        using HttpResponseMessage refreshResponse = await client.SendAsync(refreshRequest);
        string refreshBody = await refreshResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);
        string rotatedCookie = ExtractCookieValue(refreshResponse, "eshop_rt");
        Assert.NotEqual(initialCookie, rotatedCookie);

        using (JsonDocument refreshDoc = JsonDocument.Parse(refreshBody))
        {
            JsonElement refreshData = refreshDoc.RootElement.GetProperty("data");
            Assert.False(string.IsNullOrWhiteSpace(refreshData.GetProperty("accessToken").GetString()));
            Assert.False(refreshData.TryGetProperty("refreshToken", out _));
        }

        using HttpRequestMessage replayRequest = new(HttpMethod.Post, "/api/v1/auth/refresh");
        replayRequest.Headers.Add("Cookie", $"eshop_rt={initialCookie}");

        using HttpResponseMessage replayResponse = await client.SendAsync(replayRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, replayResponse.StatusCode);
        AssertCookieCleared(replayResponse, "eshop_rt");

        using HttpRequestMessage logoutRequest = new(HttpMethod.Post, "/api/v1/auth/logout");
        logoutRequest.Headers.Add("Cookie", $"eshop_rt={rotatedCookie}");

        using HttpResponseMessage logoutResponse = await client.SendAsync(logoutRequest);

        Assert.Equal(HttpStatusCode.OK, logoutResponse.StatusCode);
        AssertCookieCleared(logoutResponse, "eshop_rt");

        using HttpRequestMessage postLogoutRefresh = new(HttpMethod.Post, "/api/v1/auth/refresh");
        postLogoutRefresh.Headers.Add("Cookie", $"eshop_rt={rotatedCookie}");

        using HttpResponseMessage postLogoutResponse = await client.SendAsync(postLogoutRefresh);

        Assert.Equal(HttpStatusCode.Unauthorized, postLogoutResponse.StatusCode);
        AssertCookieCleared(postLogoutResponse, "eshop_rt");
    }

    private static string ExtractCookieValue(HttpResponseMessage response, string cookieName)
    {
        Assert.True(
            response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? setCookieHeaders),
            $"回應缺少 Set-Cookie 標頭：{cookieName}");

        string prefix = $"{cookieName}=";
        string? matchedHeader = setCookieHeaders.FirstOrDefault(
            header => header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

        Assert.NotNull(matchedHeader);
        Assert.Contains("httponly", matchedHeader, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", matchedHeader, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/v1/auth", matchedHeader, StringComparison.OrdinalIgnoreCase);

        string cookiePair = matchedHeader.Split(';')[0];

        return cookiePair[prefix.Length..];
    }

    private static void AssertCookieCleared(HttpResponseMessage response, string cookieName)
    {
        Assert.True(
            response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? setCookieHeaders),
            $"回應缺少清除 Cookie 的 Set-Cookie 標頭：{cookieName}");

        string prefix = $"{cookieName}=";
        string? matchedHeader = setCookieHeaders.FirstOrDefault(
            header => header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

        Assert.NotNull(matchedHeader);
        Assert.StartsWith($"{prefix};", matchedHeader, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("1970", matchedHeader, StringComparison.Ordinal);
    }

    private static void AssertSecurityHeaders(HttpResponseMessage response)
    {
        AssertHeaderValue(response, "X-Content-Type-Options", "nosniff");
        AssertHeaderValue(response, "X-Frame-Options", "DENY");
        AssertHeaderValue(response, "Referrer-Policy", "strict-origin-when-cross-origin");
        AssertHeaderValue(response, "Permissions-Policy", "geolocation=(), microphone=(), camera=()");
        AssertHeaderValue(response, "Content-Security-Policy", "default-src 'none'; frame-ancestors 'none'");
    }

    private static void AssertHeaderValue(HttpResponseMessage response, string headerName, string expectedValue)
    {
        Assert.True(
            response.Headers.TryGetValues(headerName, out IEnumerable<string>? values),
            $"回應缺少必要安全標頭：{headerName}");

        Assert.Equal(expectedValue, Assert.Single(values));
    }
}
