@echo off
rem ============================================================================
rem  iniciar.bat - roda o LojaRetro neste computador (de dois cliques).
rem  O que faz: confere o .NET (e oferece instalar), baixa os pacotes do projeto,
rem  cria o banco na primeira vez e abre o navegador em http://localhost:5077
rem ============================================================================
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

rem Confere o .NET; se faltar, oferece instalar. (arquivo requisitos.bat)
call "%~dp0requisitos.bat" dotnet
if errorlevel 1 exit /b 1

echo.
echo Iniciando o LojaRetro...
echo  - Na primeira vez ele BAIXA os pacotes do projeto (precisa de internet) e cria o banco.
echo  - Quando aparecer "Now listening on: http://localhost:5077", o navegador abre sozinho.
echo  - Para ENCERRAR o site, feche esta janela ou aperte Ctrl+C.
echo.
dotnet run
rem Erros do .NET podem vir como codigo NEGATIVO; "if errorlevel 1" so pega positivos.
if not "%ERRORLEVEL%"=="0" (
    echo.
    echo O site nao conseguiu iniciar. Causas mais comuns:
    echo  - Sem internet na primeira execucao ^(os pacotes nao puderam ser baixados^).
    echo  - A porta 5077 ja esta em uso: feche outra copia do site que esteja aberta.
    echo  - Leia a mensagem de erro acima; ela costuma dizer o motivo.
)
pause
