# AutoCheck.ConsoleApp — Motor de Vistoria Veicular

## 🎯 Objetivo do sistema

Trata-se de uma engine via Console Application em C# que recebe a inspeção técnica de um veículo, aplica as regras do Checklist de Vistoria, calcula a pontuação final de aproveitamento, classifica a situação do veículo e emite um relatório detalhado com os serviços recomendados para a oficina.

## 🚀 Como executar

Pré-requisitos: [.NET SDK 8.0](https://dotnet.microsoft.com/download) ou superior instalado.

```bash
# Clone o repositório
git clone https://github.com/marlonlabas/autocheck-dotnet.git

# Entre na pasta do projeto
cd autocheck-dotnet/src/AutoCheck.ConsoleApp

# Execute a aplicação
dotnet run
```

Ao rodar, o menu principal será exibido no terminal com as opções de cadastrar uma nova vistoria (1), ver o relatório das vistorias já realizadas (2) ou sair (0).

## 🧮 Regras de negócio

**Pontuação por item.** Cada item do checklist recebe uma nota conforme o status avaliado pelo técnico:

| Status  | Pontos |
|---------|--------|
| Bom     | 10     |
| Regular | 5      |
| Ruim    | 0      |

**Percentual de aprovação.** Calculado como (pontuação obtida ÷ pontuação máxima possível) × 100, onde a pontuação máxima é sempre `quantidade de itens × 10`.


**Classificação final:**

| Percentual | Classificação              |
|------------|-----------------------------|
| 90% – 100% | Aprovado com Excelência    |
| 60% – 89%  | Aprovado com Apontamentos  |
| 0% – 59%   | Reprovado na Vistoria      |

## 🏗️ Estrutura do projeto

autocheck-dotnet/
├── src/
│   └── AutoCheck.ConsoleApp/
│       ├── Program.cs
│       ├── Models/
│       │   ├── ItemVistoria.cs
│       │   ├── Veiculo.cs
│       │   ├── Carro.cs
│       │   ├── Moto.cs
│       │   └── Caminhao.cs
│       ├── Services/
│       │   └── MotorVistoria.cs
│       └── AutoCheck.ConsoleApp.csproj
├── README.md
