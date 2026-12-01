# LojaRetro

E-commerce de videogames antigos (Mega Drive, Super Nintendo etc.): jogos, consoles, acessórios e
colecionáveis. Projeto acadêmico em **ASP.NET Core MVC** com **Entity Framework Core (SQLite)** e
**ASP.NET Core Identity**.

## Como rodar (baixou, rodou)

### 1. Pré-requisito: internet (e só)

O `iniciar.bat` confere se o **.NET 8 SDK** está instalado e, se faltar, **oferece instalar sozinho**
(pelo `winget`, que já vem no Windows 10/11). Na primeira execução ele também **baixa os pacotes do
projeto** (NuGet), por isso precisa de internet nessa primeira vez; depois funciona offline.

Para instalar o .NET por conta própria: https://dotnet.microsoft.com/download/dotnet/8.0
(ou `winget install Microsoft.DotNet.SDK.8`). Versões mais novas (9, 10) também servem.

### 2. Baixar o projeto

```
git clone https://github.com/GustavoHNSilva/Projeto-loja-retro.git
cd Projeto-loja-retro
```

(Ou use o botão verde **Code → Download ZIP** no GitHub. **Extraia tudo antes de usar**: botão direito
no zip → *Extrair tudo...*. Abrir os `.bat` de dentro do zip não funciona.)

Não clone o projeto *dentro* de outra cópia dele.

### 3. Rodar

**Windows:** dê dois cliques em **`iniciar.bat`**. Ele confere/instala o .NET, baixa os pacotes,
cria o banco e abre o navegador em http://localhost:5077.

**Qualquer sistema:**

```
dotnet run
```

Na primeira vez ele baixa os pacotes, cria o banco `lojaretro.db` sozinho e cadastra os dados iniciais.
Quando aparecer `Now listening on: http://localhost:5077`, abra **http://localhost:5077** no navegador.
Para encerrar, feche a janela ou aperte `Ctrl+C`.

### 4. (Opcional) Colocar na internet por um link temporário e grátis

Dê dois cliques em **`publicar.bat`**. Ele inicia o site, abre um túnel da Cloudflare (oferecendo
instalar o `cloudflared`, se faltar), mostra o **link público**, copia para a área de transferência e abre
no navegador. Para encerrar, feche as duas janelas que ele abre (SITE e TUNEL).
Na primeira vez ele pergunta a senha do administrador: **escolha uma senha forte**, pois o link é público.
O link só funciona enquanto o computador e as duas janelas estiverem ligados.

## Contas de teste

| Perfil | E-mail | Senha |
|---|---|---|
| Administrador | `admin@lojaretro.com` | `Admin@123` |
| Cliente | crie uma em **Cadastrar** no topo do site | a sua escolha |

O administrador acessa o painel pelo link **Admin** no menu (produtos, fotos, plataformas,
categorias e pedidos). O cliente compra pela **Loja**.

## Roteiro para apresentar
1. **Loja** → filtrar por plataforma/categoria e buscar por nome.
2. Abrir um produto → **Entre para comprar** → **Cadastrar** (conta de cliente).
3. **Adicionar ao carrinho** → **Finalizar compra** → informar o endereço → **Confirmar pedido**.
4. **Sair**, entrar como **admin** → **Admin → Pedidos** → mudar o status do pedido.
5. **Admin → Produtos** → cadastrar um produto novo com fotos.

## Detalhes de jogo (para mostrar na apresentação)

| O quê | Como ver |
|---|---|
| **Barra de XP** no topo | Role a página: ela enche e o nível (LV) sobe |
| **Barra de HP** | Cometa um erro (ex.: senha errada): a vida cai |
| **Som 8 bits** | Botão **SOM: OFF** no topo (começa desligado) |
| **Moeda voando** | Adicione um produto ao carrinho: a moeda voa até o contador |
| **Cartões que viram** | Passe o mouse num produto: o verso mostra a descrição |
| **Raridade** | Comum, Raro, Épico e Lendário (cor da borda e selo); o admin escolhe no cadastro do produto |
| **Cupom VIDA EXTRA** | 10% de desconto automático na primeira compra de cada cliente |
| **Inventário e Fase completa** | O carrinho é um inventário com espaços; fechar o pedido mostra "FASE COMPLETA!" |
| **Game Over** | Abra um endereço que não existe (ex.: `/qualquer-coisa`) |
| **Código Konami** | Na página inicial: ↑ ↑ ↓ ↓ ← → ← → B A |

## Estrutura do projeto

| Pasta | O que tem |
|---|---|
| `Models/` | Classes que viram tabelas (Produto, Pedido, Usuario...) |
| `Data/` | `AppDbContext` (ligação com o banco) e `SeedDados` (dados iniciais) |
| `Migrations/` | Histórico da estrutura do banco (EF Core, Code First) |
| `Controllers/` | Loja, Carrinho, Pedidos e Home |
| `Areas/Admin/` | Painel administrativo (só perfil Admin) |
| `Areas/Identity/` | Telas de login e cadastro em português |
| `ViewModels/` | Classes feitas sob medida para cada formulário/tela |
| `Views/` | Telas em Razor (HTML + C#) |
| `wwwroot/` | CSS, scripts (`js/jogo.js` = efeitos de jogo), logo e as fotos enviadas (`img/produtos`) |

## Problemas comuns

- **`dotnet` não é reconhecido:** o .NET SDK não está instalado ou o terminal foi aberto antes da
  instalação. Instale e abra um terminal novo.
- **A porta 5077 já está em uso:** outra cópia do site está aberta. Feche-a ou rode
  `dotnet run --urls http://localhost:5090`.
- **Quero zerar tudo:** feche o site, apague os arquivos `lojaretro.db*` e rode de novo; o banco é
  recriado com os dados iniciais.
- **O site fica "preso" ao compilar (arquivo em uso):** há uma cópia antiga rodando; encerre-a.

## Observações
- O banco (`lojaretro.db`) e as fotos enviadas **não** vão para o GitHub; cada computador gera o seu.
- Não há pagamento online: o pedido nasce como "Aguardando pagamento" e o admin altera o status.
