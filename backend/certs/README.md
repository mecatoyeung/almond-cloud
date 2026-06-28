# Development certificate for Docker HTTPS

Place your development certificate at:

- `backend/certs/aspnetapp.pfx`

Generate one from the repo root with:

```powershell
dotnet dev-certs https -ep backend/certs/aspnetapp.pfx -p Aa123456
```
