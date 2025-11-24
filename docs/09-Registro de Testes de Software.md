# Registro de Testes de Software

<span style="color:red">Pré-requisitos: <a href="3-Projeto de Interface.md"> Projeto de Interface</a></span>, <a href="8-Plano de Testes de Software.md"> Plano de Testes de Software</a>


Para cada caso de teste definido no Plano de Testes de Software, realize o registro das evidências dos testes feitos na aplicação pela equipe, que comprovem que o critério de êxito foi alcançado (ou não!!!). Para isso, utilize uma ferramenta de captura de tela que mostre cada um dos casos de teste definidos (obs.: cada caso de teste deverá possuir um vídeo do tipo _screencast_ para caracterizar uma evidência do referido caso).


---


## CT01 – Cadastrar usuário

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-001 – O sistema deve permitir o cadastro de usuários (dono, quem encontrou, ONG). |
| **Descrição do Teste na Aplicação** | Na página inicial, o usuário clica em **“Criar conta”**, é redirecionado para o formulário de cadastro e preenche os campos obrigatórios (nome, e-mail e senha). Ao confirmar, o sistema registra o usuário e o redireciona para a página inicial autenticado. |
| **Critério de Êxito** | Cadastro realizado com sucesso e usuário autenticado. |
| **Registro de Evidência** | https://drive.google.com/file/d/15HqPtfK-Ln_qhki9YXyz3325MDt8wSv9/view?usp=sharing |


---


## CT02 – Registrar animal perdido

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-002 – O sistema deve permitir registrar um animal perdido com os dados necessários (foto, espécie, raça, porte, cor, última localização). |
| **Descrição do Teste na Aplicação** | Após realizar login, o usuário acessa o menu e seleciona **“Registrar pet perdido”**. Preenche todas as informações obrigatórias e confirma o envio. O registro aparece no mapa interativo com o marcador correspondente. |
| **Critério de Êxito** | O registro aparece corretamente no mapa interativo. |
| **Registro de Evidência** | https://drive.google.com/file/d/1pkXlM1aNMjvY7pvU6MkglQRZVG2x2X5L/view?usp=sharing |


---


## CT03 – Registrar animal encontrado

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-009 – O sistema deve permitir registrar um animal encontrado com os mesmos dados do registro de perdido. |
| **Descrição do Teste na Aplicação** | O usuário autenticado seleciona **“Registrar pet encontrado”**, preenche os dados necessários (incluindo geolocalização automática) e confirma. O registro surge no mapa com localização precisa. |
| **Critério de Êxito** | Registro exibido corretamente no mapa. |
| **Registro de Evidência** | https://drive.google.com/file/d/1L_KROSXGmY7XAstYkmvhxBEg-WwRATu5/view?usp=sharing |


---


## CT04 – Buscar animal no mapa com filtros

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-003 – Exibir mapa interativo com marcadores. <br>RF-004 – Permitir filtragem por região, data, espécie, porte e status. |
| **Descrição do Teste na Aplicação** | Na tela do mapa, o usuário aplica filtros como espécie “cachorro” e região desejada. O mapa atualiza os marcadores e exibe apenas os registros compatíveis com as escolhas feitas. |
| **Critério de Êxito** | O mapa exibe somente os resultados filtrados. |
| **Registro de Evidência** | https://drive.google.com/file/d/1VP830pGF2rXMk526Eu99_tmkX5XFXpA3/view?usp=sharing |


---


## CT05 – Contatar responsável pelo registro

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-006 – Sistema deve permitir contato rápido via mensagem interna ou e-mail. |
| **Descrição do Teste na Aplicação** | Ao clicar em um registro no mapa, o usuário encontra a opção **“Entrar em contato”**. O sistema abre o canal de envio com mensagem pré-preenchida e registra o envio, notificando o responsável. |
| **Critério de Êxito** | Mensagem enviada com sucesso e notificação gerada. |
| **Registro de Evidência** | https://drive.google.com/file/d/19nu_NG80cyDpLogt9tFP-aTVxU1mW-_2/view?usp=sharing |


---


## CT06 – Marcar registro como resolvido


| Item | Informação |
|---|---|
| **Requisito Associado** | RF-008 – O sistema deve permitir marcar um registro como resolvido. |
| **Descrição do Teste na Aplicação** | No perfil do usuário há uma lista com seus registros ativos. Ao selecionar **“Marcar como resolvido”**, o sistema atualiza o status e o registro não aparece mais como ativo no mapa ou nas pesquisas. |
| **Critério de Êxito** | Registro desaparece das buscas e do mapa como caso ativo. |
| **Registro de Evidência** | https://drive.google.com/file/d/13nVukjTL4DQNFJ2aKDGFIZYT-lCEEh6R/view?usp=sharing |


---


# Relatório de Testes de Software


## Resultados Gerais


Os testes demonstraram que o sistema atende à maior parte das funcionalidades previstas, permitindo que o usuário cadastre perfis, crie registros de animais perdidos ou encontrados, filtre dados no mapa e entre em contato com os responsáveis. De forma geral, o fluxo do sistema se mostrou intuitivo e funcional, possibilitando boa navegação e clareza no cumprimento dos requisitos.


## Pontos Fortes Identificados


- **Fluxo de uso objetivo e intuitivo**: As funcionalidades principais estão acessíveis diretamente no menu, facilitando o uso sem necessidade de treinamento.
- **Mapa interativo funcional**: Todos os registros realizados aparecem corretamente com seus marcadores.
- **Sistema de filtragem eficiente**: Permite restringir visualmente os resultados e facilita encontrar animais específicos.
- **Registro de contato funcional**: Mensagens são geradas e o sistema exibe corretamente a confirmação da ação.


Esses fatores contribuem para a **boa experiência do usuário**, tornando o sistema rápido, simples e eficaz para localizar ou registrar animais.



> **Links Úteis**:
> - [Ferramentas de Test para Java Script](https://geekflare.com/javascript-unit-testing/)
