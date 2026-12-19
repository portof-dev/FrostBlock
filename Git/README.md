# 🧊 FrostBlock — Aplicativo de Auto-Controle e Foco

> **Em desenvolvimento** — Projeto de portfólio focado em arquitetura limpa, boas práticas de Back-end (.NET), Banco de Dados Relacional (PostgreSQL) e Segurança da Informação (AppSec).

## 🎯 Sobre o Projeto
O **FrostBlock** é uma aplicação para gerenciamento de foco e auto-controle que permite cadastrar sites e aplicativos para bloqueio, configurar horários de restrição (como expediente ou estudos) e iniciar sessões de foco com proteção contra desativação acidental ou sabotagem.

## 📊 Metodologia
O FrostBlock usa **Scrumban** (fluxo contínuo do Kanban + cadência do Scrum), com WIP limitado,
classes de serviço e métricas de fluxo. O guia completo está em [`docs/scrumban.md`](../docs/scrumban.md).

## 🛠️ Tecnologias Utilizadas
- **Back-end:** C# / .NET 10 (ASP.NET Core Web API)
- **Banco de Dados:** PostgreSQL + Entity Framework Core *(em breve)*
- **Front-end:** HTML5, CSS3 e JavaScript *(em breve)*
- **Segurança:** Autenticação JWT, Hash de senhas e controle de acesso por usuário *(em breve)*

## 📁 Estrutura do Repositório
```text
├── FrostBlock/   # API Back-end em ASP.NET Core (.NET 10)
└── README.md     # Documentação do projeto
```

## 🚀 Como Executar Localmente
Pré-requisitos: .NET 10 SDK e PostgreSQL rodando localmente.

1. A connection string **não fica no repositório**. Configure no cofre local (`user-secrets`):
```bash
dotnet user-secrets init --project FrostBlock
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sua-connection-string>" --project FrostBlock
```
2. Restaure as dependências e rode a API:
```bash
dotnet run --project FrostBlock
```
