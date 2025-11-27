# Registro de Testes de Software


---


## CT01 – Cadastrar usuário

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-001 – O sistema deve permitir o cadastro de usuários (dono, quem encontrou, ONG). |
| **Descrição do Teste na Aplicação** | Na página inicial, o usuário clica em **“Criar conta”**, é redirecionado para o formulário de cadastro e preenche os campos obrigatórios (nome, e-mail e senha). Ao confirmar, o sistema registra o usuário e o redireciona para a página inicial autenticado. |
| **Critério de Êxito** | Cadastro realizado com sucesso e usuário autenticado. |
| **Registro de Evidência** | https://drive.google.com/file/d/15ZGf2J-u3x7QNbJ63lKI_5Qyjn42mY2D/view?usp=drive_link |


---


## CT02 – Registrar animal perdido

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-002 – O sistema deve permitir registrar um animal perdido com os dados necessários (foto, espécie, raça, porte, cor, última localização). |
| **Descrição do Teste na Aplicação** | Após realizar login, o usuário acessa o menu e seleciona **“Registrar pet perdido”**. Preenche todas as informações obrigatórias e confirma o envio. O registro aparece no mapa interativo com o marcador correspondente. |
| **Critério de Êxito** | O registro aparece corretamente no mapa interativo. |
| **Registro de Evidência** | https://drive.google.com/file/d/1wI0z6alqgv_rpOCjtUtm9MHyYaKb0Rdt/view?usp=drive_link |


---


## CT03 – Registrar animal encontrado

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-009 – O sistema deve permitir registrar um animal encontrado com os mesmos dados do registro de perdido. |
| **Descrição do Teste na Aplicação** | O usuário autenticado seleciona **“Registrar pet encontrado”**, preenche os dados necessários (incluindo geolocalização automática) e confirma. O registro surge no mapa com localização precisa. |
| **Critério de Êxito** | Registro exibido corretamente no mapa. |
| **Registro de Evidência** | https://drive.google.com/file/d/1AUupf3adc1zWtnOWJ8QMubquw0AuyjPT/view?usp=drive_link |


---


## CT04 – Buscar animal no mapa com filtros

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-003 – Exibir mapa interativo com marcadores. <br>RF-004 – Permitir filtragem por região, data, espécie, porte e status. |
| **Descrição do Teste na Aplicação** | Na tela do mapa, o usuário aplica filtros como espécie “cachorro” e região desejada. O mapa atualiza os marcadores e exibe apenas os registros compatíveis com as escolhas feitas. |
| **Critério de Êxito** | O mapa exibe somente os resultados filtrados. |
| **Registro de Evidência** | https://drive.google.com/file/d/1BGaiR0cBmHyNX1YQ2LoX_lky1kvOyFdg/view?usp=drive_link |


---


## CT05 – Contatar responsável pelo registro

| Item | Informação |
|---|---|
| **Requisito Associado** | RF-006 – Sistema deve permitir contato rápido via mensagem interna ou e-mail. |
| **Descrição do Teste na Aplicação** | Ao clicar em um registro no mapa, o usuário encontra a opção **“Entrar em contato”**. O sistema abre o canal de envio com mensagem pré-preenchida e registra o envio, notificando o responsável. |
| **Critério de Êxito** | Mensagem enviada com sucesso e notificação gerada. |
| **Registro de Evidência** | https://drive.google.com/file/d/1gN4J-A8MRlgz-nFmXJA1RSsSaetCt-M9/view?usp=drive_link |


---


## CT06 – Marcar registro como resolvido


| Item | Informação |
|---|---|
| **Requisito Associado** | RF-008 – O sistema deve permitir marcar um registro como resolvido. |
| **Descrição do Teste na Aplicação** | No perfil do usuário há uma lista com seus registros ativos. Ao selecionar **“Marcar como resolvido”**, o sistema atualiza o status e o registro não aparece mais como ativo no mapa ou nas pesquisas. |
| **Critério de Êxito** | Registro desaparece das buscas e do mapa como caso ativo. |
| **Registro de Evidência** | https://drive.google.com/file/d/1RgKmRWizd4bBPkuh397UC4ESWNTdfhgb/view?usp=drive_link |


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
