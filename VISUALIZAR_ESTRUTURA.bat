@echo off
REM Script para demonstrar a nova estrutura do projeto

echo ==================================
echo Estrutura Reorganizada do Projeto
echo ==================================
echo.

echo +++ Pastas criadas na estrutura 'src/':
echo.
echo [Core]
echo    - Entities\         (Computer, Room, Message)
echo    - Interfaces\       (IComputerRepository, IRoomRepository, IMessageRepository)
echo    - Models\           (ViewModels)
echo    - Services\         (para futuras expansoes)
echo.
echo [Infrastructure]
echo    - Data\             (ApplicationDbContext)
echo    - Repositories\     (ComputerRepository, RoomRepository, MessageRepository)
echo.
echo [Presentation]
echo    - Controllers\      (ComputersController, DashboardController, etc)
echo    - Views\            (Views)
echo.
echo [Common]
echo    - Extensions\       (ServiceCollectionExtensions)
echo    - Helpers\          (para utilitarios)
echo.

echo ==================================
echo Arquivos Principais Atualizados
echo ==================================
echo.
echo [+] Program.cs               - Configuracao de servicos atualizada
echo [+] ESTRUTURA_PROJETO.md    - Documentacao da nova estrutura
echo [+] REORGANIZACAO_GUIA.md   - Guia de uso
echo.

echo ==================================
echo PROXIMOS PASSOS
echo ==================================
echo.
echo 1. Compilar o projeto:
echo    dotnet build
echo.
echo 2. Atualizar migracao do banco de dados:
echo    dotnet ef migrations add RestructureProject
echo    dotnet ef database update
echo.
echo 3. Executar o projeto:
echo    dotnet run
echo.
echo 4. (Opcional) Deletar arquivos antigos:
echo    - Controllers\ (pasta antiga)
echo    - Models\ (pasta antiga)
echo    - Repository\ (pasta antiga)
echo.

echo ==================================
echo Reorganizacao Completa!
echo ===================================
pause
