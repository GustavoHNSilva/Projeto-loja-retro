@echo off
rem Atalho para rodar o LojaRetro no Windows: de dois cliques neste arquivo.
rem Ele confere se o .NET 8 esta instalado, inicia o site e abre o navegador.
chcp 65001 >nul
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo.
    echo O .NET SDK nao foi encontrado neste computador.
    echo Instale o .NET 8 SDK em: https://dotnet.microsoft.com/download/dotnet/8.0
    echo Depois feche esta janela e de dois cliques em iniciar.bat de novo.
    echo.
    pause
    exit /b 1
)

echo.
echo Iniciando o LojaRetro... (na primeira vez demora um pouco: ele baixa pacotes e cria o banco)
echo Quando aparecer "Now listening on: http://localhost:5077", o navegador abre sozinho.
echo Para ENCERRAR o site, feche esta janela ou aperte Ctrl+C.
echo.
dotnet run
pause
