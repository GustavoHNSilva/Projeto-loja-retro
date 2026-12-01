@echo off
rem ============================================================================
rem  publicar.bat - coloca o LojaRetro na internet (link temporario e gratis)
rem ----------------------------------------------------------------------------
rem  O que faz:
rem    1. confere o .NET e o cloudflared (e oferece instalar o que faltar)
rem    2. inicia o site numa janela
rem    3. abre o tunel da Cloudflare em outra janela
rem    4. descobre o link publico, copia para a area de transferencia e abre no navegador
rem  Para ENCERRAR: feche as duas janelas que ele abrir (site e tunel).
rem  O link so funciona enquanto as duas janelas e este computador estiverem ligados.
rem ============================================================================
setlocal
cd /d "%~dp0"

rem Porta do site (mude aqui se a 5077 estiver ocupada).
if not defined PORTA set PORTA=5077
set LOG=%TEMP%\lojaretro-tunel.log

if not exist "LojaRetro.csproj" (
    echo.
    echo Os arquivos do projeto nao estao ao lado deste publicar.bat.
    echo Se voce abriu de dentro do .zip, extraia tudo antes ^(botao direito ^> Extrair tudo^).
    echo.
    pause
    exit /b 1
)

call "%~dp0requisitos.bat" dotnet
if errorlevel 1 exit /b 1
call "%~dp0requisitos.bat" cloudflared
if errorlevel 1 exit /b 1

rem Senha do administrador: so e usada quando o banco ainda NAO existe (primeira vez).
rem O link fica publico, entao vale trocar a senha padrao.
rem (Sem blocos "if ( ... )" de proposito: dentro deles o %SENHA% seria lido ANTES do usuario digitar.)
if exist "lojaretro.db" goto sem_senha
echo.
echo Primeira execucao: o banco sera criado agora.
echo A senha precisa ter letra MAIUSCULA, minuscula, numero e simbolo (ex.: Loja@2026).
echo Evite os caracteres  ^&  ^^  %% para nao confundir este arquivo.
set "SENHA="
set /p "SENHA=Escolha a senha do administrador (Enter = Admin@123): "
if not defined SENHA goto sem_senha
set "AdminInicial__Senha=%SENHA%"
:sem_senha

echo.
echo [1/3] Iniciando o site na porta %PORTA%...
rem "start" abre uma janela nova; /k mantem a janela aberta se der erro.
rem --no-launch-profile evita abrir o navegador local; --urls fixa a porta.
start "LojaRetro - SITE (feche para encerrar)" cmd /k dotnet run --no-launch-profile --urls http://localhost:%PORTA%

echo Aguardando o site responder (na primeira vez demora: baixa pacotes e cria o banco)...
set /a TENTATIVAS=0
:espera_site
"%SystemRoot%\System32\curl.exe" -s -o nul http://localhost:%PORTA%/
if not errorlevel 1 goto site_ok
set /a TENTATIVAS+=1
if %TENTATIVAS% geq 180 (
    echo.
    echo O site nao respondeu em 3 minutos. Veja a janela "LojaRetro - SITE" para o erro.
    pause
    exit /b 1
)
"%SystemRoot%\System32\ping.exe" -n 2 127.0.0.1 >nul
goto espera_site

:site_ok
echo Site no ar.
echo.
echo [2/3] Abrindo o tunel da Cloudflare...
if exist "%LOG%" del "%LOG%"
start "LojaRetro - TUNEL (feche para encerrar)" cloudflared tunnel --url http://localhost:%PORTA% --logfile "%LOG%"

echo [3/3] Descobrindo o link publico...
set LINK=
set /a TENTATIVAS=0
:espera_link
for /f "delims=" %%U in ('powershell -NoProfile -Command "if (Test-Path $env:LOG) { [regex]::Match((Get-Content $env:LOG -Raw), 'https://[a-z0-9-]+\.trycloudflare\.com').Value }"') do set LINK=%%U
if defined LINK goto link_ok
set /a TENTATIVAS+=1
if %TENTATIVAS% geq 45 (
    echo.
    echo Nao consegui ler o link. Olhe a janela "LojaRetro - TUNEL": ele aparece la.
    pause
    exit /b 1
)
"%SystemRoot%\System32\ping.exe" -n 2 127.0.0.1 >nul
goto espera_link

:link_ok
echo.
echo ============================================================
echo  LINK PUBLICO:  %LINK%
echo ============================================================
echo  (copiado para a area de transferencia - cole com Ctrl+V)
echo  Pode demorar alguns segundos para o link comecar a responder.
echo  Para ENCERRAR, feche as janelas "SITE" e "TUNEL".
echo.
echo %LINK%| clip
if not defined SEM_NAVEGADOR start "" "%LINK%"
pause
endlocal
