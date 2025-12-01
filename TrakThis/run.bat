@echo off

:: Habilita captura de CTRL+C
@REM break on
:: Define o que fazer quando o usuário apertar CTRL+C
@REM if "%~1"=="STOP" goto stopPostgres

:: Verifica se tem permissão de admin
net session >nul 2>&1
if %errorLevel% NEQ 0 (
    echo Este script precisa ser executado como administrador.
    pause
    exit /b
)

:: Inicia o PostgreSQL
net start postgresql-x64-15

echo ======================================================
echo ATENCAO: responda "N" quando o Windows perguntar
echo          "Deseja terminar o processo em lote (S/N)?"
echo          para encerrar o PostgreSQL
echo ======================================================

:: Vai até a pasta do projeto
cd /d D:\Eduardo\Trabalhos\Fora\TrakThis\TrakThis

:: Executa o dotnet run
dotnet run

:: Quando encerrar normalmente, desliga o PostgreSQL
@REM :stopPostgres
net stop postgresql-x64-15
pause