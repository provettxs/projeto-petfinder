# Programação de Funcionalidades (INCLUIR A PROGRAMAÇAÕ DE FUNCIONALIDADE EM PROFUNDIDADE)

<span style="color:red">Pré-requisitos: <a href="2-Especificação do Projeto.md"> Especificação do Projeto</a></span>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>, <a href="4-Metodologia.md"> Metodologia</a>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>, <a href="5-Arquitetura da Solução.md"> Arquitetura da Solução</a>

### Tela Homepage

As estruturas de dados foram baseadas em HTML, CSS e C#.

Exemplo da tela homepage: 

<figure> 
  <img src="./img/home.jpeg">
</figure> 


#### Requisito atendido

| RF-01 | Deve permitir ao usuário registrar-se na aplicação. | ALTA |


#### Artefatos da funcionalidade

●index.cshtml

●HomeController.cs

#### Responsável

Lucas Puerta

---

### Tela de Cadastro

As estruturas de dados foram baseadas em HTML, CSS e C#.

Exemplo da tela de cadastro: 

<figure> 
  <img src="./img/cadastro.png">
</figure> 

#### Requisito atendido

| RF-01 | Deve permitir ao usuário registrar-se na aplicação.


#### Artefatos da funcionalidade

●index.cshtml

●Usuario.cs

●UsuariosController.cs


#### Responsável

Enzo Moreira


---


### Tela de Login

As estruturas de dados foram baseadas em HTML, CSS e C#.

Exemplo da tela de Login: 

<figure> 
  <img src="./img/login.png">
</figure> 

#### Requisito atendido

| RF-01 | Deve permitir ao usuário fazer o login na aplicação.



#### Artefatos da funcionalidade

●index.cshtml

●UsuariosController.cs


#### Responsável

Gabriel Domingues


---


### Tela Principal - Achados e perdidos

As estruturas de dados foram baseadas em HTML, CSS e C#.

Exemplo da tela de usuario:

<figure> 
  <img src="./img/telaprincipal.jpeg">
</figure> 


#### Requisito atendido

| RF-02 | O sistema deve permitir registrar um animal perdido com dados: foto, espécie, raça, porte, cor, última localização. | ALTA |

| RF-03 | O sistema deve exibir um mapa interativo com marcadores de animais perdidos e encontrados. | ALTA |

| RF-04 | O sistema deve permitir filtrar registros por: região, data, espécie, raça, porte e status (encontrado/perdido). | MEDIA |

| RF-05 | O sistema deve integrar API de geolocalização para preenchimento automático de endereço e coordenadas. | MEDIA |

#### Artefatos da funcionalidade


●Index.cshtml

●AnimalController.cs

●Animal.cs

●Localizacao.cs

LocalizacaoController.cs


#### Responsável

Leandro Amélio


---


### Tela de chat

As estruturas de dados foram baseadas em HTML, CSS e C#.

Exemplo da tela de chat:

<figure> 
  <img src="./img/chat.jpeg">
</figure> 


#### Requisito atendido

| RF-06 | O sistema deve oferecer opção de contato rápido via WhatsApp ou ligação telefônica a partir do registro. | BAIXA |


#### Artefatos da funcionalidade

●Index.cshtml

●Notificacao.cs

●NotificacaoController.cs



#### Responsável

Paulo Cezar

---

#### Instruções de acesso

Abra o navegador de Internet e informe a seguinte URL: http://petfinder-aghufbghe0gkexf8.canadaeast-01.azurewebsites.net/
