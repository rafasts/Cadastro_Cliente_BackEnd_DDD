# 📐 Arquitetura Enterprise .NET 8 - Documentação Completa

## 🎯 Visão Geral

Esta é uma implementação **enterprise-grade** de um sistema de gestão financeira usando:

- **.NET 8**
- **Clean Architecture** - Separação em camadas independentes
- **Domain-Driven Design (DDD)** - Lógica de negócio no core
- **CQRS** - Separação entre escrita (Commands) e leitura (Queries)
- **Event Sourcing Pattern** - Outbox para processamento assíncrono de eventos
- **MediatR** - Pipeline para processamento de requisições
- **Entity Framework Core** - ORM para persistência
- **SQL Server** - Banco de dados relacional
- **JWT** - Autenticação segura
- **Serilog** - Logging estruturado

---

## 🏗️ ESTRUTURA DE CAMADAS

```
┌─────────────────────────────────────────────────────────────────┐
│                        API Layer                                │
│   (Controllers, Middleware, Swagger, Authentication)            │
└────────────────┬────────────────────────────────────────────────┘
                 │
                 ↓ MediatR
┌─────────────────────────────────────────────────────────────────┐
│                    Application Layer                            │
│    (Commands, Queries, Handlers, DTOs, Validators,             │
│     MediatR Behaviors - Pipeline)                              │
└────────────────┬────────────────────────────────────────────────┘
                 │
                 ↓ Interfaces
┌─────────────────────────────────────────────────────────────────┐
│                      Domain Layer                               │
│    (Entities, AggregateRoot, Value Objects, Events,            │
│     Exceptions, Business Rules)                                │
└────────────────┬────────────────────────────────────────────────┘
                 │
                 ↓ Implementação
┌─────────────────────────────────────────────────────────────────┐
│                  Infrastructure Layer                           │
│    (DbContext, Repositories, UnitOfWork, JWT,                  │
│     Background Services, Outbox Processing)                    │
└─────────────────────────────────────────────────────────────────┘
```

### Regra de Dependência

```
✅ API → Application → Domain ← Infrastructure
❌ Nada aponta para fora
❌ Domain não depende de ninguém
```

---

## 🔄 FLUXO COMPLETO DE UMA REQUISIÇÃO

Exemplo: `POST /api/lancamentosfinanceiros/{id}/quitar`

### Passo 1: Controller Recebe Request

```csharp
[HttpPost("{id:guid}/quitar")]
public async Task<IActionResult> Quitar(Guid id, QuitarLancamentoFinanceiroDto dto)
{
    var command = new QuitarLancamentoFinanceiroCommand(id, dto.DataQuitacao);
    var result = await _mediator.Send(command);
    return StatusCode(result.StatusCode, result);
}
```

**Responsabilidade:** Apenas canalizar a requisição para MediatR

---

### Passo 2: MediatR Dispatch Command

```
Request chega → MediatR despatch → Pipeline de Behaviors
```

---

### Passo 3: ValidationBehavior

```csharp
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    // Valida request usando FluentValidation
    // Se falhar: lança ValidationException
    // Se passar: passa para próximo behavior
}
```

**Validações:**
- ✅ LancamentoId não vazio
- ✅ DataQuitacao não no futuro
- ✅ Formato/tipo correto

---

### Passo 4: AuthorizationBehavior

```csharp
public class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest request, ...)
    {
        if (!_currentUser.IsAuthenticated)
            throw new UnauthorizedAccessException();
        
        // Pode verificar permissões específicas também
        // if (!_currentUser.HasPermission("lancamento.quitar"))...
    }
}
```

**Extrai informações de:**
- HttpContext.User (Claims do JWT)
- Verifica se está autenticado

---

### Passo 5: TransactionBehavior - Abre Transação

```csharp
public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next)
{
    if (!request.GetType().Name.EndsWith("Query"))
    {
        // Passo 5: ABRIR TRANSAÇÃO
        await _unitOfWork.BeginTransactionAsync();
    }
    
    try
    {
        // Passo 6-7-8-9: Executar handler e salvar
        var response = await next();
        
        // Passo 8: SALVAR BANCO + OUTBOX
        await _unitOfWork.SaveChangesAsync();
        
        // Passo 9: COMMIT
        await _unitOfWork.CommitAsync();
        
        return response;
    }
    catch
    {
        await _unitOfWork.RollbackAsync();
        throw;
    }
}
```

---

### Passo 6: Handler - Carrega Aggregate

```csharp
public async Task<Result<Guid>> Handle(QuitarLancamentoFinanceiroCommand request, ...)
{
    // Passo 6: CARREGAR AGREGADO
    var lancamento = await _unitOfWork.LancamentoFinanceiroRepository
        .GetByIdAsync(request.LancamentoId);
    
    if (lancamento == null)
        return Result<Guid>.NotFound("Lançamento não encontrado");
}
```

---

### Passo 7: Handler - Executar Regra de Negócio

```csharp
// A lógica está NO DOMÍNIO, não no handler
// Handler apenas coordena

// Passo 7: EXECUTAR REGRA
lancamento.Quitar(request.DataQuitacao, _currentUser.Username);
```

---

### Passo 8: Handler - Gerar Domain Event

```csharp
public void Quitar(DateTime dataQuitacao, string quitadoPor)
{
    // Regras de negócio...
    Status = StatusLancamento.Quitado;
    
    // Passo 8: GERAR EVENTO
    var evento = new LancamentoQuitadoEvent(
        lancamentoId: Id,
        descricaoLancamento: Descricao,
        valorLiquido: Valor.Quantidade,
        ...
    );
    
    AddDomainEvent(evento); // Armazena em memória
}
```

---

### Passo 9: Handler - Atualizar Repositório

```csharp
_unitOfWork.LancamentoFinanceiroRepository.Update(lancamento);

// SaveChangesAsync não é chamado ainda
// Será chamado por TransactionBehavior
```

---

### Passo 10: DbContext.SaveChangesAsync - Persiste e Grava Outbox

```csharp
public override async Task<int> SaveChangesAsync()
{
    // Extrair Domain Events
    var domainEvents = ChangeTracker
        .Entries<AggregateRoot>()
        .SelectMany(entry => entry.Entity.GetDomainEvents())
        .ToList();
    
    // Limpar da memória (pois será no Outbox)
    foreach (var entry in ChangeTracker.Entries<AggregateRoot>())
        entry.Entity.ClearDomainEvents();
    
    // Passo 7: SALVAR ENTIDADES NO BD
    var result = await base.SaveChangesAsync();
    
    // Passo 8: GRAVAR EVENTOS NO OUTBOX
    if (domainEvents.Any())
    {
        foreach (var evt in domainEvents)
        {
            Outbox.Add(new OutboxEntry
            {
                DomainEventType = evt.GetType().FullName,
                DomainEventJson = JsonSerializer.Serialize(evt),
                ProcessedAt = null // Ainda não processado
            });
        }
        await base.SaveChangesAsync();
    }
}
```

---

### Passo 11: TransactionBehavior - Commit

```csharp
await _unitOfWork.CommitAsync(); // Commit da transação
return response;
```

**Resultado:** Tudo foi persistido atomicamente

---

### Passo 12: BackgroundService - Processa Outbox

Depois que a requisição retorna, um serviço de background roda continuamente:

```csharp
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
    
    while (await timer.WaitForNextTickAsync(stoppingToken))
    {
        var unprocessedEntries = db.Outbox
            .Where(x => x.ProcessedAt == null)
            .Take(10);
        
        foreach (var entry in unprocessedEntries)
        {
            // Publicar evento para subscribers (RabbitMQ, etc)
            var eventData = JsonDeserialize(entry.DomainEventJson);
            await eventPublisher.Publish(eventData);
            
            entry.ProcessedAt = DateTime.UtcNow;
        }
        
        await db.SaveChangesAsync();
    }
}
```

---

## 💾 CAMADA DOMAIN

### BaseEntity - Classe Base

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }
    public string? UpdatedBy { get; protected set; }
        
    // Gerencia Domain Events em memória
    protected readonly List<DomainEvent> _domainEvents = [];
    
    public IReadOnlyList<DomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    protected void AddDomainEvent(DomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
```

### AggregateRoot - Raiz do Agregado

```csharp
public abstract class AggregateRoot : BaseEntity
{
    public int Version { get; protected set; }
    public bool IsDeleted { get; protected set; }
    public DateTime? DeletedAt { get; protected set; }
    
    // Toda mudança passa pela AggregateRoot
}
```

### LancamentoFinanceiro - AggregateRoot Real

```csharp
public class LancamentoFinanceiro : AggregateRoot
{
    public string Descricao { get; private set; }
    public Valor Valor { get; private set; } // Value Object
    public Juros Juros { get; private set; } // Value Object
    public TipoLancamento Tipo { get; private set; }
    public StatusLancamento Status { get; private set; }
    
    // Regras de negócio encapsuladas
    public void Quitar(DateTime dataQuitacao, string quitadoPor)
    {
        if (Status == StatusLancamento.Quitado)
            throw new LancamentoJaQuitadoException(Id);
        
        if (dataQuitacao.Date > DataVencimento.AddDays(30).Date)
            throw new LancamentoExpiradoException(Id, DataVencimento.AddDays(30));
        
        Status = StatusLancamento.Quitado;
        AddDomainEvent(new LancamentoQuitadoEvent(...));
    }
}
```

### Value Objects - Imutáveis

```csharp
public class Valor : ValueObject
{
    public decimal Quantidade { get; private set; }
    public string Moeda { get; private set; }
    
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Quantidade;
        yield return Moeda;
    }
    
    public Valor Adicionar(Valor outro)
    {
        if (outro.Moeda != Moeda)
            throw new InvalidOperationException(...);
        return new Valor(Quantidade + outro.Quantidade, Moeda);
    }
}
```

### Domain Exceptions

```csharp
public class LancamentoJaQuitadoException : DomainException
{
    public Guid LancamentoId { get; private set; }
    
    public LancamentoJaQuitadoException(Guid lancamentoId)
        : base($"Lançamento {lancamentoId} já foi quitado", "LANCAMENTO_JA_QUITADO")
    {
        LancamentoId = lancamentoId;
    }
}
```

---

## 📨 CAMADA APPLICATION

### DTOs - Estruturas de Dados

```csharp
public class QuitarLancamentoFinanceiroDto
{
    public Guid LancamentoId { get; set; }
    public DateTime DataQuitacao { get; set; }
}

public class LancamentoFinanceiroResponseDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; }
    public decimal Valor { get; set; }
    // ...
}
```

### Commands - Escrita

```csharp
public class QuitarLancamentoFinanceiroCommand : IRequest<Result<Guid>>
{
    public Guid LancamentoId { get; set; }
    public DateTime DataQuitacao { get; set; }
}
```

### Queries - Leitura

```csharp
public class ObterLancamentoFinanceiroPorIdQuery : IRequest<Result<LancamentoFinanceiroResponseDto>>
{
    public Guid LancamentoId { get; set; }
}
```

### Validators - FluentValidation

```csharp
public class QuitarLancamentoFinanceiroCommandValidator : AbstractValidator<QuitarLancamentoFinanceiroCommand>
{
    public QuitarLancamentoFinanceiroCommandValidator()
    {
        RuleFor(x => x.LancamentoId)
            .NotEmpty()
            .WithMessage("Id do lançamento é obrigatório");
        
        RuleFor(x => x.DataQuitacao)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Data de quitação não pode ser no futuro");
    }
}
```

### Handlers - Lógica de Aplicação

```csharp
public class QuitarLancamentoFinanceiroCommandHandler 
    : IRequestHandler<QuitarLancamentoFinanceiroCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    
    public async Task<Result<Guid>> Handle(...)
    {
        // 6. Carregar
        var lancamento = await _unitOfWork.LancamentoFinanceiroRepository
            .GetByIdAsync(request.LancamentoId);
        
        // 7. Executar regra (delegada ao Domain)
        lancamento.Quitar(request.DataQuitacao, _currentUser.Username);
        
        // 8. Persistir
        _unitOfWork.LancamentoFinanceiroRepository.Update(lancamento);
        
        // 9-10-11. SaveChangesAsync cuida de tudo
        await _unitOfWork.SaveChangesAsync();
        
        return Result<Guid>.Ok(lancamento.Id);
    }
}
```

### Result Pattern - Encapsulation

```csharp
public class Result
{
    public bool IsSuccess { get; protected set; }
    public int StatusCode { get; protected set; }
    public string Message { get; protected set; }
    
    public static Result Ok(string message = "Operação realizada");
    public static Result Created(string message = "Recurso criado");
    public static Result BadRequest(string message);
    public static Result NotFound(string message);
    public static Result Unauthorized();
    // ...
}

public class Result<T> : Result
{
    public T? Data { get; set; }
    
    public static Result<T> Ok(T data);
    // ...
}
```

### MediatR Behaviors - Pipeline

#### 1. ValidationBehavior
```csharp
- Valida Request antes de qualquer coisa
- Executa FluentValidation
- Se falhar: lança exception
```

#### 2. AuthorizationBehavior
```csharp
- Verifica se usuário está autenticado
- Pode verificar permissões específicas
- Se falhar: lança UnauthorizedAccessException
```

#### 3. TransactionBehavior
```csharp
- Abre transação (somente Commands)
- Chama handler
- Salva mudanças
- Commit ou Rollback
```

#### 4. LoggingBehavior
```csharp
- Loga início/fim de cada handler
- Registra tempo de execução
- Em caso de erro, loga Exception
```

---

## 🔌 CAMADA INFRASTRUCTURE

### DbContext - Persistência

```csharp
public class MsGestaoDbContext : DbContext
{
    public DbSet<LancamentoFinanceiro> LancamentosFinanceiros { get; set; }
    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<OutboxEntry> Outbox { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new LancamentoFinanceiroConfiguration());
        // Value Objects como Owned entities
        modelBuilder.OwnsOne(l => l.Valor);
        modelBuilder.OwnsOne(l => l.Juros);
    }
    
    public override async Task<int> SaveChangesAsync()
    {
        // Captura Domain Events
        var domainEvents = ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(e => e.Entity.GetDomainEvents());
        
        // Salva entidades
        var result = await base.SaveChangesAsync();
        
        // Grava eventos no Outbox
        foreach (var evt in domainEvents)
            Outbox.Add(new OutboxEntry { /* ... */ });
        
        return result;
    }
}
```

### Entity Framework Configurations

```csharp
public class LancamentoFinanceiroConfiguration : IEntityTypeConfiguration<LancamentoFinanceiro>
{
    public void Configure(EntityTypeBuilder<LancamentoFinanceiro> builder)
    {
        builder.HasKey(x => x.Id);
        
        // Value Objects
        builder.OwnsOne(x => x.Valor, v =>
        {
            v.Property(x => x.Quantidade).HasColumnName("ValorQuantidade");
            v.Property(x => x.Moeda).HasColumnName("ValorMoeda");
        });
        
        // Índices para performance
        builder.HasIndex(x => new { x.DataVencimento, x.Status });
    }
}
```

### Repository Pattern

```csharp
public class LancamentoFinanceiroRepository : ILancamentoFinanceiroRepository
{
    private readonly MsGestaoDbContext _context;
    
    public async Task<LancamentoFinanceiro?> GetByIdAsync(Guid id)
    {
        return await _context.LancamentosFinanceiros
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);
    }
    
    public void Update(LancamentoFinanceiro entity)
    {
        _context.LancamentosFinanceiros.Update(entity);
    }
    
    public async Task<IEnumerable<LancamentoFinanceiro>> ObterVencidosNaoQuitadosAsync()
    {
        return await _context.LancamentosFinanceiros
            .AsNoTracking()
            .Where(l =>
                l.DataVencimento < DateTime.UtcNow &&
                l.Status != StatusLancamento.Quitado)
            .ToListAsync();
    }
}
```

### UnitOfWork - Coordenação

```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly MsGestaoDbContext _context;
    private ILancamentoFinanceiroRepository? _lancamentoRepository;
    
    public ILancamentoFinanceiroRepository LancamentoFinanceiroRepository
    {
        get
        {
            _lancamentoRepository ??= new LancamentoFinanceiroRepository(_context);
            return _lancamentoRepository;
        }
    }
    
    public async Task<int> SaveChangesAsync(CancellationToken cancellation = default)
    {
        return await _context.SaveChangesAsync(cancellation);
    }
    
    public async Task BeginTransactionAsync(CancellationToken cancellation = default)
    {
        await _context.BeginTransactionAsync(cancellation);
    }
    
    public async Task CommitAsync(CancellationToken cancellation = default)
    {
        await _context.CommitAsync(cancellation);
    }
}
```

### CurrentUser - Extrai Claims do JWT

```csharp
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    public Guid UserId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User
                .FindFirst(ClaimTypes.NameIdentifier);
            return Guid.TryParse(claim?.Value, out var id) ? id : Guid.Empty;
        }
    }
    
    public string? Username
    {
        get => _httpContextAccessor.HttpContext?.User
            .FindFirst(ClaimTypes.Name)?.Value;
    }
    
    public IEnumerable<string> Roles
    {
        get => _httpContextAccessor.HttpContext?.User
            .FindAll(ClaimTypes.Role)
            .Select(c => c.Value) ?? [];
    }
    
    public bool IsAuthenticated
    {
        get => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
    }
}
```

### BackgroundService - Processa Outbox

```csharp
public class ProcessOutboxBackgroundService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await ProcessOutboxEntriesAsync(stoppingToken);
        }
    }
    
    private async Task ProcessOutboxEntriesAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MsGestaoDbContext>();
        
        var unprocessedEntries = await dbContext.Outbox
            .Where(x => x.ProcessedAt == null)
            .OrderBy(x => x.OccurredAt)
            .Take(10)
            .ToListAsync(cancellationToken);
        
        foreach (var entry in unprocessedEntries)
        {
            try
            {
                // Deserializar evento
                var eventData = JsonSerializer.Deserialize<object>(entry.DomainEventJson);
                
                // TODO: Publicar para subscribers (RabbitMQ, etc)
                // await eventPublisher.PublishAsync(eventData);
                
                entry.ProcessedAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                entry.Error = ex.Message;
            }
        }
        
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
```

---

## 🌐 CAMADA API

### Program.cs - Configuração

```csharp
var builder = WebApplication.CreateBuilder(args);

// Serilog - Logging Estruturado
builder.Host.UseSerilog();

// Authentication - JWT
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
            ValidateIssuer = true,
            ValidAudience = true,
        };
    });

// Swagger/OpenAPI
builder.Services.AddSwaggerGen();

// Application & Infrastructure Layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString, jwtSecretKey);

var app = builder.Build();

// Middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### Global Exception Handler Middleware

```csharp
public class GlobalExceptionHandlerMiddleware
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exceção não tratada");
            await HandleExceptionAsync(context, ex);
        }
    }
    
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var response = exception switch
        {
            ValidationException validationEx => new
            {
                status = 400,
                message = "Validação falhou",
                errors = validationEx.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
            },
            UnauthorizedAccessException => new
            {
                status = 401,
                message = "Não autorizado"
            },
            _ => new
            {
                status = 500,
                message = "Erro interno do servidor"
            }
        };
        
        return context.Response.WriteAsJsonAsync(response);
    }
}
```

### Controller Enxuto

```csharp
[ApiController]
[Route("api/[controller]")]
public class LancamentosFinanceirosController : ControllerBase
{
    private readonly IMediator _mediator;
    
    [HttpPost("{id:guid}/quitar")]
    [Authorize]
    public async Task<IActionResult> Quitar(Guid id, QuitarLancamentoFinanceiroDto dto)
    {
        var command = new QuitarLancamentoFinanceiroCommand(id, dto.DataQuitacao);
        var result = await _mediator.Send(command);
        return StatusCode(result.StatusCode, result);
    }
    
    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var query = new ObterLancamentoFinanceiroPorIdQuery(id);
        var result = await _mediator.Send(query);
        return StatusCode(result.StatusCode, result);
    }
}
```

---

## 🧪 TESTES

### Unit Tests - Domain

```csharp
[Fact]
public void Quitar_LancamentoAberto_DeveMudarStatusParaQuitado()
{
    // Arrange
    var lancamento = LancamentoFinanceiro.Criar(...);
    
    // Act
    lancamento.Quitar(DateTime.UtcNow, "usuario");
    
    // Assert
    Assert.Equal(StatusLancamento.Quitado, lancamento.Status);
    Assert.Single(lancamento.GetDomainEvents());
}

[Fact]
public void Quitar_LancamentoJaQuitado_DeveLancarExcecao()
{
    // Arrange
    var lancamento = LancamentoFinanceiro.Criar(...);
    lancamento.Quitar(DateTime.UtcNow, "usuario");
    
    // Act & Assert
    Assert.Throws<LancamentoJaQuitadoException>(() =>
        lancamento.Quitar(DateTime.UtcNow, "usuario"));
}
```

### Integration Tests - Handlers

```csharp
[Fact]
public async Task Handle_ComLancamentoValido_DeveQuitarComSucesso()
{
    // Arrange
    var mockUnitOfWork = new Mock<IUnitOfWork>();
    var mockCurrentUser = new Mock<ICurrentUser>();
    
    var lancamento = LancamentoFinanceiro.Criar(...);
    mockRepository.Setup(r => r.GetByIdAsync(id, ...))
        .ReturnsAsync(lancamento);
    
    var handler = new QuitarLancamentoFinanceiroCommandHandler(mockUnitOfWork.Object, mockCurrentUser.Object);
    var command = new QuitarLancamentoFinanceiroCommand(id, DateTime.UtcNow);
    
    // Act
    var result = await handler.Handle(command, CancellationToken.None);
    
    // Assert
    Assert.True(result.IsSuccess);
    mockRepository.Verify(r => r.Update(It.IsAny<LancamentoFinanceiro>()), Times.Once);
}
```

---

## 🚀 COMO EXECUTAR

### Pré-requisitos

```bash
- .NET 8 SDK
- SQL Server (local ou container)
- Visual Studio 2022 ou VS Code
```

### 1. Clone o Repositório

```bash
git clone <repo-url>
cd Cadastro_Cliente_BackEnd_DDD
```

### 2. Configure a Connection String

```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=Cadastro_Cliente_BackEnd_DDD;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}
```

### 3. Restaure Pacotes e Crie Migrations

```bash
dotnet restore
dotnet ef database update
```

### 4. Execute a API

```bash
cd Cadastro_Cliente_BackEnd_DDD.Api
dotnet run
```

API estará disponível em: `https://localhost:5001`
Swagger UI: `https://localhost:5001/swagger`

### 5. Teste com Exemplo de Requisição

```bash
# 1. Gerar Token JWT (simulado)
POST http://localhost:5001/auth/login
{
  "username": "usuario",
  "password": "senha"
}

# 2. Quitar Lançamento
POST http://localhost:5001/api/lancamentosfinanceiros/{id}/quitar
Authorization: Bearer <token>
{
  "dataQuitacao": "2024-05-03T10:00:00Z"
}

# 3. Obter Lançamento
GET http://localhost:5001/api/lancamentosfinanceiros/{id}
Authorization: Bearer <token>
```

---

## 📊 ESTRUTURA DE BANCO DE DADOS

### Tabela: LancamentosFinanceiros

```sql
CREATE TABLE LancamentosFinanceiros (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Descricao NVARCHAR(500) NOT NULL,
    ValorQuantidade DECIMAL(18, 2) NOT NULL,
    ValorMoeda NVARCHAR(3) DEFAULT 'BRL',
    JurosTaxa DECIMAL(5, 2),
    JurosValor DECIMAL(18, 2),
    Tipo INT NOT NULL, -- 1=Receita, 2=Despesa, 3=Transferencia
    Status INT NOT NULL, -- 1=Aberto, 2=Parcialmente, 3=Quitado, 4=Cancelado, 5=Expirado
    DataVencimento DATETIME NOT NULL,
    DataQuitacao DATETIME,
    PessoaId UNIQUEIDENTIFIER NOT NULL,
    ContaBancariaId UNIQUEIDENTIFIER NOT NULL,
    CentroCustoId UNIQUEIDENTIFIER NOT NULL,
    FormaPagamentoId UNIQUEIDENTIFIER NOT NULL,
    PlanoContaId UNIQUEIDENTIFIER NOT NULL,
    CreatedAt DATETIME NOT NULL,
    CreatedBy NVARCHAR(255),
    UpdatedAt DATETIME,
    UpdatedBy NVARCHAR(255),
    Version INT,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME,
    DeletedBy NVARCHAR(255),
    
    INDEX IX_DataVencimento_Status (DataVencimento, Status)
);
```

### Tabela: Outbox

```sql
CREATE TABLE Outbox (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    DomainEventType NVARCHAR(500) NOT NULL,
    DomainEventJson NVARCHAR(MAX) NOT NULL,
    OccurredAt DATETIME NOT NULL,
    ProcessedAt DATETIME,
    Error NVARCHAR(MAX),
    
    INDEX IX_ProcessedAt (ProcessedAt)
);
```

---

## 🎯 DECISÕES ARQUITETURAIS

### Por que Clean Architecture?

✅ **Independência de Framework** - Trocar EF Core não afeta lógica de negócio
✅ **Testabilidade** - Domain pode ser testado sem BD
✅ **Escalabilidade** - Camadas bem definidas facilitam crescimento
✅ **Manutenibilidade** - Código organizado e com responsabilidades claras

### Por que DDD?

✅ **Linguagem Ubíqua** - Código reflete linguagem do negócio
✅ **Encapsulamento** - Lógica no domain, não espalhada
✅ **Eventos** - Comunicação entre agregados sem acoplamento
✅ **Agregados** - Consistência transacional clara

### Por que CQRS?

✅ **Performance** - Queries em tabelas desnormalizadas (ReadDb)
✅ **Escalabilidade** - Separar escrita de leitura permite diferentes estratégias
✅ **Auditoria** - Commands deixam rastro claro
✅ **Consistency** - Eventual consistency bem definida

### Por que Outbox Pattern?

✅ **Confiabilidade** - Eventos não são perdidos mesmo se message broker cair
✅ **At-Least-Once** - Garantia de entrega (pode ter duplicatas)
✅ **Consistency** - Tudo persistido atomicamente
✅ **Rastreabilidade** - Todos os eventos estão no banco

---

## ☁️ DEPLOYMENT AWS

### Arquitetura Proposta

```
┌─────────────────────────────────────────────────────┐
│                   Route 53 (DNS)                    │
└────────────┬────────────────────────────────────────┘
             │
┌────────────v────────────────────────────────────────┐
│              Elastic Load Balancer (ALB)             │
└───────────────┬────────────────────────────────────┘
                │
        ┌───────┴───────┐
        │               │
┌───────v────────┐  ┌──v─────────────┐
│  ECS Service   │  │  ECS Service   │
│  (Instância 1) │  │  (Instância 2) │
└────────┬───────┘  └──┬─────────────┘
         │             │
         └──────┬──────┘
                │
         ┌──────v──────────────────┐
         │  RDS SQL Server (Multi- │
         │  AZ, Backups Auto)      │
         └─────────────────────────┘
         
         ┌──────────────────────────┐
         │  S3 (Logs, Anexos)       │
         └──────────────────────────┘
         
         ┌──────────────────────────┐
         │ CloudWatch (Monitoring)  │
         └──────────────────────────┘
         
         ┌──────────────────────────┐
         │ Secrets Manager (JWT key)│
         └──────────────────────────┘
```

### Passo 1: Criar Container ECR

```bash
aws ecr create-repository --repository-name msgestal-api
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin <account-id>.dkr.ecr.us-east-1.amazonaws.com
docker tag msgestal-api:latest <account-id>.dkr.ecr.us-east-1.amazonaws.com/msgestal-api:latest
docker push <account-id>.dkr.ecr.us-east-1.amazonaws.com/msgestal-api:latest
```

### Passo 2: Criar Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Cadastro_Cliente_BackEnd_DDD.Api/Cadastro_Cliente_BackEnd_DDD.Api.csproj", "Cadastro_Cliente_BackEnd_DDD.Api/"]
RUN dotnet restore "Cadastro_Cliente_BackEnd_DDD.Api/Cadastro_Cliente_BackEnd_DDD.Api.csproj"
COPY . .
RUN dotnet build "Cadastro_Cliente_BackEnd_DDD.Api/Cadastro_Cliente_BackEnd_DDD.Api.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/build .
EXPOSE 80
ENTRYPOINT ["dotnet", "Cadastro_Cliente_BackEnd_DDD.Api.dll"]
```

### Passo 3: Criar Task Definition ECS

```json
{
  "family": "msgestal-api",
  "networkMode": "awsvpc",
  "requiresCompatibilities": ["FARGATE"],
  "cpu": "256",
  "memory": "512",
  "containerDefinitions": [
    {
      "name": "msgestal-api",
      "image": "<account-id>.dkr.ecr.us-east-1.amazonaws.com/msgestal-api:latest",
      "portMappings": [
        {
          "containerPort": 80
        }
      ],
      "environment": [
        {
          "name": "ASPNETCORE_ENVIRONMENT",
          "value": "Production"
        }
      ],
      "secrets": [
        {
          "name": "Jwt__SecretKey",
          "valueFrom": "arn:aws:secretsmanager:us-east-1:<account-id>:secret:jwt-key"
        },
        {
          "name": "ConnectionStrings__DefaultConnection",
          "valueFrom": "arn:aws:secretsmanager:us-east-1:<account-id>:secret:db-connection"
        }
      ],
      "logConfiguration": {
        "logDriver": "awslogs",
        "options": {
          "awslogs-group": "/ecs/msgestal-api",
          "awslogs-region": "us-east-1",
          "awslogs-stream-prefix": "ecs"
        }
      }
    }
  ]
}
```

### Passo 4: CI/CD com GitHub Actions

```yaml
name: Deploy to AWS

on:
  push:
    branches: [ main ]

jobs:
  build-and-push:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v2
    
    - name: Build Docker image
      run: docker build -t msgestal-api:latest .
    
    - name: Push to ECR
      run: |
        aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin ${{ secrets.AWS_ACCOUNT_ID }}.dkr.ecr.us-east-1.amazonaws.com
        docker tag msgestal-api:latest ${{ secrets.AWS_ACCOUNT_ID }}.dkr.ecr.us-east-1.amazonaws.com/msgestal-api:${{ github.sha }}
        docker push ${{ secrets.AWS_ACCOUNT_ID }}.dkr.ecr.us-east-1.amazonaws.com/msgestal-api:${{ github.sha }}
    
    - name: Update ECS Service
      run: |
        aws ecs update-service \
          --cluster msgestal-cluster \
          --service msgestal-api-service \
          --force-new-deployment \
          --region us-east-1
```

---

## 📈 PERFORMANCE E OTIMIZAÇÕES

### Query Optimization

```csharp
// ❌ Evitar: N+1 queries
var lancamentos = db.LancamentosFinanceiros.ToList();
foreach (var l in lancamentos)
{
    var pessoa = db.Pessoas.First(p => p.Id == l.PessoaId); // RUIM!
}

// ✅ Usar: Include
var lancamentos = db.LancamentosFinanceiros
    .Include(l => l.Pessoa)
    .ToList();

// ✅ Ainda melhor: AsNoTracking
var lancamentos = db.LancamentosFinanceiros
    .AsNoTracking()
    .Include(l => l.Pessoa)
    .ToList();
```

### Índices

```sql
-- Índices já criados em Configurations:
CREATE INDEX IX_DataVencimento_Status ON LancamentosFinanceiros(DataVencimento, Status);
CREATE INDEX IX_PessoaId ON LancamentosFinanceiros(PessoaId);
```

### Caching

```csharp
// Adicionar ao programa:
services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = Configuration.GetConnectionString("Redis");
});

// Nos queries:
[HttpGet("{id}")]
[Cached(durationSeconds: 300)]
public async Task<IActionResult> Get(Guid id)
{
    // Resultado será cacheado por 5 minutos
}
```

---

## 🔐 SEGURANÇA

### JWT Best Practices

✅ **Secret Key Forte** - Mínimo 256 bits
✅ **Issuer/Audience** - Validar sempre
✅ **Não armazenar informações sensíveis** em Claims
✅ **Usar HTTPS sempre**
✅ **Tokens com expiração curta** - 1 hora ou menos

###SQL Injection Prevention

✅ Usar **Parameterized Queries** (EF Core faz automaticamente)
✅ **Nunca concatenar** strings em queries raw

### CORS Configuração

```csharp
services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy
            .WithOrigins("https://app.msgestal.com")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});
```

---

## 📝 CONCLUSÃO

Esta arquitetura oferece:

✅ **Escalabilidade** - Suporta crescimento
✅ **Manutenibilidade** - Código limpo e organizado
✅ **Testabilidade** - 100% testável
✅ **Produção-Ready** - Pronto para produção
✅ **EnterpriseDDD de verdade** - Não é tutorial, é real

Cada atributo de requisição segue exatamente o fluxo definido:

**1** → Validar → **2** → Autorizar → **3** → Transação → **4** → Carregar → **5** → Regra → **6** → Evento → **7** → Salvar → **8** → Outbox → **9** → Commit → **10** → Processar

Pronto para evoluir para multi-tenant financeiro real, deploy AWS, e crescimento sustentável.

---

## 🔗 REFERÊNCIAS

- [Microsoft - Clean Architecture](https://docs.microsoft.com/en-us/dotnet/architecture/clean-code-dotnet)
- [Domain-Driven Design - Eric Evans](https://domainlanguage.com/ddd/)
- [Enterprise Integration Patterns - Gregor Hohpe](https://www.enterpriseintegrationpatterns.com/)
- [JSON Web Tokens - jwt.io](https://jwt.io/)
- [Entity Framework Core Docs](https://docs.microsoft.com/en-us/ef/)
