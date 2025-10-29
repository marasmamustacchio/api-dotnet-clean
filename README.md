# ApiDotNetClean

![.NET](https://img.shields.io/badge/.NET-12-blue)
![C#](https://img.shields.io/badge/C%23-Language-green)

API .NET basata su **Clean Architecture**, progettata per essere modulare, testabile e pronta per integrazione con Docker e DevOps.

## Tecnologie

- .NET 12 / C#
- Clean Architecture
- Docker (preparato per containerizzazione)
- Analyzer Microsoft per qualità del codice

## Struttura del progetto
```
ApiDotNetClean/
│
├─ ApiDotNetClean.sln # Solution principale
├─ src/Api/ # Progetto API
├─ Directory.Build.props # Regole qualità codice condivise
├─ .editorconfig # Convenzioni di stile e naming
└─ README.md # Questo file
```

## Setup e avvio

1. Clona il repository:

	git clone <url-del-repo>
	cd api-dotnet-clean

2. Ripristina pacchetti e compila:
				
	dotnet restore
    dotnet build

3. Avvia l’API:
	
	dotnet run --project src/Api/Api.csproj

