# Menuz: Cardápio Digital (Trabalho Final de Desenvolvimento Mobile)

Aplicativo mobile em **.NET MAUI** para restaurantes. O cliente faz o pedido pelo tablet da mesa, a cozinha recebe em tempo real e a gerência administra o cardápio, a equipe e as contas. Os dados ficam em um banco **PostgreSQL**, acessado por uma **API REST em ASP.NET Core**.

> **Origem do projeto:** este trabalho foi desenvolvido a partir do meu **Projeto Integrador**, o *Menuz*.
> Repositório original: **https://github.com/HenriqueVieira03/Menuz**
> Para a disciplina de Desenvolvimento Mobile, o projeto foi adaptado para atender aos requisitos do trabalho final: tela inicial com menu lateral (FlyoutPage), NavigationPage, TabbedPage, páginas modais, RadioButton, Toast, ListView e busca em tempo real nas listas. Os detalhes estão em [docs/Documentacao.md](docs/Documentacao.md).

---

## Entregáveis

| Item pedido | Onde está |
|---|---|
| Código-fonte da versão final | Este repositório (`ProjetoIntegradorMenuz/` = app, `Menuz.Api/` = API) |
| Documento com as funcionalidades e prints de todas as telas | [docs/Documentacao.pdf](docs/Documentacao.pdf) (versão para leitura no GitHub: [docs/Documentacao.md](docs/Documentacao.md)) |
| Diagrama Entidade-Relacionamento | [docs/diagrama-er.png](docs/diagrama-er.png) (vetorial: [docs/diagrama-er.svg](docs/diagrama-er.svg)) |
| Prints das telas | [docs/prints/](docs/prints/) |
| Vídeo de demonstração narrado | [Pasta do vídeo no Google Drive](https://drive.google.com/drive/folders/18VEyvpieFUel-p616b9d8RJMqTZYXClO?usp=sharing) |
| TDE1, TDE2 e TDE3 | Repositórios separados: [TDE1](https://github.com/RafaKammler/TDE1), [TDE2](https://github.com/RafaKammler/TDE2) e [TDE3](https://github.com/RafaKammler/TDE3) |

**Integrantes do grupo:** Rafael Kammler

---

## Funcionalidades

- **Tela inicial + menu lateral** com acesso a Cardápio, Área da equipe e Sobre o app.
- **Cardápio do cliente:** categorias, busca em tempo real, fotos e personalização do produto (tamanho, adicionais e ingredientes removíveis).
- **Pedido:** carrinho, envio para a cozinha, acompanhamento do status e fechamento da conta da mesa (pagamento simulado).
- **Cozinha (KDS):** os pedidos chegam em tempo real (SignalR) e o status avança: recebido → em preparo → pronto → entregue.
- **Gerência:**
  - indicadores do dia;
  - pedidos e mesas abertas;
  - **CRUD de produtos e categorias**;
  - cadastro e edição de usuários (cozinha/gerência);
  - aparência do app (nome, cor e tema).

## Requisitos do trabalho × implementação

| Requisito | Implementação |
|---|---|
| Label, Entry (Textbox), Button | Em todas as telas e formulários |
| CheckBox | Opção "Removível" dos ingredientes, na edição de produto |
| RadioButton / RadioGroup | Perfil do usuário (Cozinha / Gerência) em `UserEditPage` |
| Image (ImageView) | Fotos dos produtos no cardápio e na edição de produto |
| ListView / CollectionView | `ListView` no menu lateral; `CollectionView` nas listas de produtos, pedidos e carrinho |
| Toast | `CommunityToolkit.Maui` (`Services/Notify.cs`): item adicionado, produto salvo ou excluído, categoria criada etc. |
| Grid | Base do layout de todas as telas |
| FlyoutPage | `Views/MainFlyoutPage.xaml` (raiz do app) |
| NavigationPage | Detail do Flyout: tela inicial → "Sobre o app" (`PushAsync`) |
| TabbedPage | `Views/AboutPage.xaml` (abas "O app", "Como usar" e "Tecnologias") |
| Navegação modal | "Pedido enviado" e "Pagamento confirmado" (`PushModalAsync`) |
| CRUD completo | Produtos e categorias (criar, listar, editar e excluir); usuários (criar, listar e editar) |
| Banco com 3+ tabelas (texto, número, booleano) | PostgreSQL com 10 tabelas (ver diagrama ER) |
| DAO ou equivalente | API: `MenuzDbContext` (Entity Framework Core). App: `AdminApiService` e `MenuApiService` (camada de acesso a dados usada pelos ViewModels) |
| Formulários com validação | Produto (nome, categoria, preço, variações) e usuário (login, nome, senha e confirmação) |
| Listas com filtro em tempo real | `SearchBar` no cardápio do cliente, em produtos e em usuários da gerência |
| Confirmação de exclusão | Produto, categoria e cancelamento de pedido (`DisplayAlertAsync`) |
| MVVM | `Models/`, `Views/` e `ViewModels/` com CommunityToolkit.Mvvm (`[ObservableProperty]` e `[RelayCommand]`) |

> **Sobre o SQLite:** o enunciado pede "SQLite **ou similar**". O projeto usa **PostgreSQL**, um banco relacional como o SQLite. Ele fica num servidor (via Docker) e é acessado por uma API própria, porque vários aparelhos compartilham os mesmos dados: os tablets das mesas, a cozinha e a gerência.

---

## Estrutura do projeto

```
TrabalhoFinalMobile/
├── ProjetoIntegradorMenuz/        # App .NET MAUI (Android, Windows, iOS, macOS)
│   ├── Models/                    # Modelos/DTOs (Category, Product, Order, Bill, User...)
│   ├── ViewModels/                # Lógica das telas (MVVM, CommunityToolkit.Mvvm)
│   ├── Views/                     # Telas XAML (HomePage, MenuPage, ManagerPage, ...)
│   ├── Services/                  # Acesso à API (DAO), sessão, carrinho, navegação, Toast
│   ├── Controls/                  # Componentes visuais próprios (MzButton, MzIcon, ...)
│   ├── Resources/                 # Estilos, fontes, ícone e imagens
│   ├── AppShell.xaml              # Navegação Shell do cardápio e da área da equipe
│   └── MauiProgram.cs             # Injeção de dependência (serviços, ViewModels e Views)
├── Menuz.Api/                     # API REST ASP.NET Core
│   ├── Controllers/               # Endpoints (menu, pedidos, contas, admin, auth)
│   ├── Data/                      # MenuzDbContext (EF Core) e DbSeeder (dados de exemplo)
│   ├── Models/                    # Entidades do banco
│   ├── Migrations/                # Migrations do Entity Framework
│   ├── Hubs/                      # SignalR (pedidos em tempo real)
│   └── Services/                  # JWT e upload de imagens
├── docs/                          # Documentação, diagrama ER e prints
└── docker-compose.yml             # PostgreSQL 16
```

## Navegação do app

```mermaid
flowchart LR
    W[Janela] --> F[MainFlyoutPage<br/>FlyoutPage]
    F -->|Flyout| L[Menu lateral<br/>ListView]
    F -->|Detail| N[NavigationPage]
    N --> H[HomePage<br/>tela inicial]
    H -->|PushAsync| A[AboutPage<br/>TabbedPage]
    H -->|Cardápio / Equipe| S[AppShell]
    S --> M[MenuPage] --> C[CartPage] -->|PushModalAsync| OS[OrderSuccessPage]
    M --> MO[MyOrdersPage] --> CB[CloseBillPage] -->|PushModalAsync| PD[PaymentDonePage]
    M --> LG[LoginPage] --> K[KitchenPage]
    LG --> MG[ManagerPage] --> PE[ProductEditPage]
    MG --> UE[UserEditPage]
```

---

## Como executar

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download) com a workload **MAUI** (`dotnet workload install maui`)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para o PostgreSQL)
- Visual Studio 2026 (opcional) ou um emulador Android

### 1. Banco de dados (PostgreSQL)
```bash
docker compose up -d
```
Isso sobe o PostgreSQL 16 na porta `5432` (banco `menuz`, usuário e senha `postgres`).

> Se aparecer o erro *"container name /menuz-postgres is already in use"*, o container já existe (de outra pasta). Basta ligá-lo com `docker start menuz-postgres`.

### 2. API
```bash
cd Menuz.Api
dotnet run
```
- A API sobe em `http://localhost:5080`. O Swagger fica em `http://localhost:5080/swagger`.
- Em ambiente de desenvolvimento, a API **aplica as migrations e cria os dados de exemplo automaticamente**: 4 categorias, 11 produtos e 2 usuários.

### 3. App
Pelo Visual Studio, abra `ProjetoIntegradorMenuz.slnx`, escolha o destino (Windows Machine ou Android Emulator) e execute. Pela linha de comando:
```bash
# Windows
dotnet build ProjetoIntegradorMenuz -t:Run -f net10.0-windows10.0.19041.0
# Android (emulador aberto)
dotnet build ProjetoIntegradorMenuz -t:Run -f net10.0-android
```
O endereço da API fica em `ProjetoIntegradorMenuz/Services/ApiConfig.cs`:
- **Emulador Android:** `http://10.0.2.2:5080/` (já configurado; é o `localhost` do PC visto de dentro do emulador).
- **Aparelho físico:** troque pelo IP do PC na rede, por exemplo `http://192.168.0.10:5080/`.

### Usuários de demonstração (criados pelo seed)
| Perfil | Usuário | Senha |
|---|---|---|
| Gerência | `gerente` | `gerente123` |
| Cozinha | `cozinha` | `cozinha123` |

---

## Tecnologias
- **.NET MAUI** (.NET 10), **CommunityToolkit.Mvvm** e **CommunityToolkit.Maui**
- **ASP.NET Core Web API**, **Entity Framework Core** e **Npgsql**
- **PostgreSQL 16** (Docker)
- **SignalR** para pedidos em tempo real
- **JWT** para a autenticação da equipe
