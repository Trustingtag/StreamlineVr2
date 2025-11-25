# 💡 Exemplos Práticos de Uso da Nova Arquitetura

## Exemplo 1: Injetar um Repositório em um Controller

### Antes (Antigo)
```csharp
using Projeto_Dotnet8.Repository;

public class Computador : Controller
{
    private readonly IcomputadorRepository computadorRepository;
    
    public Computador(IcomputadorRepository computador_Repository)
    {
        computadorRepository = computador_Repository;
    }
}
```

### Depois (Novo)
```csharp
using Projeto_Streamline.Core.Interfaces;

public class ComputersController : Controller
{
    private readonly IComputerRepository _computerRepository;
    
    public ComputersController(IComputerRepository computerRepository)
    {
        _computerRepository = computerRepository;
    }
}
```

## Exemplo 2: Adicionar um Computador

### Antes (Antigo)
```csharp
var computador = new ComputadorModels
{
    Nome = "PC-01",
    SalaModelsID = 1,
    DataPostagem = DateTime.Now
};
computadorRepository.adicionar(computador);
```

### Depois (Novo)
```csharp
var computer = new Computer
{
    Name = "PC-01",
    RoomId = 1,
    CreatedAt = DateTime.UtcNow
};
_computerRepository.Add(computer);
```

## Exemplo 3: Listar Computadores de uma Sala

### Antes (Antigo)
```csharp
var computadores = computadorRepository.ListarPorSala(salaId);
```

### Depois (Novo)
```csharp
var computers = _computerRepository.GetByRoomId(roomId);
```

## Exemplo 4: Criar uma Mensagem

### Antes (Antigo)
```csharp
var mensagem = new MensagemModels
{
    Texto = "Impressora quebrada",
    ComputadorID = 1
};
_context.Mensagens.Add(mensagem);
_context.SaveChanges();
```

### Depois (Novo)
```csharp
var message = new Message
{
    Text = "Impressora quebrada",
    ComputerId = 1,
    CreatedAt = DateTime.UtcNow
};
_messageRepository.Add(message);
```

## Exemplo 5: Adicionar um Serviço Customizado

### Criar Interface
```csharp
// src/Core/Interfaces/IComputerService.cs
using Projeto_Streamline.Core.Entities;

public interface IComputerService
{
    List<Computer> GetComputersInRoomWithMessages(int roomId);
    bool IsRoomFull(int roomId);
}
```

### Implementar Serviço
```csharp
// src/Core/Services/ComputerService.cs
using Projeto_Streamline.Core.Entities;
using Projeto_Streamline.Core.Interfaces;

public class ComputerService : IComputerService
{
    private readonly IComputerRepository _computerRepository;
    
    public ComputerService(IComputerRepository computerRepository)
    {
        _computerRepository = computerRepository;
    }
    
    public List<Computer> GetComputersInRoomWithMessages(int roomId)
    {
        var computers = _computerRepository.GetByRoomId(roomId);
        return computers.Where(c => c.Messages.Any()).ToList();
    }
    
    public bool IsRoomFull(int roomId)
    {
        var computers = _computerRepository.GetByRoomId(roomId);
        return computers.Count >= 5;
    }
}
```

### Registrar no Program.cs
```csharp
builder.Services.AddScoped<IComputerService, ComputerService>();
```

### Usar no Controller
```csharp
public class ComputersController : Controller
{
    private readonly IComputerService _computerService;
    
    public ComputersController(IComputerService computerService)
    {
        _computerService = computerService;
    }
    
    public IActionResult Create(CreateComputerViewModel model)
    {
        if (_computerService.IsRoomFull(model.SelectedRoomId))
        {
            ModelState.AddModelError("", "Sala cheia!");
            return View(model);
        }
        // ... resto do código
    }
}
```

## Exemplo 6: Criar um Helper

### Criar Helper
```csharp
// src/Common/Helpers/ComputerHelper.cs
public static class ComputerHelper
{
    public static string GetComputerStatus(Computer computer)
    {
        if (computer.Messages.Count == 0)
            return "Disponível";
        
        var latestMessage = computer.Messages.OrderByDescending(m => m.CreatedAt).First();
        return $"Problema: {latestMessage.Text}";
    }
}
```

### Usar na View
```html
@{
    var status = ComputerHelper.GetComputerStatus(computer);
}

<div class="alert alert-warning">
    @status
</div>
```

## Exemplo 7: Testar um Repositório

### Antes (Difícil)
```csharp
// Sem interface, difícil testar
[TestMethod]
public void TestComputadorRepository()
{
    var repo = new ComputadorRepository(_context);
    var resultado = repo.ListarPorSala(1);
    Assert.IsNotNull(resultado);
}
```

### Depois (Fácil - Mock)
```csharp
using Moq;

[TestMethod]
public void TestComputerService()
{
    // Mock do repositório
    var mockRepo = new Mock<IComputerRepository>();
    mockRepo.Setup(r => r.GetByRoomId(1))
        .Returns(new List<Computer> 
        { 
            new Computer { Id = 1, Name = "PC-01", RoomId = 1 }
        });
    
    // Usar mock no serviço
    var service = new ComputerService(mockRepo.Object);
    var computers = service.GetComputersInRoomWithMessages(1);
    
    Assert.IsNotNull(computers);
    Assert.AreEqual(1, computers.Count);
}
```

## Exemplo 8: Adicionar um Novo Repositório

### 1. Criar Interface
```csharp
// src/Core/Interfaces/IAuditRepository.cs
public interface IAuditRepository
{
    void LogAction(string action, string userId);
}
```

### 2. Criar Entidade (se necessário)
```csharp
// src/Core/Entities/AuditLog.cs
public class AuditLog
{
    public int Id { get; set; }
    public string Action { get; set; }
    public string UserId { get; set; }
    public DateTime Timestamp { get; set; }
}
```

### 3. Implementar Repositório
```csharp
// src/Infrastructure/Repositories/AuditRepository.cs
public class AuditRepository : IAuditRepository
{
    private readonly ApplicationDbContext _context;
    
    public AuditRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public void LogAction(string action, string userId)
    {
        var log = new AuditLog 
        { 
            Action = action, 
            UserId = userId, 
            Timestamp = DateTime.UtcNow 
        };
        _context.AuditLogs.Add(log);
        _context.SaveChanges();
    }
}
```

### 4. Registrar em ServiceCollectionExtensions
```csharp
services.AddScoped<IAuditRepository, AuditRepository>();
```

### 5. Usar no Controller
```csharp
public class ComputersController : Controller
{
    private readonly IAuditRepository _auditRepository;
    
    public IActionResult Delete(int id)
    {
        _computerRepository.Delete(id);
        _auditRepository.LogAction($"Computer {id} deleted", User.Identity.Name);
        return RedirectToAction("List");
    }
}
```

## Exemplo 9: Usar ViewModels

### ViewModel
```csharp
public class ComputersListViewModel
{
    public List<Computer> Computers { get; set; }
    public Room Room { get; set; }
    public int TotalComputers { get; set; }
    public int FullRooms { get; set; }
}
```

### Controller
```csharp
[HttpGet]
public IActionResult List(int roomId)
{
    var computers = _computerRepository.GetByRoomId(roomId);
    var room = _roomRepository.GetById(roomId);
    
    var viewModel = new ComputersListViewModel
    {
        Computers = computers,
        Room = room,
        TotalComputers = _computerRepository.GetAll().Count(),
        FullRooms = _roomRepository.GetAll().Count(r => r.Computers.Count >= 5)
    };
    
    return View(viewModel);
}
```

### View
```html
@model ComputersListViewModel

<h1>@Model.Room.RoomNumber</h1>

<p>Total de computadores: @Model.TotalComputers</p>
<p>Salas cheias: @Model.FullRooms</p>

<table class="table">
    <thead>
        <tr>
            <th>Nome</th>
            <th>Criado em</th>
            <th>Mensagens</th>
        </tr>
    </thead>
    <tbody>
        @foreach(var computer in Model.Computers)
        {
            <tr>
                <td>@computer.Name</td>
                <td>@computer.CreatedAt.ToShortDateString()</td>
                <td>@computer.Messages.Count</td>
            </tr>
        }
    </tbody>
</table>
```

## Exemplo 10: Configurar DbContext com Opções

### ApplicationDbContext
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    
    // Índices para melhor performance
    modelBuilder.Entity<Computer>()
        .HasIndex(c => c.RoomId);
    
    modelBuilder.Entity<Message>()
        .HasIndex(m => m.ComputerId);
    
    // Relacionamentos
    modelBuilder.Entity<Computer>()
        .HasMany(c => c.Messages)
        .WithOne(m => m.Computer)
        .HasForeignKey(m => m.ComputerId)
        .OnDelete(DeleteBehavior.Cascade);
}
```

---

## 📚 Padrões Recomendados

### ✅ Faça Assim
```csharp
// Use interfaces
private readonly IComputerRepository _repository;

// Nomes em inglês
public class Computer { }

// Métodos auto-explicativos
public Computer GetById(int id)
public List<Computer> GetByRoomId(int roomId)

// Namespaces organizados
Projeto_Streamline.Core.Entities
Projeto_Streamline.Infrastructure.Repositories
```

### ❌ Evite Assim
```csharp
// Não use implementações diretas
private readonly ComputerRepository _repository;

// Não misture idiomas
public class ComputadorModels { }

// Não use nomes genéricos
public IEnumerable<Computer> Get()
public List<Computer> List(int id)

// Não misture namespaces
Projeto_Dotnet8.Controllers
```

---

**💡 Dica**: Todos esses padrões estão implementados no projeto reformulado!
