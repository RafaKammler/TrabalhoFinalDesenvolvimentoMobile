# Menuz: Cardápio Digital

**Trabalho Final: Desenvolvimento Mobile**
URI Erechim, turma 2024T2. Professor: Daniel Menin Tortelli.
Integrantes: Rafael Kammler
Repositório do trabalho: https://github.com/RafaKammler/TrabalhoFinalDesenvolvimentoMobile
Vídeo de demonstração: https://drive.google.com/drive/folders/18VEyvpieFUel-p616b9d8RJMqTZYXClO?usp=sharing
Projeto original (Projeto Integrador): https://github.com/HenriqueVieira03/Menuz

---

## 1. Descrição do sistema

O **Menuz** é um cardápio digital para restaurantes, desenvolvido em **.NET MAUI**. O mesmo aplicativo atende três tipos de usuário:

- **Cliente (tablet da mesa):** navega pelo cardápio, pesquisa produtos, personaliza o pedido, envia para a cozinha, acompanha o preparo e fecha a conta da mesa.
- **Cozinha (KDS):** recebe os pedidos em tempo real e avança o status: recebido → em preparo → pronto → entregue.
- **Gerência:** acompanha indicadores, pedidos e mesas abertas. Mantém o cardápio (CRUD de produtos e categorias), os usuários da equipe e a aparência do app.

Os dados ficam em um banco **PostgreSQL**, acessado por uma **API REST em ASP.NET Core** (projeto `Menuz.Api`). Assim, todos os aparelhos do restaurante enxergam o mesmo cardápio e os mesmos pedidos.

## 2. Origem do projeto

Este trabalho foi construído **a partir do meu Projeto Integrador, o Menuz**, cujo repositório original é:
**https://github.com/HenriqueVieira03/Menuz**

O Projeto Integrador já tinha o cardápio, o fluxo de pedidos, a tela da cozinha e o painel da gerência. Para o trabalho final de Desenvolvimento Mobile, foram feitas as adaptações abaixo, que cobrem os requisitos da disciplina:

| Adaptação | Motivo (requisito) |
|---|---|
| Tela inicial (`HomePage`) com menu lateral (`MainFlyoutPage`) | Tela inicial com navegação clara; **Flyout Pages** |
| Tela inicial dentro de uma `NavigationPage` | **Navigation Pages** |
| Tela "Sobre o app" como `TabbedPage` com 3 abas | **Tabbed Pages** |
| "Pedido enviado" e "Pagamento confirmado" abertos com `PushModalAsync` | **ContentPage Modal Navigation** |
| Menu lateral com `ListView` | **ListView** |
| Perfil do usuário com `RadioButton` | **RadioButton / RadioGroup** |
| Mensagens com `Toast` (CommunityToolkit.Maui) | **Toast / Snackbar** |
| `SearchBar` no cardápio, em produtos e em usuários | **Filtros de pesquisa em tempo real** |
| Ícones redesenhados sem recorte no Windows | Usabilidade |

## 3. Arquitetura

### 3.1 MVVM
O app segue o padrão **MVVM (Model–View–ViewModel)**, com o pacote **CommunityToolkit.Mvvm**:

- **Models** (`ProjetoIntegradorMenuz/Models`): dados que vêm da API (produto, categoria, pedido, conta, usuário).
- **Views** (`ProjetoIntegradorMenuz/Views`): telas em XAML, ligadas ao ViewModel por *data binding*.
- **ViewModels** (`ProjetoIntegradorMenuz/ViewModels`): estado da tela (`[ObservableProperty]`), ações (`[RelayCommand]`), validação dos formulários e filtros.
- **Services** (`ProjetoIntegradorMenuz/Services`): acesso a dados (API), sessão da equipe, carrinho, navegação e mensagens.

As Views, os ViewModels e os Services são registrados por **injeção de dependência** em `MauiProgram.cs`.

### 3.2 Acesso a dados (DAO)
O acesso a dados fica em duas camadas, que juntas fazem o papel do **DAO**:

1. **API (`Menuz.Api`):** o `MenuzDbContext` (Entity Framework Core) faz a persistência no PostgreSQL. Os *controllers* expõem as operações de CRUD (`GET`, `POST`, `PUT`, `DELETE`).
2. **App:** as classes `MenuApiService` e `AdminApiService` concentram todas as chamadas de dados. Os ViewModels não acessam o banco nem montam requisições HTTP: chamam métodos como `GetProductsAsync`, `CreateProductAsync`, `UpdateProductAsync` e `DeleteProductAsync`.

### 3.3 Por que PostgreSQL e não SQLite
O enunciado pede **"SQLite ou similar"**. Foi usado o **PostgreSQL**, que também é um banco relacional, pelo cenário do sistema:

- vários aparelhos (tablets das mesas, cozinha e gerência) precisam ver e alterar **os mesmos dados ao mesmo tempo**;
- um SQLite local deixaria cada aparelho com uma cópia isolada.

O banco roda em Docker e é criado automaticamente pelas *migrations* do Entity Framework.

## 4. Banco de dados

O banco tem **10 tabelas**, com campos de texto, numéricos, booleanos e de data/hora:

| Tabela | Conteúdo | Exemplos de tipos |
|---|---|---|
| `Categories` | Categorias do cardápio | texto, número |
| `Products` | Produtos (nome, descrição, preço, foto, disponível) | texto, decimal, **booleano** |
| `ProductSizes` | Tamanhos do produto e acréscimo de preço | texto, decimal |
| `ProductAddons` | Adicionais pagos | texto, decimal |
| `ProductIngredients` | Ingredientes (removível ou não) | texto, **booleano** |
| `Orders` | Pedidos (mesa, status, total, horários) | número, decimal, data/hora |
| `OrderItems` | Itens do pedido, com o nome e o preço da época | texto, número, decimal, lista |
| `Bills` | Conta da mesa (aberta/paga) | número, texto, decimal, data/hora |
| `Users` | Equipe (login, perfil, ativo) | texto, **booleano**, data/hora |
| `Settings` | Aparência do app (nome, cor, tema) | texto |

### Diagrama Entidade-Relacionamento

![Diagrama ER](diagrama-er.png)

Relacionamentos:
- uma **categoria** tem vários **produtos** (1:N);
- um **produto** tem vários **tamanhos**, **adicionais** e **ingredientes** (1:N, com exclusão em cascata);
- uma **conta** agrupa vários **pedidos** da mesa (0..1:N);
- um **pedido** tem vários **itens** (1:N).

`OrderItems.ProductId` é só uma referência lógica, sem chave estrangeira. O item guarda o nome, as escolhas e o preço do momento da compra, para o histórico continuar correto mesmo se o produto for alterado ou excluído depois.

## 5. Requisitos atendidos

| Requisito do trabalho | Onde aparece no app |
|---|---|
| **Label (TextView)** | Todas as telas |
| **Entry (EditText)** | Login, edição de produto, edição de usuário, aparência |
| **Button** | Todas as telas (botões nativos e o componente `MzButton`) |
| **CheckBox** | Opção "Removível" dos ingredientes, na edição de produto |
| **RadioButton / RadioGroup** | Perfil Cozinha/Gerência na edição de usuário |
| **Image (ImageView)** | Fotos no cardápio, no detalhe do produto e na edição de produto |
| **ListView / CollectionView** | Menu lateral (`ListView`); cardápio, carrinho e listas da gerência (`CollectionView`) |
| **Toast** | Item adicionado, produto/usuário salvo, exclusões, categoria criada etc. |
| **Grid** | Base do layout de todas as telas |
| **FlyoutPage** | `MainFlyoutPage` (menu lateral da tela inicial) |
| **NavigationPage** | Tela inicial → Sobre o app |
| **TabbedPage** | Sobre o app (3 abas) |
| **Modal** | Pedido enviado e Pagamento confirmado |
| **Outros componentes vistos em aula** | `SearchBar`, `Switch`, `Picker`, `ActivityIndicator`, `ScrollView`, `Border`, `Editor` (descrição) |
| **CRUD** | Produtos e categorias (criar, listar, editar e excluir); usuários (criar, listar e editar) |
| **3+ tabelas com texto, número e booleano** | 10 tabelas no PostgreSQL |
| **DAO ou equivalente** | `MenuzDbContext` na API; `AdminApiService` e `MenuApiService` no app |
| **Tela inicial com navegação clara** | `HomePage` com o menu lateral |
| **Formulários com validação** | Produto e usuário (mensagem de erro sem sair da tela) |
| **Listas com filtro em tempo real** | `SearchBar` no cardápio, em produtos e em usuários |
| **Tela de edição** | `ProductEditPage` e `UserEditPage` |
| **Confirmação de exclusão** | Produto, categoria e cancelamento de pedido |
| **MVVM** | Pastas `Models`, `Views` e `ViewModels` (CommunityToolkit.Mvvm) |

## 6. Telas do sistema

Os prints foram tirados do app rodando no Windows, em uma janela de 1280×800 (tablet na horizontal). No celular, o mesmo layout se adapta: as categorias viram abas no topo e o painel do pedido vira uma barra inferior.

### 6.1 Tela inicial
![Tela inicial](prints/01-inicio.png)

Primeira tela do app, dentro de uma **NavigationPage**, que é o *Detail* da **FlyoutPage**:
- o botão principal leva direto ao cardápio;
- os cartões levam às áreas do app: Cardápio, Área da equipe e Sobre o app;
- o ícone ☰ no canto superior abre o menu lateral.

### 6.2 Menu lateral (FlyoutPage)
![Menu lateral](prints/02-menu-lateral.png)

*Flyout* da `MainFlyoutPage`. Os itens são exibidos em um **ListView** e o cabeçalho mostra o nome do estabelecimento e a mesa configurada no tablet.

### 6.3 Sobre o app (TabbedPage)
![Sobre o app - aba O app](prints/03-sobre-o-app.png)

A tela "Sobre o app" é uma **TabbedPage** com três abas, aberta por cima da tela inicial com `PushAsync`. Na barra superior aparece a seta de voltar da NavigationPage. A primeira aba resume o sistema e as funcionalidades.

![Sobre o app - aba Como usar](prints/04-sobre-como-usar.png)

A aba **Como usar** traz o passo a passo do cliente e da equipe.

![Sobre o app - aba Tecnologias](prints/05-sobre-tecnologias.png)

A aba **Tecnologias** mostra as tecnologias e a arquitetura do app.

### 6.4 Cardápio
![Cardápio](prints/06-cardapio.png)

Tela principal do cliente:
- **à esquerda:** as categorias, com a quantidade de itens de cada uma;
- **no centro:** os produtos (**CollectionView** em grade, com **Image**, nome, descrição e preço);
- **à direita:** o pedido em montagem.

O botão **+** adiciona o produto e mostra um **Toast**. A seta no canto superior esquerdo volta para a tela inicial.

### 6.5 Busca em tempo real no cardápio
![Busca no cardápio](prints/07-cardapio-busca.png)

A **SearchBar** filtra os produtos a cada letra digitada, por nome ou descrição, sem diferenciar maiúsculas nem acentos. O contador "3 itens" acompanha o resultado.

### 6.6 Personalização do produto
![Personalizar produto](prints/08-personalizar-produto.png)

Ao tocar em um produto, abre o detalhe para personalizar:
- tamanho (escolha única e obrigatória);
- adicionais (opcionais, com custo);
- ingredientes que podem ser retirados;
- quantidade.

O preço do botão "Adicionar ao pedido" é recalculado a cada escolha.

### 6.7 Revisar pedido (carrinho)
![Carrinho](prints/09-carrinho.png)

Lista os itens com as escolhas, a quantidade (± e Remover) e o resumo com o total. O botão **Enviar para a cozinha** grava o pedido pela API e avisa a cozinha em tempo real.

### 6.8 Pedido enviado (página modal)
![Pedido enviado](prints/10-pedido-enviado-modal.png)

Confirmação aberta como **página modal** (`PushModalAsync`). O cliente escolhe entre acompanhar o pedido ou voltar ao cardápio. O botão voltar do Android também fecha o modal.

### 6.9 Meus pedidos
![Meus pedidos](prints/11-meus-pedidos.png)

Mostra os pedidos da conta da mesa e o status de cada um (Recebido, Em preparo, Pronto, Entregue), além do total acumulado da conta. O botão **Fechar conta** fica no rodapé.

### 6.10 Fechar conta
![Fechar conta](prints/12-fechar-conta.png)

Resumo da conta da mesa. Enquanto ainda há pedido em preparo, o pagamento fica bloqueado e o aviso explica o motivo. Essa regra também é validada na API.

### 6.11 Pagamento confirmado (página modal)
![Pagamento confirmado](prints/15-pagamento-confirmado-modal.png)

Comprovante do pagamento simulado, também em **página modal**. Ao concluir, o app volta ao cardápio, e o próximo pedido da mesa abre uma conta nova.

### 6.12 Acesso da equipe (login)
![Login da equipe](prints/13-login-equipe.png)

Login da cozinha e da gerência, com campos **Entry** para usuário e senha. O botão "Entrar" só habilita com os dois campos preenchidos. A autenticação usa JWT, e cada perfil é levado para a sua tela.

### 6.13 Cozinha (KDS)
![Cozinha](prints/14-cozinha.png)

Painel da cozinha:
- os pedidos chegam **em tempo real** (SignalR, indicador "Ao vivo");
- o botão do cartão avança o status: Iniciar preparo → Marcar como pronto → Entregue;
- pedidos entregues saem do painel.

### 6.14 Gerência: visão geral
![Visão geral](prints/16-gerencia-visao-geral.png)

Indicadores do dia: faturamento, pedidos, ticket médio, contas fechadas, tempo até ficar pronto e até a entrega, e os produtos mais vendidos. O menu à esquerda dá acesso às demais áreas da gerência.

### 6.15 Gerência: pedidos
![Pedidos](prints/17-gerencia-pedidos.png)

Lista dos pedidos do dia, com mesa, itens, total e status. Também permite cancelar um pedido, com confirmação antes.

### 6.16 Gerência: mesas
![Mesas](prints/18-gerencia-mesas.png)

Contas abertas por mesa, atualizadas automaticamente. A gerência pode encerrar uma conta, com confirmação antes. No print, nenhuma mesa estava com conta aberta.

### 6.17 Gerência: cardápio (CRUD de produtos e categorias)
![Cardápio da gerência](prints/19-gerencia-cardapio.png)

Listagem (**Read**) dos produtos, com categoria, preço e situação:
- filtro por categoria nos chips do topo;
- botões **Nova categoria** e **Novo produto** (**Create**);
- lápis para editar (**Update**);
- toque no selo de situação para disponibilizar ou indisponibilizar o produto.

![Busca de produtos](prints/20-gerencia-cardapio-busca.png)

A **SearchBar** filtra em tempo real por nome do produto ou categoria e combina com o filtro de categoria.

![Nova categoria](prints/28-nova-categoria.png)

Cadastro de categoria em uma caixa de diálogo. A categoria selecionada também pode ser renomeada ou excluída. A exclusão pede confirmação e só é permitida para categorias sem produtos.

### 6.18 Edição de produto
![Editar produto](prints/21-editar-produto.png)

Tela de edição (**Update**) com os campos:
- nome e descrição (**Entry**/**Editor**);
- preço;
- categoria (**Picker**);
- disponibilidade (**Switch**);
- foto (envio de arquivo ou link, com pré-visualização em **Image**).

![Variações do produto](prints/22-editar-produto-variacoes.png)

Mais abaixo ficam as variações: tamanhos com acréscimo, adicionais com preço e ingredientes. O **CheckBox** "Removível" indica se o cliente pode pedir o produto sem aquele ingrediente.

![Confirmação de exclusão](prints/23-confirmacao-exclusao.png)

**Delete** com **confirmação de exclusão**: o diálogo explica as consequências e só exclui se o usuário confirmar.

![Validação do formulário](prints/24-novo-produto-validacao.png)

Cadastro de produto (**Create**) com **validação**. Ao tentar salvar sem nome, sem categoria ou com preço inválido, a mensagem de erro aparece no rodapé e nada é gravado.

### 6.19 Gerência: usuários
![Usuários](prints/25-gerencia-usuarios.png)

Lista da equipe com nome, login, perfil e situação. A **SearchBar** filtra em tempo real por nome, login ou perfil. O botão **Novo usuário** abre o cadastro.

![Editar usuário](prints/26-editar-usuario.png)

Cadastro e edição de usuário:
- o perfil é escolhido com **RadioButton** (Cozinha ou Gerência, escolha exclusiva);
- o acesso é ativado ou desativado com **Switch**.

Validações:
- login de 3 a 40 caracteres (letras minúsculas, números, ponto, hífen e sublinhado);
- nome obrigatório;
- senha de no mínimo 6 caracteres, com confirmação.

### 6.20 Gerência: aparência
![Aparência](prints/27-gerencia-aparencia.png)

Personalização do app em todos os aparelhos: nome do estabelecimento, cor de destaque e tema (claro ou escuro), com pré-visualização ao vivo antes de salvar.

## 7. Instruções de execução

1. **Banco:** `docker compose up -d` na pasta do projeto (PostgreSQL 16 na porta 5432).
2. **API:** `cd Menuz.Api` e `dotnet run`. A API sobe em `http://localhost:5080`, aplica as *migrations* e cria os dados de exemplo.
3. **App:** abra `ProjetoIntegradorMenuz.slnx` no Visual Studio e execute no **Windows** ou no **emulador Android**. No emulador, a API é acessada em `http://10.0.2.2:5080`.
4. **Usuários de demonstração:** gerência `gerente` / `gerente123` e cozinha `cozinha` / `cozinha123`.

Mais detalhes no `README.md` do repositório.

## 8. Considerações

- **Componentes próprios:** além dos componentes nativos, o projeto tem componentes visuais próprios (`MzButton`, `MzIcon`, `StatusBadge`, `AlertBanner`), para manter o mesmo visual em Android e Windows. Os ícones são vetoriais, desenhados a partir de coordenadas SVG.
- **ListView:** a partir do .NET MAUI 10, o `ListView` é marcado como obsoleto, e a Microsoft recomenda o `CollectionView`. Ele foi mantido no menu lateral porque é pedido no enunciado. Nas demais listas foi usado o `CollectionView`.
- **Toast no Windows:** no Android o Toast é a mensagem nativa. No Windows, o CommunityToolkit usa as notificações do sistema, que podem não aparecer em apps não empacotados. A ação é concluída da mesma forma.
- **Tempo real:** a cozinha e a gerência recebem novos pedidos e mudanças de status por SignalR, sem precisar atualizar a tela.
- **Segurança:** as senhas são gravadas apenas como *hash* (PBKDF2), e as rotas da equipe exigem token JWT com o perfil correto.
