# Service.Tests

Dieser Test validiert den Export-Zeitfilter von `ExportService`.

## Test ausfuehren

```powershell
dotnet test .\Service.Tests\Service.Tests.csproj
```

## Was wird geprueft

- Nur Messungen des angeforderten lokalen Kalendertags werden exportiert.
- Messungen von Vortag und Folgetag werden verworfen.
- Der angeforderte Tag wird bei jedem Persistence-Aufruf korrekt uebergeben.
- Der Intervall-Export uebergibt Zeitraum und gewaehlte Aufloesung an die Persistenz-API.
- Intervallmesswerte der exportfaehigen Geraete werden als Excel-Zeilen ausgegeben.
