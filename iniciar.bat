@echo off
rem Atalho para rodar o LojaRetro no Windows: de dois cliques neste arquivo.
rem Ele confere se o .NET 8 esta instalado, inicia o site e abre o navegador.
chcp 65001 >nul
cd /d "%~dp0"

rem Se o .bat foi aberto de DENTRO do .zip, o Windows copia so este arquivo para uma
rem pasta temporaria e o projeto nao existe ali. Avisamos o que fazer.
if not exist "LojaRetro.csproj" (
    echo.
    echo Os arquivos do projeto nao estao ao lado deste iniciar.bat.
    echo Voce provavelmente abriu o arquivo de dentro do .zip.
    echo.
    echo Faca assim: clique com o botao direito no .zip ^> "Extrair tudo..."
    echo e, na pasta extraida, de dois cliques em iniciar.bat.
    echo.
    pause
    exit /b 1
)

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
