
# Metodologia

Este documento descreve a metodologia de trabalho utilizada pela equipe para o desenvolvimento do sistema Pet Finder, abordando os ambientes de trabalho, a estrutura de versionamento do código-fonte e a forma de organização do time.

## Controle de Versão

**Ambiente de Trabalho e Ferramentas**
- **IDE/Editor**: Visual Studio Code, escolhido pela integração com Git, extensões e suporte a múltiplas linguagens.
- **Controle de Versão**: Git, com repositório hospedado no GitHub para colaboração, versionamento e rastreamento de alterações.
- **Comunicação e Organização**: Microsoft Teams e WhatsApp para comunicação síncrona e assíncrona, além do Planner para planejamento de tarefas e acompanhamento do progresso.
- **Documentação**: Markdown (.md) no repositório para garantir histórico e rastreabilidade.

## Gerenciamento de Projeto

**Estrutura de Versionamento**
O projeto segue um fluxo de trabalho baseado no GitFlow, com convenções para branches, commits, tags e merges:

**Branches**
- **main**: versão estável e testada do software.
- **unstable**: versão testada, porém sujeita a instabilidades.
- **testing**: versão em fase de testes antes da integração na main.
- **dev**: ambiente de desenvolvimento, onde novas funcionalidades são implementadas.

**Commits e Tags**

- Mensagens de commit padronizadas, iniciando com o tipo de alteração (feat, fix, docs, style, refactor, test), facilitando a rastreabilidade.
- Uso de tags para identificar releases ou marcos importantes.

**Merges**

- Pull requests (PRs) revisados por pelo menos um membro antes de integrar alterações nas branches principais.
- Merges realizados preferencialmente via squash para manter o histórico limpo.

**Gerência de Issues**

As issues são utilizadas para registro de tarefas, bugs e melhorias, com as seguintes etiquetas (labels):

- **documentation**: melhorias ou acréscimos na documentação.
- **bug**: indica falhas ou problemas em funcionalidades existentes.
- **enhancement**: melhorias em funcionalidades já implementadas.
- **feature**: solicitação ou desenvolvimento de novas funcionalidades.

### Divisão de Papéis

A equipe distribuiu as atividades do projeto Pet Finder de forma colaborativa, seguindo os princípios de organização ágil para garantir eficiência e qualidade em cada etapa do desenvolvimento.

**Leandro** – Responsável pela modelagem de dados, elaborando o Diagrama de Classes, o Modelo Entidade-Relacionamento (MER) e o Projeto da Base de Dados.

**Arthur** – Desenvolvimento dos Wireframes Interativos, definindo a estrutura visual e a experiência do usuário.

**Lucas** – Colaboração no desenvolvimento dos Wireframes Interativos, auxiliando no design e na navegação das telas.

**Enzo** – Criação do Diagrama de Fluxo e atualizações da documentação no repositório GitHub.

**Gabriel** – Participação nos Wireframes Interativos, contribuindo com a parte visual no Photoshop.

**Paulo** – Apoio na elaboração dos Wireframes Interativos e nas atualizações dos documentos do GitHub.

### Processo

O desenvolvimento do **Pet Finder** foi organizado utilizando o **Microsoft Planner** como principal ferramenta de **gestão de tarefas e acompanhamento do progresso**, garantindo colaboração contínua, transparência e controle de entregas.

**Organização do Projeto**

- **Quadros de Planejamento**: O grupo criou planos no Planner estruturados em colunas (Buckets) que representavam as etapas do desenvolvimento: Backlog, Em Andamento, Em Revisão e Concluído.

- **Tarefas**: Cada atividade do projeto (ex.: modelagem de dados, criação dos wireframes, implementação de funcionalidades) foi registrada como tarefa no Planner, com prazos, responsáveis e checklists para subtarefas.

- **Reuniões de Acompanhamento**: Alinhamentos rápidos ocorreram por WhatsApp e Microsoft Teams, permitindo revisar prioridades e o andamento das atividades.

### Ferramentas

**As ferramentas empregadas no projeto são**:

- **Editor de código**: Visual Studio Code.
- **Ferramentas de comunicação**: Microsoft Teams e Whattsapp.
- **Ferramenta de Organização de Tarefas**: Microsoft Planner.
- **Ferramentas de desenho de tela**: Figma.

**Editor de código**: O Visual Studio Code foi escolhido por ser um editor de código leve, com suporte a diversas linguagens de programação e uma ampla variedade de extensões que facilitam o desenvolvimento. Além disso, sua interface intuitiva e recursos como controle de versão integrado e depuração tornam o ambiente de trabalho mais produtivo.

**Ferramentas de comunicação/organização de tarefas**: O Microsoft Teams foi utilizado para reuniões, organização de tarefas e comunicação com a equipe em um ambiente corporativo, enquanto o Planner foi utilizado para gerenciamento de tarefas, resolvemos usá-lo por sua facilidade no uso e porque já está implementado no Teams então facilita o uso. O WhatsApp foi útil para trocas rápidas de mensagens, principalmente em situações que exigiam agilidade e respostas imediatas fora do ambiente formal.

**Ferramenta de desenho de telas**: O Figma foi escolhido por ser uma ferramenta online colaborativa que permite a criação e o compartilhamento de protótipos de telas de forma rápida e eficiente. Sua interface amigável e recursos de design facilitam o desenvolvimento de interfaces responsivas e bem estruturadas.
