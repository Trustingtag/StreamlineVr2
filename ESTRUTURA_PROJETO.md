# Estrutura do Projeto Streamline

## Visão Geral

Este projeto foi reorganizado seguindo as melhores práticas de arquitetura em camadas (Layered Architecture) para ASP.NET Core.

## Estrutura de Pastas

```
src/
├── Core/                      # Lógica de negócio e modelos
│   ├── Entities/             # Entidades do domínio (Computer, Room, Message)
│   ├── Interfaces/           # Interfaces dos repositórios
│   ├── Models/               # ViewModels e DTOs
│   └── Services/             # Serviços de negócio (futuro)
├── Infrastructure/           # Implementação de dados
│   ├── Data/                 # Contexto do banco de dados
│   └── Repositories/         # Implementações dos repositórios
├── Presentation/             # Camada de apresentação
│   ├── Controllers/          # Controllers MVC
│   └── Views/                # Views Razor
└── Common/                   # Código compartilhado
    ├── Extensions/           # Extensões e configurações
    └── Helpers/              # Utilitários e helpers
```

## Principais Mudanças

### Namespaces
- **Antes**: `Projeto_Dotnet8.Models`, `Projeto_Dotnet8.Repository`
- **Depois**: `Projeto_Streamline.Core.Entities`, `Projeto_Streamline.Infrastructure.Repositories`

### Entidades Renomeadas
| Antes | Depois |
|-------|--------|
| ComputadorModels | Computer |
| SalaModels | Room |
| MensagemModels | Message |

### Interfaces e Repositórios
| Antes | Depois |
|-------|--------|
| IcomputadorRepository | IComputerRepository |
| ISalaRepository | IRoomRepository |
| (novo) | IMessageRepository |

### Controllers Renomeados
| Antes | Depois |
|-------|--------|
| Computador | ComputersController |
| Principal | DashboardController + AuthController |
| Sala | RoomsController |

### ViewModels
| Antes | Depois |
|-------|--------|
| CriarPC_Sala | CreateComputerViewModel |
| CriarMensagem | CreateMessageViewModel |

## DbContext

O contexto do banco de dados foi movido para `ApplicationDbContext` com configurações de modelo melhoradas:
- Relacionamentos configurados via Fluent API
- Cascade delete configurado
- Valores padrão para campos de auditoria

## Próximos Passos

1. **Migração de Dados**: Executar `dotnet ef migrations add RestructureProject` e `dotnet ef database update`
2. **Atualizar Views**: Mover views para `src/Presentation/Views` se desejar (não obrigatório)
3. **Adicionar Services**: Implementar camada de serviços em `src/Core/Services` conforme necessário
4. **Adicionar Helpers**: Criar helpers utilitários em `src/Common/Helpers`

## Vantagens da Nova Estrutura

✅ **Separação de Responsabilidades**: Cada camada tem uma responsabilidade clara
✅ **Escalabilidade**: Fácil adicionar novas funcionalidades
✅ **Manutenibilidade**: Código mais organizado e fácil de manter
✅ **Testabilidade**: Interfaces e inversão de controle facilitam testes
✅ **Conventions**: Segue as convenções de projetos ASP.NET Core

## Rodando o Projeto

```bash
# Instalar dependências
dotnet restore

# Criar migrações (se necessário)
dotnet ef migrations add RestructureProject

# Atualizar banco de dados
dotnet ef database update

# Executar o projeto
dotnet run
```

## Notas Importantes

- O projeto ainda mantém compatibilidade com o banco de dados existente
- As views ainda podem estar nas pastas originais (não impedem o funcionamento)
- A próxima etapa é mover as views para `src/Presentation/Views`
- Considere adicionar uma camada de serviços para lógica complexa de negócio
