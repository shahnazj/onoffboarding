# Microsoft Entra ID setup (this app)

You need **two** Entra ID (Azure AD) app registrations: one for the **API**, one for the **Blazor WebAssembly (SPA)** client. Then you define **three app roles** and assign test users.

---

## 1. Register the API app

1. In [Microsoft Entra admin center](https://entra.microsoft.com) go **Identity** → **Applications** → **App registrations** → **New registration**.
2. Name: e.g. `OnOffboarding API`. Supported account types: your org only (or as needed). **Do not** add a redirect URI here (daemon / web API).
3. After creation, note:
   - **Application (client) ID** → this is the API’s client ID.
   - **Directory (tenant) ID** → your tenant ID.

### Application ID URI and scope

1. **Expose an API** → **Set** next to Application ID URI. Use  
   `api://<API_APPLICATION_CLIENT_ID>`  
   (same GUID as the API app’s client ID).
2. **Add a scope**:
   - Scope name: `access_as_user`
   - Who can consent: Admins and users
   - State: **Enabled**
   - Full value will be: `api://<API_APPLICATION_CLIENT_ID>/access_as_user`

### App roles (Employee, Manager, Admin)

1. **App roles** → **Create app role** (repeat three times).

| Display name | Allowed member types | Value   | Description        |
|-------------|-------------------------|---------|--------------------|
| Employee    | Users/Groups            | Employee | Standard employee |
| Manager     | Users/Groups            | Manager  | Manager           |
| Admin       | Users/Groups            | Admin    | Administrator     |

2. Save each role. The **Value** must match exactly: `Employee`, `Manager`, `Admin` (same as API policies in `Program.cs`).

### API `appsettings`

In `OnOffboardingApp.API/appsettings.json` (or **User Secrets** in development), set:

```json
"AzureAd": {
  "Instance": "https://login.microsoftonline.com/",
  "Domain": "yourtenant.onmicrosoft.com",
  "TenantId": "<DIRECTORY_TENANT_ID>",
  "ClientId": "<API_APPLICATION_CLIENT_ID>",
  "Audience": "api://<API_APPLICATION_CLIENT_ID>",
  "CallbackPath": "/signin-oidc"
}
```

- **Audience** must match the token’s audience (usually your Application ID URI, e.g. `api://...`).

---

## 2. Register the SPA (Blazor WASM)

1. **New registration** → Name: e.g. `OnOffboarding Client`. Accounts: same as API.
2. **Authentication** → **Add a platform** → **Single-page application**.
3. Add **Redirect URIs** (adjust ports to match your `launchSettings.json`):

   - `https://localhost:7083/authentication/login-callback`
   - `http://localhost:5213/authentication/login-callback` (optional, if you use HTTP only)

4. **Implicit grant and hybrid flows**: enable **ID tokens** (and access tokens if the portal suggests it for your scenario).

### API permissions for the SPA

1. **API permissions** → **Add a permission** → **My APIs** → select **OnOffboarding API**.
2. **Delegated permissions** → choose `access_as_user` → **Add**.
3. **Grant admin consent** for your tenant (button at top), if you have rights.

### Client `wwwroot/appsettings.json`

In `OnOffboardingApp.Client/wwwroot/appsettings.json`:

```json
{
  "ApiBaseUrl": "http://localhost:5238",
  "AzureAd": {
    "Authority": "https://login.microsoftonline.com/<YOUR_TENANT_ID>",
    "ClientId": "<SPA_APPLICATION_CLIENT_ID>",
    "ApiScope": "api://<API_APPLICATION_CLIENT_ID>/access_as_user"
  }
}
```

- **Authority** uses the **same tenant** as the API (directory tenant ID).
- **ClientId** is the **SPA** app’s client ID (not the API’s).
- **ApiScope** is the full scope string from **Expose an API**.

---

## 3. Create three sample users and assign roles

1. **Identity** → **Users** → **New user** (or use existing test users). Create e.g.:

   - `employee.sample@yourdomain.com`
   - `manager.sample@yourdomain.com`
   - `admin.sample@yourdomain.com`

2. **Enterprise applications** → open the **API** app (search by API app name).
3. **Users and groups** → **Add user/group** → pick each user and assign **one** app role:
   - Employee user → role **Employee**
   - Manager user → role **Manager**
   - Admin user → role **Admin**

Role claims appear in the access token as `roles` (used by `RequireRole("Employee")` etc. on the API).

---

## 4. Run locally

1. Start the API (`OnOffboardingApp.API`) so it matches `ApiBaseUrl`.
2. Start the Blazor client, open the printed URL (e.g. `https://localhost:7083`).
3. Use **Login** in the nav → Microsoft sign-in → pick one of the three users.
4. Calls from `OnboardingApiClient` send the **Entra access token** for `access_as_user` to the API.

---

## 5. Protecting API endpoints with roles

Policies are already registered in `Program.cs`: `Employee`, `Manager`, `Admin`.

Example:

```csharp
[Authorize(Policy = "Admin")]
[HttpDelete("{id}")]
public async Task<ActionResult> Delete(int id, ...) { ... }
```

Add `[Authorize]` or policy attributes when you are ready to require sign-in and roles.

---

## 6. Authorization matrix (this codebase)

App role **values** in Entra must be exactly: `Employee`, `Manager`, `Admin`.

| Area | Employee | Manager | Admin |
|------|----------|---------|-------|
| Dashboard, cases (read), case detail (read), resources (read), case resources (read) | Yes | Yes | Yes |
| Create/update cases, edit case checklist (add/update/remove case resources) | No | Yes | Yes |
| Users list (read) | No | Yes | Yes |
| Create/update/delete users | No | No | Yes |
| Create/update/delete resource catalog | No | No | Yes |
| Delete case | No | No | Yes |

API policies in `Program.cs`: `AnyRole`, `ManagerOrAdmin`, `AdminOnly`, plus single-role policies. Blazor pages use `[Authorize(Roles = "...")]` and `AuthorizeView` to match.

## 7. Notes

- Sign-in is **MSAL + Entra** only. `GET api/auth/me` returns the SQL user profile for the signed-in Entra principal (`oid` claim).
- Do **not** commit real tenant IDs or client secrets into public repos; use **User Secrets** or Azure Key Vault for production.
