# Plano de Testes de Software

<span style="color:red">Pré-requisitos: <a href="2-Especificação do Projeto.md"> Especificação do Projeto</a></span>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>

---

| **Caso de Teste** 	| **CT01 – Cadastrar usuário** |
|:---:	|:---:	|
| Requisito Associado | RF-001 - O sistema deve permitir o cadastro de usuários (dono, quem encontrou, ONG). |
| Objetivo do Teste 	| Verificar se o usuário consegue se cadastrar na aplicação. |
| Passos 	| - Acessar o navegador <br> - Informar o endereço da aplicação <br> - Clicar em "Criar conta" <br> - Preencher os campos obrigatórios (nome, e-mail, senha) <br> - Clicar em "Registrar" |
| Critério de Êxito | - O cadastro foi realizado com sucesso e o usuário é redirecionado para a página inicial autenticado. |

---

| **Caso de Teste** 	| **CT02 – Registrar animal perdido** |
|:---:	|:---:	|
| Requisito Associado | RF-002 - O sistema deve permitir registrar um animal perdido com dados: foto, espécie, raça, porte, cor, última localização. |
| Objetivo do Teste 	| Validar se o usuário consegue cadastrar um animal perdido de forma completa. |
| Passos 	| - Acessar o sistema autenticado <br> - Selecionar "Registrar pet perdido" <br> - Preencher todos os campos obrigatórios (foto, espécie, raça, porte, cor, localização) <br> - Confirmar registro |
| Critério de Êxito | - O registro é salvo e exibido corretamente no mapa interativo. |

---

| **Caso de Teste** 	| **CT03 – Registrar animal encontrado** |
|:---:	|:---:	|
| Requisito Associado | RF-009 - O sistema deve permitir registrar um animal encontrado com os mesmos dados de perdido. |
| Objetivo do Teste 	| Verificar se o usuário consegue cadastrar um animal encontrado com sucesso. |
| Passos 	| - Acessar o sistema autenticado <br> - Selecionar "Registrar pet encontrado" <br> - Preencher os dados obrigatórios (foto, espécie, porte, cor, localização automática via geolocalização) <br> - Confirmar registro |
| Critério de Êxito | - O registro é exibido no mapa com a localização correta. |

---

| **Caso de Teste** 	| **CT04 – Buscar animal no mapa com filtros** |
|:---:	|:---:	|
| Requisito Associado | RF-003 - Exibir mapa interativo com marcadores de animais perdidos e encontrados. <br> RF-004 - Permitir filtrar registros por: região, data, espécie, porte e status. |
| Objetivo do Teste 	| Validar se o usuário consegue realizar buscas e aplicar filtros no mapa. |
| Passos 	| - Acessar a tela de mapa <br> - Aplicar filtro de espécie "Cachorro" <br> - Aplicar filtro de região <br> - Verificar resultados no mapa |
| Critério de Êxito | - O mapa retorna apenas registros que atendem aos filtros aplicados. |

---

| **Caso de Teste** 	| **CT05 – Contatar responsável pelo registro** |
|:---:	|:---:	|
| Requisito Associado | RF-006 - O sistema deve oferecer opção de contato rápido mensagem interna ou envio de e-mail. |
| Objetivo do Teste 	| Verificar se o usuário consegue entrar em contato com o responsável por um registro. |
| Passos 	| - Selecionar um registro de pet no mapa <br> - Clicar na opção "Entrar em contato" <br> - Enviar mensagem <br> - Confirmar abertura do aplicativo com a mensagem pré-preenchida |
| Critério de Êxito | - A mensagem é enviada e salva e o recebidor deve ser notificado. |

---

| **Caso de Teste** 	| **CT06 – Marcar registro como resolvido** |
|:---:	|:---:	|
| Requisito Associado | RF-008 - O sistema deve permitir marcar um registro como “resolvido”. |
| Objetivo do Teste 	| Avaliar se o usuário consegue atualizar o status de um registro quando o animal foi reencontrado. |
| Passos 	| - Acessar o perfil do usuário <br> - Localizar registro ativo <br> - Selecionar "Marcar como resolvido" <br> - Confirmar alteração |
| Critério de Êxito | - O registro não aparece mais como ativo nas buscas. |

---
