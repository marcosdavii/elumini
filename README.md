# CDB Investment Simulator

Simulador de investimento CDB com:
- Front-end Angular (`CdbInvestment.Frontend`)
- Back-end Web API (`CdbInvestment.Api`)
- Camada de regras (`CdbInvestment.Domain`)
- Testes unitarios (`CdbInvestment.Tests`)

## Decisoes de arquitetura

- Dominio separado da API para garantir testabilidade.
- `CdbCalculator` implementa `ICdbCalculator` e depende de `ITaxRateProvider` (DIP/SOLID).
- Regra de aliquota isolada em `CdbTaxRateProvider` (SRP).
- Front-end usa `environment` para URL da API, sem endpoint hardcoded.

## Regras de negocio implementadas

- Entrada:
  - `InitialValue` deve ser maior que `0`
  - `Months` deve ser maior que `1`
- Calculo bruto (juros compostos mes a mes):
  - `CDI = 0.009`
  - `TB = 1.08`
  - `valor = valor * (1 + (CDI * TB))` repetido por `N` meses
- Imposto sobre rendimento:
  - ate 6 meses: `22.5%`
  - ate 12 meses: `20%`
  - ate 24 meses: `17.5%`
  - acima de 24 meses: `15%`
- Calculo liquido:
  - `rendimento = bruto - inicial`
  - `imposto = rendimento * aliquota`
  - `liquido = bruto - imposto`

## Estrutura

- `CdbInvestment.slnx`
- `CdbInvestment.Api`
- `CdbInvestment.Domain`
- `CdbInvestment.Tests`
- `CdbInvestment.Frontend`

## Pre-requisitos

- .NET SDK 8.0+
- Node.js 20+
- npm 10+

## Como executar a API

```powershell
dotnet restore CdbInvestment.slnx
dotnet run --project .\CdbInvestment.Api\CdbInvestment.Api.csproj
```

Endpoint:
- `POST https://localhost:7260/api/cdb/calculate`

Exemplo de payload:

```json
{
  "initialValue": 1000.00,
  "months": 12
}
```

## Como executar o Angular

```powershell
cd .\CdbInvestment.Frontend
npm install
npm start
```

Aplicacao: `http://localhost:4200`

## Como executar os testes

```powershell
dotnet test CdbInvestment.slnx --collect:"XPlat Code Coverage"
```

## Cobertura de testes

- Cobertura da camada logica (`CdbInvestment.Domain`): `95.71%` de linhas
- Relatorio gerado em `CdbInvestment.Tests\TestResults\...\coverage.cobertura.xml`

## Observacao de plataforma

Nesta implementacao a API foi entregue em ASP.NET Core (`net8.0`) para execucao via CLI.
Se voce precisar estritamente de .NET Framework 4.7.2 (Web API classica), a camada de dominio e os testes ja estao isolados e podem ser reaproveitados sem alterar regra de negocio.
