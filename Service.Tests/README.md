# Service.Tests

Dieser Test validiert den Export-Zeitfilter von `ExportService`.

## Test ausfuehren

```powershell
dotnet test D:\Entwicklung\Projekte\FWG\Code\Export\Service.Tests\Service.Tests.csproj
```

## Was wird geprueft

- Nur Messungen des angeforderten lokalen Kalendertags werden exportiert.
- Messungen von Vortag und Folgetag werden verworfen.
- Der angeforderte Tag wird bei jedem Persistence-Aufruf korrekt uebergeben.

