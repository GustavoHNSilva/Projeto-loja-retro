# LojaRetro

E-commerce de videogames antigos (Mega Drive, Super Nintendo etc.): jogos, consoles, acessórios e
colecionáveis. Projeto acadêmico em **ASP.NET Core MVC** com **Entity Framework Core (SQLite)** e
**ASP.NET Core Identity**.

## Como rodar (baixou, rodou)

### 1. Pré-requisito: .NET 8 SDK
Confira se já está instalado:

```
dotnet --version
```

Se der erro ou mostrar uma versão menor que 8, instale o **.NET 8 SDK**:
https://dotnet.microsoft.com/download/dotnet/8.0 (ou, no Windows: `winget install Microsoft.DotNet.SDK.8`).
Se estiver aberto algum terminal, feche e abra de novo depois de instalar.

### 2. Baixar o projeto

```
git clone https://github.com/GustavoHNSilva/Projeto-loja-retro.git
cd Projeto-loja-retro
```

(Ou use o botão verde **Code → Download ZIP** no GitHub e extraia a pasta.)

### 3. Rodar

**Windows:** dê dois cliques em `iniciar.bat`.

> Se baixou o `.zip`, **extraia tudo antes** (botão direito no zip → *Extrair tudo...*). Abrir o `iniciar.bat` de dentro do zip não funciona: o Windows copia só esse arquivo para uma pasta temporária.

**Qualquer sistema:**

```
dotnet run
```

Na primeira vez ele baixa os pacotes, cria o banco `lojaretro.db` sozinho e cadastra os dados iniciais.
Quando aparecer `Now listening on: http://localhost:5077`, abra **http://localhost:5077** no navegador
(no Windows ele abre sozinho). Para encerrar, feche a janela ou aperte `Ctrl+C`.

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
| `wwwroot/` | CSS, scripts e as fotos enviadas (`img/produtos`) |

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
