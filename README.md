# Boilerplate de Microsserviço .NET 8 - OrderService.API

![.NET](https://img.shields.io/badge/.NET-8-blueviolet)
![C#](https://img.shields.io/badge/C%23-12-blue)
![Status](https://img.shields.io/badge/status-pronto%20para%20produção-brightgreen)
![Licença](https://img.shields.io/badge/licença-MIT-lightgrey)

Este repositório contém um boilerplate robusto e opinativo para a construção de microsserviços modernos, leves e escaláveis com .NET 8. Ele foi projetado para ser executado em contêineres e orquestrado em um cluster Kubernetes, seguindo as melhores práticas de mercado como Clean Architecture, DDD, CQRS e observabilidade completa.

O objetivo é fornecer uma base sólida e pronta para produção, acelerando o desenvolvimento de novas APIs ao mesmo tempo que garante alta qualidade de código, manutenibilidade e escalabilidade.

---

## 🚀 Principais Características

* **.NET 8 & C# 12:** Construído sobre a mais recente plataforma LTS do .NET, utilizando os recursos mais modernos da linguagem.
* **Clean Architecture & DDD:** Separação clara de responsabilidades com o domínio no centro, garantindo um código testável e de fácil manutenção.
* **CQRS com MediatR:** Segregação de comandos (escrita) e consultas (leitura) para melhor escalabilidade e clareza de intenção.
* **Minimal APIs:** Endpoints leves, rápidos e com baixo acoplamento, sem a verbosidade do MVC tradicional.
* **Observabilidade de Ponta a Ponta:**
    * **Logging Estruturado com Serilog:** Logs em formato JSON para o console, prontos para serem coletados em ambientes como Kubernetes.
    * **Tracing e Métricas com OpenTelemetry:** Monitoria completa e distribuída, seguindo os padrões da CNCF.
    * **Correlation ID & Trace ID:** Todos os logs são enriquecidos automaticamente com IDs de correlação e de trace, permitindo rastreabilidade completa de cada requisição.
* **Eventos de Domínio Desacoplados:** Utiliza o `DbContext` como despachante para garantir que a camada de Domínio permaneça pura e que os eventos só sejam disparados após o sucesso da transação principal.
* **Idempotência para Operações de Escrita:** Middleware que utiliza Redis para garantir que operações `POST` não sejam processadas duas vezes em caso de retentativas de rede.
* **Padrão Result:** Uso robusto do Result Pattern para tratar erros de negócio de forma explícita, sem o uso excessivo de exceções para controle de fluxo.
* **Health Checks Detalhados:** Endpoint `/health` que valida a saúde da aplicação e de suas dependências críticas (Banco de Dados MySQL e Cache Redis).
* **Docker e VS Code:** Ambiente de desenvolvimento e depuração totalmente containerizado com Docker Compose e VS Code, proporcionando uma experiência "F5" para iniciar e depurar.
* **Estratégia de Migração Segura:** Fluxo de trabalho definido para aplicar migrações de banco de dados em produção de forma segura, através da geração de scripts SQL.
* **Versionamento de API:** Suporte nativo para versionamento de endpoints, essencial para a evolução de microsserviços.

---

## 🏛️ Arquitetura

O projeto segue os princípios da **Clean Architecture**, garantindo que as dependências fluam sempre em direção ao centro (Domínio).

```

\+------------------+      +--------------------+      +-----------------------+      +---------------+
|   Presentation   | ---\> |   Infrastructure   | ---\> |      Application      | ---\> |     Domain    |
| (OrderService.Api) |      | (OrderService.Infra) |      | (OrderService.App)    |      | (OrderService) |
\+------------------+      +--------------------+      +-----------------------+      +---------------+

````

* **`Domain`**: O coração da aplicação. Contém as entidades de negócio, agregados, value objects, erros de domínio e a lógica de negócio mais pura. Não depende de nenhuma outra camada.
* **`Application`**: Orquestra os casos de uso através de comandos e queries (CQRS). Contém a lógica da aplicação, validações e contratos de dados (DTOs). Depende apenas do Domínio.
* **`Infrastructure`**: Contém as implementações das abstrações definidas em camadas mais internas. É aqui que o acesso ao banco de dados (EF Core), serviços de cache (Redis), e outras preocupações técnicas são implementadas. Depende da Aplicação.
* **`Presentation` (Api)**: O ponto de entrada da aplicação. Expõe os endpoints (Minimal APIs), configura o pipeline de middlewares e a injeção de dependência. É a camada mais externa.

---

## 🛠️ Tecnologias Utilizadas

* **Framework:** .NET 8, ASP.NET Core 8
* **Banco de Dados:** Entity Framework Core 8 com MySQL
* **Cache:** Redis
* **Padrões:** CQRS (MediatR), Clean Architecture, DDD, Result Pattern
* **Validação:** FluentValidation
* **Logging:** Serilog
* **Observabilidade:** OpenTelemetry
* **API:** Minimal APIs, Swagger (OpenAPI), Versionamento de API
* **Ambiente Dev:** Docker, Docker Compose

---

## ⚙️ Como Configurar e Executar

### Pré-requisitos
* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* [Docker Desktop](https://www.docker.com/products/docker-desktop/)
* **Para Depuração:** [Visual Studio Code](https://code.visualstudio.com/) com as extensões **C# Dev Kit** e **Docker**.

### Passo 1: Configurar o Ambiente de Desenvolvimento

1.  **Clone o repositório.**
2.  **Gere o certificado de desenvolvimento local (se ainda não o fez):** Este passo é necessário para que o Kestrel possa servir HTTPS dentro do contêiner. Execute no seu terminal:
    ```bash
    dotnet dev-certs https -ep ${HOME}/.aspnet/https/aspnetapp.pfx -p YourCertPassword
    dotnet dev-certs https --trust
    ```
3.  **Inicie os contêineres (API, MySQL, Redis):** Na raiz do projeto, use o Docker Compose.
    ```bash
    docker-compose up -d --build
    ```
    Isso irá construir a imagem da API e iniciar todos os serviços em segundo plano.

### Passo 2: Depurando a Aplicação com VS Code

1.  Abra a pasta do projeto no VS Code.
2.  Vá para a aba "Run and Debug" (Executar e Depurar) no menu lateral.
3.  Selecione a configuração **".NET Core Launch (Docker)"** no menu suspenso.
4.  Pressione **F5**.

O VS Code irá orquestrar todo o processo: iniciará os contêineres (se ainda não estiverem rodando), anexará o depurador e abrirá seu navegador quando a API estiver pronta. Você pode colocar breakpoints no seu código C# e depurar normalmente.

---

## 🗄️ Estratégia de Migração de Banco de Dados

A aplicação usa o Entity Framework Core para gerenciar o esquema do banco de dados. O fluxo de trabalho difere entre desenvolvimento e produção para garantir segurança e controle.

### Ambiente de Desenvolvimento

Para aplicar migrações rapidamente no seu ambiente local (após os contêineres estarem rodando), use o comando `database update`:
```bash
dotnet ef database update --project src/OrderService.Infrastructure --startup-project src/OrderService.Api
````

### Ambiente de Produção (Fluxo Seguro)

Para produção, **nunca** aplique migrações diretamente pela aplicação. Siga este fluxo seguro:

1.  **Crie a Migração:** Após alterar suas entidades, crie o arquivo de migração normalmente.

    ```bash
    dotnet ef migrations add NomeDaSuaMigracao --project src/OrderService.Infrastructure
    ```

2.  **Gere o Script SQL:** Em vez de aplicar, gere um script SQL a partir da migração.

    ```bash
    dotnet ef migrations script --project src/OrderService.Infrastructure --output ./docs/migrations/script.sql
    ```

    Isso cria um arquivo `.sql` na pasta `docs/migrations` do seu projeto.

3.  **Revise e Aprove:** O script SQL gerado deve ser revisado (por um DBA ou líder técnico) e commitado no controle de versão.

4.  **Execute em Produção:** O script SQL é executado de forma controlada no banco de dados de produção, como parte do seu processo de deploy e, idealmente, durante uma janela de manutenção. Isso garante que a aplicação em produção não precise de permissões para alterar o esquema do banco, aumentando a segurança.

-----

## ✨ Funcionalidades Chave em Detalhe

### Observabilidade

Todos os logs são escritos no console em formato JSON e enriquecidos automaticamente com `CorrelationId` (para rastrear uma requisição de negócio) e `TraceId`/`SpanId` (do OpenTelemetry, para rastreabilidade distribuída). Isso permite uma visão completa do ciclo de vida de uma requisição em ferramentas como Jaeger, Grafana e Loki.

### Idempotência

Para previnir a criação de recursos duplicados, os endpoints `POST` suportam um header `Idempotency-Key`.

```
POST /api/v1/orders
Idempotency-Key: f3a7a4a2-8c4d-4f1e-9f3a-7a4a28c4d4f1
Content-Type: application/json

{ ... corpo do pedido ... }
```

A primeira requisição com esta chave será processada. Requisições subsequentes com a mesma chave dentro de 24 horas receberão a resposta original (armazenada no Redis) sem reprocessar a lógica de negócio.

### Eventos de Domínio

O sistema utiliza um padrão de eventos de domínio totalmente desacoplado. Quando uma entidade de domínio (Agregado) gera um evento (ex: `OrderCreatedEvent`), ele é coletado pelo `DbContext`. Apenas após a transação ser salva com sucesso no banco, os eventos são despachados para o MediatR. Isso garante consistência transacional e um domínio puro, sem dependências de frameworks.

-----

## 🧪 Executando os Testes

Para rodar todos os testes da solução, execute o seguinte comando na raiz do projeto:

```bash
dotnet test --settings .runsettings
```

-----

## 🤝 Contribuição

Sinta-se à vontade para abrir issues ou pull requests. Toda contribuição é bem-vinda\!

## 📜 Licença

Este projeto está sob a licença MIT.