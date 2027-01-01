# GameMapStorage — Agent Instructions

## Quick Commands
- Build: `dotnet build GameMapStorage.sln --no-incremental`
- Test: `dotnet test GameMapStorage.sln --no-build`

## Solution Layout
| Project | Role |
| :--- | :--- |
| `GameMapStorageWebSite` | ASP.NET Core web application hosting map tiles and API |
| `GameMapStorageWebSite.Tests` | xUnit tests for the web site |
| `Pmad.GameMapStorage.Client` | Reusable client NuGet library |
| `Pmad.GameMapStorage.Client.Tests` | xUnit + `WebApplicationFactory` integration tests |
| `GameMapStorageStaticMirrorBuilder` | CLI utility for static mirror publishing |
| `SvgImageGenerator` | SVG image generation utility |

All projects currently target `net8.0` (scheduled for `.NET 10` LTS migration).

## Key Constraints
- **Iframe embedding:** Do **not** introduce global `X-Frame-Options: DENY`/`SAMEORIGIN` or restrictive CSP `frame-ancestors`. Keep cross-site iframe auth cookies compatible (`SameSite=None; Secure`, `CookieSecurePolicy.Always`).
- **Data Protection:** Do not hardcode `/var/www/aspnet-keys`; prefer configurable `DataProtection:KeysDirectory` with `.SetApplicationName(...)`.
- **Secrets:** Never commit real keys or credentials into `appsettings.json` or setup scripts.
- **CI Versioning:** Use plain `v*` git-tag versioning in GitHub Actions (no `nbgv` / `version.json`).
