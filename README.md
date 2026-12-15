# Agenda de contatos

CRUD de agenda (nome, e-mail e telefone) com API em .NET 10 e front em Vue 3 + PrimeVue.

O enunciado pedia algo simples, então mantive o escopo funcional pequeno e gastei o tempo no que costuma dar trabalho em sistema de verdade: regra de negócio no lugar certo, concorrência, segurança, mensageria confiável e testes.

## Como rodar

Há dois jeitos de rodar o projeto:

- **Tudo no Docker (recomendado):** um comando sobe banco, mensageria, API e front, e só exige o Docker instalado.
- **API e front na máquina:** só o banco e o RabbitMQ ficam no Docker. Serve para depurar ou alterar o código.

### Pré-requisitos

| Ferramenta | Versão | Quando é necessária |
| --- | --- | --- |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) (ou Docker Engine + Compose v2) | recente | sempre |
| [Git](https://git-scm.com/) | qualquer | para clonar o repositório |
| [SDK do .NET](https://dotnet.microsoft.com/download/dotnet/10.0) | 10.0 | só para rodar a API fora do Docker ou os testes de backend |
| [Node.js](https://nodejs.org/) | 24 | só para rodar o front fora do Docker ou os testes de front |

Com o Docker aberto, confira se ele responde:

```bash
docker version
docker compose version
```

### 1. Clonar o repositório

```bash
git clone https://github.com/rafaelnunes93/agenda-contatos.git
cd agenda-contatos
```

### 2. Subir tudo com Docker

Na raiz do projeto:

```bash
docker compose up -d --build
```

Na primeira vez esse comando baixa as imagens e compila a API e o front, o que leva alguns minutos. As próximas vezes são bem mais rápidas.

O compose sobe quatro containers, nesta ordem:

| Serviço | O que é | Porta na sua máquina |
| --- | --- | --- |
| `postgres` | PostgreSQL 17, o banco de dados | 5432 |
| `rabbitmq` | RabbitMQ 4 com painel de administração | 5672 (AMQP) e 15672 (painel) |
| `api` | API .NET 10 | 5080 |
| `web` | Front Vue servido pelo nginx, que também repassa `/api` para a API | 8080 |

A API só sobe depois que o Postgres e o RabbitMQ estiverem saudáveis. Ao iniciar, ela aplica as migrations e cria a conta de demonstração.

### 3. Conferir se subiu

```bash
docker compose ps
```

Os quatro serviços devem aparecer como `Up`, e `postgres` e `rabbitmq` também como `healthy`. Depois teste a API:

```bash
curl http://localhost:5080/health
```

A resposta esperada é `Healthy`. Se vier erro de conexão, espere alguns segundos: a API pode estar aplicando as migrations.

### 4. Usar a aplicação

| O quê | Endereço | Acesso |
| --- | --- | --- |
| Aplicação | http://localhost:8080 | `demo@agenda.dev` / `Demo@1234` |
| Swagger | http://localhost:5080/swagger | token JWT (veja abaixo) |
| Painel do RabbitMQ | http://localhost:15672 | `guest` / `guest` |

**Na aplicação:** a tela de login tem um botão que preenche a conta de demonstração, que já vem com contatos. Também dá para criar uma conta nova em "Criar conta"; ela começa com a agenda vazia, e cada conta só enxerga os próprios contatos.

**No Swagger:** as rotas de contatos exigem autenticação.

1. Abra `POST /api/v1/auth/login`, clique em **Try it out** e envie:
   ```json
   { "email": "demo@agenda.dev", "password": "Demo@1234" }
   ```
2. Copie o valor de `accessToken` da resposta.
3. Clique em **Authorize** no topo da página, cole o token e confirme.
4. Agora as rotas de `/api/v1/contacts` respondem normalmente.

**No RabbitMQ:** cada contato criado, alterado ou excluído gera uma mensagem na exchange `agenda.events`. Ela aparece na fila `agenda.contact-activity`, que tem um consumidor na própria API. Para ver o consumidor registrar a atividade:

```bash
docker compose logs -f api
```

### 5. Parar, reiniciar e zerar os dados

```bash
docker compose stop        # para os containers e mantém os dados
docker compose start       # sobe de novo
docker compose down        # remove os containers e mantém os dados do banco
docker compose down -v     # remove também o volume do banco: a próxima subida começa do zero
```

A conta de demonstração só é criada quando o banco está vazio. Se você apagou contatos dela e quer o estado inicial de volta, use `docker compose down -v` e suba de novo.

Depois de alterar o código, recompile as imagens com `docker compose up -d --build`.

### Porta ocupada

Se alguma porta já estiver em uso na sua máquina (comum com a 5432, quando já existe um Postgres instalado), o compose falha com `port is already allocated`. Dá para trocar a porta sem editar arquivos:

```bash
# Linux, macOS ou Git Bash
POSTGRES_PORT=5433 WEB_PORT=8081 docker compose up -d --build
```

```powershell
# PowerShell
$env:POSTGRES_PORT = "5433"; $env:WEB_PORT = "8081"; docker compose up -d --build
```

| Variável | Padrão | Para quê |
| --- | --- | --- |
| `POSTGRES_PORT` | 5432 | porta do Postgres |
| `RABBITMQ_PORT` | 5672 | porta AMQP do RabbitMQ |
| `RABBITMQ_UI_PORT` | 15672 | painel do RabbitMQ |
| `API_PORT` | 5080 | API e Swagger |
| `WEB_PORT` | 8080 | aplicação |
| `JWT_SECRET_KEY` | chave de exemplo | chave de assinatura do JWT (mínimo de 32 caracteres) |

Para descobrir quem está usando uma porta:

```bash
docker ps --format "{{.Names}} {{.Ports}}"   # outro container
netstat -ano | findstr :5432                 # Windows
lsof -i :5432                                # Linux e macOS
```

### Rodando API e front fora do Docker

Precisa do SDK do .NET 10 e do Node 24. O banco e o RabbitMQ continuam no Docker.

**1. Suba só a infraestrutura:**

```bash
docker compose up -d postgres rabbitmq
```

**2. Rode a API** (em um terminal):

```bash
cd backend
dotnet run --project src/Agenda.Api
```

A API sobe em http://localhost:5080 e o Swagger em http://localhost:5080/swagger. Em desenvolvimento ela aplica as migrations e cria a conta demo sozinha. A configuração usada é a de `src/Agenda.Api/appsettings.Development.json`.

Se você subiu o Postgres em outra porta, informe a conexão antes do `dotnet run`:

```bash
# Linux, macOS ou Git Bash
export ConnectionStrings__Database="Host=localhost;Port=5433;Database=agenda;Username=agenda;Password=agenda"
```

```powershell
# PowerShell
$env:ConnectionStrings__Database = "Host=localhost;Port=5433;Database=agenda;Username=agenda;Password=agenda"
```

**3. Rode o front** (em outro terminal):

```bash
cd frontend
npm install
npm run dev
```

O front sobe em http://localhost:5173. O Vite repassa as chamadas de `/api` para `http://localhost:5080`, então não há URL de backend para configurar. Se a API estiver em outro endereço, defina `API_PROXY_TARGET` antes do `npm run dev`.

Não deixe o container `api` rodando ao mesmo tempo, porque ele usa a mesma porta 5080. Se ele estiver de pé, pare com `docker compose stop api web`.

### Problemas comuns

| Sintoma | Causa provável | O que fazer |
| --- | --- | --- |
| `port is already allocated` ao subir | porta em uso por outro programa | troque a porta (veja "Porta ocupada") |
| A aplicação abre, mas o login falha com erro de rede | a API ainda está iniciando | aguarde alguns segundos e veja `docker compose logs api` |
| Login da conta demo recusado | o banco veio de uma versão anterior e a conta não foi recriada | `docker compose down -v` e suba de novo |
| Log da API mostra `libgssapi_krb5.so.2: cannot open shared object file` | o driver do Postgres tenta autenticação Kerberos, que o projeto não usa | pode ignorar, não afeta o funcionamento |
| Chamadas a `/api/contacts` retornam 401 | as rotas são versionadas | use `/api/v1/...` |
| Testes de integração falham ao iniciar | o Docker não está rodando | abra o Docker; os testes sobem seus próprios containers |

## Regras de negócio

O enunciado deixou as regras por minha conta. Estas são as que implementei:

- Cada usuário tem a própria agenda. Ninguém enxerga, altera ou apaga contato de outra pessoa; a API responde 404 nesses casos, para não confirmar nem que o contato existe.
- **Nome**: de 2 a 120 caracteres, com pelo menos uma letra. Espaços sobrando são removidos.
- **E-mail**: formato válido, até 254 caracteres, gravado em minúsculas. Não pode repetir dentro da mesma agenda (pessoas diferentes podem ter o mesmo contato).
- **Telefone**: só números brasileiros. Aceita com ou sem máscara e com `+55`; valida o DDD contra a lista da Anatel, celular com 11 dígitos começando em 9 e fixo com 10 dígitos começando de 2 a 5. É gravado só com dígitos.
- Telefone pode repetir. Duas pessoas da mesma casa ou da mesma empresa dividem o mesmo fixo, então bloquear seria um erro.
- Salvar um contato sem mudar nada não gera alteração nem evento.
- Exclusão é definitiva e pede confirmação na tela.
- A busca procura por nome (sem diferenciar acento ou maiúsculas), e-mail ou dígitos do telefone, com paginação e ordenação.
- Senha de 8 a 128 caracteres, com letras e números. O login responde a mesma mensagem para e-mail inexistente e senha errada.

As regras de formato moram nos value objects do domínio (`Email`, `PersonName`, `PhoneNumber`). Os validators do FluentValidation reaproveitam essas mesmas fábricas, então não existe regra duplicada para sair de sincronia. O front repete as validações só para dar retorno rápido; quem decide é a API.

## Arquitetura

```
backend/
  src/
    Agenda.Domain           entidades, value objects, eventos de domínio, contratos de repositório
    Agenda.Application      casos de uso (commands e queries), validators, behaviors do pipeline
    Agenda.Infrastructure   EF Core, Dapper, outbox, RabbitMQ, JWT, hash de senha
    Agenda.Api              controllers, tratamento de erro, Swagger, autenticação
  tests/
    Agenda.UnitTests        domínio, handlers, validators e regras de dependência entre camadas
    Agenda.IntegrationTests API de ponta a ponta com PostgreSQL e RabbitMQ reais (Testcontainers)
frontend/
  src/
    domain/        regras puras (máscara e validação de telefone, validações de formulário)
    services/      cliente HTTP e tradução dos erros da API
    stores/        sessão (Pinia)
    composables/   useForm, useContacts, debounce, media query
    components/    base, contacts e layout
    views/         login, cadastro e agenda
```

As dependências apontam para dentro: o domínio não conhece ninguém, a aplicação conhece só o domínio. Isso é verificado por teste (`LayerDependencyTests`), não só por convenção.

**CQRS.** A escrita passa pelo agregado e pelo EF Core; a leitura vai direto no banco com Dapper e devolve o DTO pronto. Para um CRUD desse tamanho um modelo só resolveria, mas a separação ficou barata e deixa a busca paginada livre para usar SQL sem contaminar o domínio. Os handlers são despachados pelo MediatR, com dois behaviors no pipeline: log e validação.

**Erros esperados não são exceção.** Os casos de uso devolvem `Result`, e o controller converte em `ProblemDetails` com um `code` estável (`Contact.EmailAlreadyInUse`, por exemplo), que o front usa para mostrar a mensagem embaixo do campo certo.

**E-mail duplicado sob concorrência.** O handler checa antes de gravar, mas duas requisições simultâneas passam juntas por essa checagem. Quem garante de fato é o índice único no banco: a violação vira 409 em vez de 500. Tem teste cobrindo exatamente esse caminho.

**Mensageria com outbox.** Criar, alterar ou excluir um contato gera um evento de domínio. Um interceptor do EF grava esse evento na tabela `outbox_messages` dentro da mesma transação do contato, e um serviço em segundo plano publica no RabbitMQ (exchange `agenda.events`, com confirmação do broker) e só então marca como enviado. Se o broker estiver fora do ar, nada se perde: os eventos esperam na tabela. A entrega é "pelo menos uma vez", então o consumidor precisa ser idempotente. Os eventos carregam só identificadores, sem nome, e-mail ou telefone trafegando na fila.

Para fechar o ciclo existe um consumidor na própria API que lê a fila `agenda.contact-activity` e registra a atividade no log. Num cenário real ele seria outro serviço.

**Segurança.** JWT com expiração de 2 horas, senha com PBKDF2-SHA512 (210 mil iterações) e comparação em tempo constante. Toda rota exige autenticação por padrão, e quem quiser ser pública precisa declarar. As rotas de login e cadastro têm limite de tentativas por IP, e o CORS trabalha com lista de origens permitidas.

## Testes

```bash
# backend (os de integração precisam do Docker rodando)
cd backend
dotnet test Agenda.slnx --settings coverlet.runsettings --collect:"XPlat Code Coverage" --results-directory TestResults
dotnet tool restore
dotnet reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" "-targetdir:TestResults/report" "-reporttypes:Html;TextSummary"

# frontend
cd ../frontend
npm run test:coverage
```

| | Testes | Cobertura de linhas |
| --- | --- | --- |
| Backend | 165 (119 unitários, 46 de integração) | 95% |
| Frontend | 165 | 98% |

No backend as migrations ficam fora da conta. Os testes de integração sobem PostgreSQL e RabbitMQ em containers, então exercitam o SQL de verdade, o índice único, o outbox e a publicação no broker, sem banco em memória fingindo ser Postgres.

No front os testes cobrem as regras puras, os serviços, a store, os composables, o roteador com seus guards e os componentes montados (formulário, tabela, telas), sempre pelo que o usuário vê e faz.

O pipeline em `.github/workflows/ci.yml` roda formatação, build, testes e cobertura do backend, lint, testes e build do front, e por fim o build das imagens.

## Decisões e concessões

- **.NET 10** por ser a LTS atual.
- **Sem AutoMapper.** Ele passou a ter licença comercial e, com meia dúzia de DTOs, mapear na mão fica mais simples de ler e de depurar. Pelo mesmo motivo fixei o **MediatR em 12.4.1** e o **FluentAssertions em 7.x**, últimas versões sob licença livre, e o **PrimeVue na linha 4** (MIT).
- **Sem classes `Service` no backend.** O papel da camada de serviço é feito pelos handlers de command e query em `Agenda.Application`: cada caso de uso tem o seu, em vez de um `ContactService` acumulando todos os métodos. Os controllers só despacham para eles, e as dependências (repositórios, unit of work, usuário atual) chegam por interface e injeção de dependência.
- **Dapper só na leitura.** A escrita continua no EF, que cuida do agregado, das migrations e do outbox.
- **Token no `localStorage`.** É o caminho simples para um SPA e deixa o token exposto em caso de XSS. Em produção eu usaria cookie `HttpOnly` com refresh token; não implementei refresh aqui, a sessão simplesmente expira e o front manda para o login.
- **Migrations no startup** só em desenvolvimento e no compose. Em produção isso vai para uma etapa do deploy.
- **Swagger** fica disponível só em desenvolvimento (o compose sobe nesse modo para facilitar a avaliação).
- **Telefone só do Brasil.** Suportar outros países pediria uma biblioteca como a libphonenumber; preferi uma regra fechada e bem testada.
- **Exclusão física.** Não vi motivo de negócio para manter contato apagado, e apagar de verdade é o comportamento mais honesto com dado pessoal.
- **Consumidor no mesmo processo da API**, só para demonstrar o fluxo completo.

## O que eu faria em seguida

- Refresh token e troca do armazenamento para cookie `HttpOnly`.
- Dead-letter queue e política de retentativa no consumidor.
- Limpeza periódica das mensagens já publicadas do outbox.
- Testes end-to-end no navegador (Playwright) para os fluxos principais.
- Importação e exportação de contatos (CSV/vCard).
