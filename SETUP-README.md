# NopCommerce Development Setup

## Configuration Lifecycle (How NopCommerce Works)

NopCommerce uses a **two-phase configuration process**:

### Phase 1: Bootstrap (Uses dataSettings.json)

1. You create `App_Data/dataSettings.json` with your database connection
2. Run `dotnet run`
3. NopCommerce reads `dataSettings.json` to connect to database

### Phase 2: Runtime (Auto-generates final config)

1. NopCommerce merges all `appsettings*.json` files based on environment
2. Creates final `App_Data/appsettings.json` with complete configuration
3. **Deletes** `dataSettings.json` (no longer needed)
4. Application runs using the merged configuration

## Quick Setup for New Developers

### 1. Database Configuration

```bash
# Copy the template
cp App_Data/dataSettings.example.json App_Data/dataSettings.json

# Edit with your database details
nano App_Data/dataSettings.json
```

### 2. Set Environment

```bash
export ASPNETCORE_ENVIRONMENT=Local
```

### 3. Run Application

```bash
dotnet build src/NopCommerce.sln
dotnet run --project src/Presentation/Nop.Web/Nop.Web.csproj
```

## Configuration Files

### Tracked in Git ✅

- `appsettings.json` - Base configuration
- `appsettings.Development.json` - Dev team settings
- `appsettings.Production.json` - Production template
- `appsettings.Local.json` - Local development overrides
- `App_Data/dataSettings.example.json` - Database connection template

### NOT Tracked ❌ (Generated/Personal)

- `App_Data/dataSettings.json` - Your personal database config (temporary)
- `App_Data/appsettings.json` - Auto-generated final config
- `App_Data/installedPlugins.json` - Runtime plugin cache
- `App_Data/plugins.json` - Runtime plugin state

## Database Examples

### MySQL

```json
{
  "DataProvider": "mysql",
  "DataConnectionString": "Server=localhost;User ID=myuser;Password=mypass;Database=nopcommerce_dev;Allow User Variables=True;Use XA Transactions=False"
}
```

### SQL Server

```json
{
  "DataProvider": "sqlserver",
  "DataConnectionString": "Data Source=localhost,1433;Initial Catalog=nopcommerce_dev;User ID=sa;Password=MyPass123!;Trust Server Certificate=true"
}
```

### PostgreSQL

```json
{
  "DataProvider": "postgresql",
  "DataConnectionString": "Host=localhost;Database=nopcommerce_dev;Username=postgres;Password=mypass"
}
```

## Troubleshooting

### "Configuration value 'DataProvider' error"

- Check `App_Data/dataSettings.json` exists and has valid JSON
- Verify database connection details are correct
- Test database connectivity: `mysql -h host -u user -p database`

### "Could not find path" errors

- Run: `mkdir -p App_Data/{Localization/Installation,DataProtection,Temp,Logs}`

### Changes not reflecting

- Delete `App_Data/appsettings.json` and restart
- NopCommerce will regenerate it with current settings

## Environment Priority (Highest to Lowest)

1. `App_Data/appsettings.json` (auto-generated final config)
2. `appsettings.{ASPNETCORE_ENVIRONMENT}.json`
3. `appsettings.json`
4. Environment variables
5. Default values

## First Time Setup Checklist

- [ ] Copy `dataSettings.example.json` to `dataSettings.json`
- [ ] Update database connection in `dataSettings.json`
- [ ] Set `export ASPNETCORE_ENVIRONMENT=Local`
- [ ] Run `dotnet run`
- [ ] Verify `App_Data/appsettings.json` was auto-generated
- [ ] Confirm `dataSettings.json` was deleted (this is normal!)
- [ ] Access `https://localhost:5001`

## Key Understanding

🔑 **dataSettings.json is temporary** - it's only used to bootstrap the application, then gets deleted.

🔑 **appsettings.Local.json is permanent** - your environment-specific overrides that persist.

🔑 **App_Data/appsettings.json is auto-generated** - never edit this file manually.
