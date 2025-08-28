# Especificações do Projeto

Esta seção descreve a especificação do projeto **Pet Finder** a partir da perspectiva do usuário, detalhando as personas envolvidas, suas necessidades e como a solução será estruturada para atendê-las. A definição clara desses elementos é fundamental para guiar o desenvolvimento da aplicação, garantindo que o produto final seja intuitivo, eficiente e alinhado com os objetivos de negócio.

Para traduzir o problema e a ideia de solução em requisitos técnicos tangíveis, foram utilizadas técnicas como a elaboração de **personas e histórias de usuário**. Essas ferramentas permitem visualizar os usuários reais do sistema, suas dores, objetivos e expectativas. Além disso, a partir dessas histórias, foram derivados os **requisitos funcionais** (o que o sistema deve fazer) e **não funcionais** (como o sistema deve performar), que servirão como base para a arquitetura da solução e para a priorização das funcionalidades a serem implementadas.

O projeto está sujeito a **restrições específicas**, como o foco principal no desenvolvimento back-end utilizando os conhecimentos obtidos pelos respectivos microfundamentos do Eixo 2, e a necessidade de uma interface front-end minimalista e funcional, e o prazo delimitado pelo calendário acadêmico.

## Personas

## Persona 1:
<img src="https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-petfinder/blob/main/docs/img/MariaSilva1.png" alt="Persona1"/>

## Persona 2:
<img src="https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-petfinder/blob/main/docs/img/Jo%C3%A3oSantos1.png" alt="Persona2"/>

## Persona 3:
<img src="https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-petfinder/blob/main/docs/img/DraCarlaMendes1.png" alt="Persona3"/>

## Persona 4:
<img src="https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-petfinder/blob/main/docs/img/RicardoAlmeida1.png" alt="Persona4"/>

## Persona 5:
<img src="https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t8-petfinder/blob/main/docs/img/TatianeOliveira1.png" alt="Persona5"/>

## Histórias de Usuários

Com base na análise das personas forma identificadas as seguintes histórias de usuários:

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
|Maria Silva  | Uma plataforma confiável com registros centralizados de animais desaparecidos           | Encontrar minha cachorra Luna com mais segurança e sem depender apenas de redes sociais              |
|João Santos       | Um sistema fácil para registrar o animal encontrado com foto e localização                 | Conseguir contato rápido com o dono ou uma instituição |
|Dra. Carla Mendes       | Um sistema unificado com registros confiáveis de animais perdidos e encontrados                 | Reduzir o tempo de permanência dos animais no abrigo e otimizar a devolução |
|Ricardo Almeida       | Uma plataforma com mapa interativo e marcadores de casos de animais perdidos                 | Facilitar a conexão entre quem perdeu e quem encontrou o pet |
|Tatiane Oliveira       | Uma ferramenta profissional para consultar e registrar casos de pets desaparecidos                 | Ajudar meus clientes de forma confiável e acompanhar melhor os casos |

## Requisitos

As tabelas que se seguem apresentam os requisitos funcionais e não funcionais que detalham o escopo do projeto.

### Requisitos Funcionais

|ID    | Descrição do Requisito  | Prioridade |
|------|-----------------------------------------|----|
|RF-001| O sistema deve permitir o cadastro de usuários (dono, quem encontrou, ONG).| ALTA | 
|RF-002| O sistema deve permitir registrar um animal perdido com dados: foto, espécie, raça, porte, cor, última localização.| ALTA |
|RF-003| O sistema deve exibir um mapa interativo com marcadores de animais perdidos e encontrados.| ALTA |
|RF-004| O sistema deve permitir filtrar registros por: região, data, espécie, raça, porte e status (encontrado/perdido).| MÉDIA |
|RF-005| O sistema deve integrar API de geolocalização para preenchimento automático de endereço e coordenadas.| MÉDIA |
|RF-006| O sistema deve oferecer opção de contato rápido via WhatsApp ou ligação telefônica a partir do registro.| ALTA |
|RF-007| O sistema deve enviar notificações por e-mail para usuários com registros compatíveis.| BAIXA |
|RF-008| O sistema deve permitir marcar um registro como “resolvido” (animal encontrado ou devolvido).| MÉDIA |
|RF-009| O sistema deve permitir registrar um animal encontrado com os mesmos dados de perdido.| ALTA |

### Requisitos não Funcionais

|ID     | Descrição do Requisito  |Prioridade |
|-------|-------------------------|----|
|RNF-001| O sistema deve ser responsivo e funcionar em dispositivos móveis e desktop. | ALTA | 
|RNF-002| A interface deve ser simples, intuitiva e acessível. |  ALTA | 
|RNF-003| O código deve ser versionado no GitHub e documentado. |  MÉDIA | 

## Restrições

O projeto está restrito pelos itens apresentados na tabela a seguir.

|ID| Restrição                                             |
|--|-------------------------------------------------------|
|01| O projeto deve ser desenvolvido como atividade acadêmica, com prazo definido pelo calendário letivo. |
|02| O foco do desenvolvimento deve ser no back-end, com front-end minimalista. |
|03| O sistema deve usar APIs gratuitas ou de baixo custo para geolocalização e outros serviços. |

## Diagrama de Casos de Uso

O diagrama de casos de uso é o próximo passo após a elicitação de requisitos, que utiliza um modelo gráfico e uma tabela com as descrições sucintas dos casos de uso e dos atores. Ele contempla a fronteira do sistema e o detalhamento dos requisitos funcionais com a indicação dos atores, casos de uso e seus relacionamentos. 

As referências abaixo irão auxiliá-lo na geração do artefato “Diagrama de Casos de Uso”.

> **Links Úteis**:
> - [Criando Casos de Uso](https://www.ibm.com/docs/pt-br/elm/6.0?topic=requirements-creating-use-cases)
> - [Como Criar Diagrama de Caso de Uso: Tutorial Passo a Passo](https://gitmind.com/pt/fazer-diagrama-de-caso-uso.html/)
> - [Lucidchart](https://www.lucidchart.com/)
> - [Astah](https://astah.net/)
> - [Diagrams](https://app.diagrams.net/)
