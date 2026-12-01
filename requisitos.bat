@echo off
rem ============================================================================
rem  requisitos.bat - confere (e, se voce deixar, instala) o que o projeto precisa.
rem  Nao e para abrir direto: o iniciar.bat e o publicar.bat chamam este arquivo.
rem
rem  Uso:  call requisitos.bat dotnet         -> precisa do .NET SDK 8 ou mais novo
rem        call requisitos.bat cloudflared    -> precisa do cloudflared (so para publicar)
rem  Devolve errorlevel 0 se esta tudo certo e 1 se faltou algo.
rem
rem  Sem "setlocal" de proposito: assim o PATH ajustado aqui vale tambem no arquivo
rem  que chamou (o Windows so atualiza o PATH de janelas novas depois de uma instalacao).
rem ============================================================================

if /i "%~1"=="dotnet" goto req_dotnet
if /i "%~1"=="cloudflared" goto req_cloudflared
exit /b 0


:req_dotnet
call :tem_sdk
if not errorlevel 1 exit /b 0

echo.
echo O .NET SDK ^(8 ou mais novo^) nao foi encontrado neste computador.
echo Ele e necessario para compilar e rodar o projeto.
call :instalar Microsoft.DotNet.SDK.8 ".NET 8 SDK" https://dotnet.microsoft.com/download/dotnet/8.0
if errorlevel 1 exit /b 1

rem Depois de instalar, esta janela ainda nao enxerga o novo PATH: apontamos a pasta na mao.
if exist "%ProgramFiles%\dotnet\dotnet.exe" set "PATH=%PATH%;%ProgramFiles%\dotnet"
call :tem_sdk
if errorlevel 1 goto reabrir
exit /b 0


:req_cloudflared
call :tem_cloudflared
if not errorlevel 1 exit /b 0

echo.
echo O cloudflared ^(cria o link publico^) nao foi encontrado neste computador.
call :instalar Cloudflare.cloudflared "Cloudflare Tunnel" https://developers.cloudflare.com/cloudflare-one/connections/connect-networks/downloads/
if errorlevel 1 exit /b 1

call :tem_cloudflared
if errorlevel 1 goto reabrir
exit /b 0


rem ---------------------------------------------------------------------------
rem  Sub-rotinas
rem ---------------------------------------------------------------------------

:tem_sdk
rem Existe o comando dotnet E ele lista um SDK 8, 9, 10...? (so "runtime" nao basta para compilar)
where dotnet >nul 2>nul
if errorlevel 1 exit /b 1
dotnet --list-sdks 2>nul | findstr /r /c:"^[89]\." /c:"^[1-9][0-9]\." >nul
if errorlevel 1 exit /b 1
exit /b 0

:tem_cloudflared
where cloudflared >nul 2>nul
if not errorlevel 1 exit /b 0
rem O instalador as vezes coloca o programa numa pasta que ainda nao esta no PATH desta janela.
if exist "%ProgramFiles(x86)%\cloudflared\cloudflared.exe" set "PATH=%PATH%;%ProgramFiles(x86)%\cloudflared"
if exist "%ProgramFiles%\cloudflared\cloudflared.exe" set "PATH=%PATH%;%ProgramFiles%\cloudflared"
if exist "%LOCALAPPDATA%\Microsoft\WinGet\Links\cloudflared.exe" set "PATH=%PATH%;%LOCALAPPDATA%\Microsoft\WinGet\Links"
where cloudflared >nul 2>nul
if errorlevel 1 exit /b 1
exit /b 0

:instalar
rem %1 = id do pacote no winget, %2 = nome para mostrar, %3 = pagina de download manual
where winget >nul 2>nul
if errorlevel 1 goto sem_winget
echo.
echo Posso instalar %~2 agora pelo winget ^(gerenciador de pacotes da Microsoft^).
set "RESP="
set /p "RESP=Instalar agora? (S/N): "
if /i not "%RESP%"=="S" goto manual
winget install --id %~1 -e --accept-package-agreements --accept-source-agreements
rem O codigo de saida do winget engana (ele devolve erro ate quando ja esta instalado);
rem por isso quem chamou confere de novo se o programa apareceu.
exit /b 0

:sem_winget
echo.
echo O winget nao existe neste Windows, entao a instalacao precisa ser manual.
:manual
echo Baixe e instale %~2 em:
echo     %~3
start "" "%~3"
echo.
echo Depois de instalar, feche esta janela e abra este arquivo de novo.
echo.
pause
exit /b 1

:reabrir
echo.
echo Instalado! Mas o Windows so reconhece programas novos em janelas novas.
echo Feche esta janela e de dois cliques no arquivo de novo.
echo.
pause
exit /b 1
