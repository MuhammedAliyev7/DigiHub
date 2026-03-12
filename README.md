# DigiHub

DigiHub is a starter **computer store + PC builder** backend scaffold built with an Onion/Clean Architecture layout.
It is designed around the following modules:

- Product catalog (laptops, desktops, components, monitors, accessories, bags)
- Brands / manufacturers
- Community PC builds
- Bottleneck calculator (CPU/GPU compatibility idea)
- PSU calculator
- Product discounts
- Product questions/answers (including optional AI answers later)

## Architecture

```text
DigiHub.sln
src/
  DigiHub.Domain
  DigiHub.Application
  DigiHub.Infrastructure
  DigiHub.API
tests/
  DigiHub.UnitTests
```

## Notes

- This archive is a **starter scaffold** created in the current environment.
- It was **not restored or built here**.
- 3D PC builder is treated as a **frontend concern**; backend stores build data and compatibility logic.

## Suggested local setup

```bash
dotnet restore
dotnet ef migrations add InitialCreate --project src/DigiHub.Infrastructure --startup-project src/DigiHub.API
dotnet ef database update --project src/DigiHub.Infrastructure --startup-project src/DigiHub.API
dotnet run --project src/DigiHub.API
```
