# Agenda de contatos

CRUD de agenda (nome, e-mail e telefone) com API em .NET 10 e front em Vue 3 + PrimeVue.

O enunciado pedia algo simples, então mantive o escopo funcional pequeno e gastei o tempo no que costuma dar trabalho em sistema de verdade: regra de negócio no lugar certo, concorrência, segurança, mensageria confiável e testes.

## Subindo tudo

Só precisa de Docker.

```bash
docker compose up -d --build
```

| O quê | Onde |
| --- | --- |
| Aplicação | http://localhost:8080 |
| Swagger | http://localhost:5080/swagger |
| RabbitMQ (guest / guest) | http://localhost:15672 |

A base sobe com uma conta de demonstração já com contatos: `demo@agenda.dev` / `Demo@1234`. Na tela de login tem um botão que preenche isso. Também dá para criar uma conta nova e começar com a agenda vazia.

Se alguma porta já estiver ocupada na sua máquina (aconteceu comigo com a 5432), dá para trocar sem editar nada:

```bash
POSTGRES_PORT=5433 WEB_PORT=8081 docker compose up -d --build
```

As variáveis são `POSTGRES_PORT`, `RABBITMQ_PORT`, `RABBITMQ_UI_PORT`, `API_PORT`, `WEB_PORT` e `JWT_SECRET_KEY`.

## Rodando fora do Docker

Precisa do SDK do .NET 10 e do Node 24.

```bash
docker compose up -d postgres rabbitmq

cd backend
dotnet run --project src/Agenda.Api        # http://localhost:5080/swagger

# em outro terminal
cd frontend
npm install
npm run dev                                # http://localhost:5173
```

Em desenvolvimento a API aplica as migrations e cria a conta demo ao subir. O Vite faz proxy de `/api` para a API, então não tem URL de backend espalhada pelo front.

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
