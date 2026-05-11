using System.Net;
using System.Net.Http.Json;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;

namespace OnOffboardingApp.Client.Services;

public class OnboardingApiClient
{
    private readonly HttpClient _http;

    public OnboardingApiClient(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("ApiAuth");
    }

    public async Task<UserResponse?> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<UserResponse>("api/auth/me", cancellationToken);
    }

    /// <summary>Managers: employees in their department. Admins: all employees, or filter by <paramref name="department"/>.</summary>
    public async Task<List<UserResponse>?> GetCaseEmployeeOptionsAsync(
        string? department = null,
        CancellationToken cancellationToken = default)
    {
        var q = string.IsNullOrWhiteSpace(department) ? "" : $"?department={Uri.EscapeDataString(department)}";
        return await _http.GetFromJsonAsync<List<UserResponse>>($"api/users/case-employee-options{q}", cancellationToken);
    }

    public async Task<List<UserResponse>?> GetCaseAdminOptionsAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<UserResponse>>("api/users/case-admin-options", cancellationToken);
    }

    public async Task<DashboardResponse?> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<DashboardResponse>("api/dashboard", cancellationToken);
    }

    public async Task<List<CaseResponse>?> GetCasesAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<CaseResponse>>("api/cases", cancellationToken);
    }

    public async Task<CaseResponse?> GetCaseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"api/cases/{id}", cancellationToken);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CaseResponse>(cancellationToken: cancellationToken);
    }

    public async Task<CaseResponse?> CreateCaseAsync(CreateCaseRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("api/cases", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CaseResponse>(cancellationToken: cancellationToken);
    }

    public async Task<bool> UpdateCaseAsync(int id, UpdateCaseRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"api/cases/{id}", request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    /// <summary>Deletes a case. Managers may only delete cases they created; admins may delete any.</summary>
    public async Task<(bool Success, string? ErrorMessage)> DeleteCaseAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _http.DeleteAsync($"api/cases/{id}", cancellationToken);
        if (response.IsSuccessStatusCode)
            return (true, null);
        if (response.StatusCode == HttpStatusCode.Forbidden)
            return (false, "You can only delete cases you created.");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return (false, "Case not found.");
        return (false, "Could not delete the case.");
    }

    public async Task<List<UserResponse>?> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<UserResponse>>("api/users", cancellationToken);
    }

    public async Task<UserResponse?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"api/users/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserResponse>(cancellationToken: cancellationToken);
    }

    /// <summary>Catalog resource IDs still granted to the user (offboarding default selection).</summary>
    public async Task<List<int>?> GetActiveResourceIdsForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<int>>($"api/users/{userId}/active-resource-ids", cancellationToken);
    }

    public async Task<bool> UpdateUserAdminFieldsAsync(int id, AdminUpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"api/users/{id}", request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<ResourceResponse>?> GetResourcesAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<ResourceResponse>>("api/resources", cancellationToken);
    }

    public async Task<List<ResourceResponse>?> GetMyResourcesAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<ResourceResponse>>("api/resources/my", cancellationToken);
    }

    public async Task<ResourceResponse?> GetMyResourceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _http.GetAsync($"api/resources/my/{id}", cancellationToken);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ResourceResponse>(cancellationToken: cancellationToken);
    }

    public async Task<List<CaseResourceResponse>?> GetCaseResourcesByCaseAsync(int caseId, CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<CaseResourceResponse>>($"api/caseresources/by-case/{caseId}", cancellationToken);
    }

    public async Task<List<PendingQueueItemResponse>?> GetPendingQueueAsync(CancellationToken cancellationToken = default)
    {
        return await _http.GetFromJsonAsync<List<PendingQueueItemResponse>>("api/caseresources/pending-queue", cancellationToken);
    }

    public async Task<CaseResourceResponse?> CreateCaseResourceAsync(CreateCaseResourceRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("api/caseresources", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CaseResourceResponse>(cancellationToken: cancellationToken);
    }

    public async Task<bool> UpdateCaseResourceAsync(int id, UpdateCaseResourceRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PutAsJsonAsync($"api/caseresources/{id}", request, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteCaseResourceAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _http.DeleteAsync($"api/caseresources/{id}", cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
