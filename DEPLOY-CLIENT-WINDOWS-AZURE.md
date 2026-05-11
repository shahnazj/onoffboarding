# Deploy Blazor WebAssembly client to Azure App Service (Windows)

Standalone Blazor WASM is **static files + IIS `web.config`**. **Linux** App Service ignores `web.config` and often expects a `dotnet` entry point, which leads to the **default Azure page**. Use a **Windows** Web App for the client.

---

## 1. Create a Windows App Service (from scratch)

### Azure Portal

1. **Create a resource** → **Web App**.
2. **Publish**: Web server.
3. **Runtime stack**: **.NET** (e.g. 9) — on **Windows** (not Linux).
4. **Operating System**: **Windows**.
5. Region / plan as you prefer (e.g. **B1** for tests).
6. Create.

### Or Azure CLI (adjust names / region)

List Windows .NET runtimes (pick the value that matches your SDK):

```bash
az webapp list-runtimes --os-type Windows | grep -i DOTNET
```

Example (replace `--runtime` with a value from that list, e.g. `dotnet:9`):

```bash
RG=onoff-rg
PLAN=onoff-client-plan
CLIENT_APP=onoff-client

az appservice plan create -g "$RG" -n "$PLAN" --sku B1 --is-linux false
az webapp create -g "$RG" -p "$PLAN" -n "$CLIENT_APP" --runtime "dotnet:9"
```

We did not used above commands. we used azure portal to create a windows app service and plan.
If `az webapp create` rejects the runtime string, use the **Portal** method above or copy the exact stack string from `az webapp list-runtimes`.

---

## 2. Build the zip (clean, every time)

From the `OnOffboardingApp` folder:

```bash
chmod +x scripts/build-client-zip-for-windows-app-service.sh
./scripts/build-client-zip-for-windows-app-service.sh
```

This runs `dotnet publish -c Release` into `artifacts/client-publish-windows/` and creates:

`artifacts/onoff-client-windows.zip`

The zip contains **`web.config` at the root** and a **`wwwroot/`** folder (required for the generated IIS rules).

---

## 3. Configure production URLs (before publish)

Edit `src/OnOffboardingApp.Client/wwwroot/appsettings.Production.json`:

- **`ApiBaseUrl`**: your live API base URL (no trailing slash), e.g. `https://onoff-api.azurewebsites.net`.
- **`AzureAd`**: `Authority`, SPA `ClientId`, and `ApiScope` must match your **Entra** SPA + API registration (see `ENTRA-ID-SETUP.md`).

Then run the build script again so those values are inside the published `wwwroot`.

Add the client’s HTTPS URL under the SPA app registration’s **Redirect URIs** (e.g. `https://<your-client-app>.azurewebsites.net/authentication/login-callback`).

---

## 4. Deploy the zip

```bash
az webapp deploy --resource-group <RG> --name <APP> --src-path artifacts/onoff-client-windows.zip --type zip
```

Restart the Web App if the site does not refresh.

---

## 5. Verify (if something still looks wrong)

1. **Kudu** (advanced tools): `https://<APP>.scm.azurewebsites.net` → **Debug console** → `site\wwwroot`  
   You should see **`web.config`** and a **`wwwroot`** folder with **`index.html`** inside it.
2. Open `https://<APP>.azurewebsites.net/` — the Blazor app should load (not the generic placeholder).
3. If you previously enabled **Run From Package** on this app, clear or align **Application settings** (`WEBSITE_RUN_FROM_PACKAGE`, etc.) with how you deploy; mixed modes can confuse startup.

---

## 6. API stays separate

Keep your **API** on its own Web App (Linux or Windows). Only the **Blazor client** needs **Windows + IIS** for this layout.

---

**Summary:** New **Windows** Web App → run **`scripts/build-client-zip-for-windows-app-service.sh`** → **`az webapp deploy`** the produced zip → set Entra redirect URIs and production `appsettings.Production.json`.
