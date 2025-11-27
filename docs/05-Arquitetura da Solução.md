# Arquitetura da Solução

## Diagrama de Classes:

<img width="1018" height="797" alt="Captura de tela 2025-09-27 140517" src="https://github.com/user-attachments/assets/050d4df1-61c6-4629-9af7-7dc34927fea6" />



## Modelo ER (Projeto Conceitual):

<img width="836" height="801" alt="Captura de tela 2025-09-24 225435" src="https://github.com/user-attachments/assets/fdc27cdb-b7e7-4a08-a4c2-76e8049a6533" />



## Projeto da Base de Dados:

<img width="943" height="722" alt="Captura de tela 2025-09-27 141519" src="https://github.com/user-attachments/assets/1fbf5b7b-ca93-489b-bcb9-8ccd17e280f7" />


## Tecnologias Utilizadas

A solução desenvolvida para o **Pet Finder** utiliza um conjunto integrado de tecnologias modernas que garantem desempenho, segurança, escalabilidade e facilidade de manutenção. Cada tecnologia foi escolhida para atender às necessidades funcionais e não funcionais do sistema, permitindo uma experiência fluida para os usuários e uma base sólida para o desenvolvimento.

**• Backend – API e Lógica de Negócio:**

**- C# com ASP.NET Core MVC (versão .NET 6 ou superior):** Utilizado como tecnologia principal para construção da aplicação, responsável pelo roteamento, controle de fluxo, regras de negócio e interação com o banco de dados. O padrão MVC facilita a organização do código e separação de responsabilidades.

**• Frontend – Interface e Interação:**

**- HTML5 e CSS3:** Utilizados para estruturação e estilização das páginas. A interface foi desenvolvida com foco em responsividade, simplicidade e experiência do usuário.

**- JavaScript:** Responsável por comportamentos dinâmicos, interações, validações e manipulação de elementos do DOM.

**- Google Maps incorporado via IFrame:** Utilizado para exibir mapas diretamente nas telas de criação e edição de registros, facilitando a visualização da última localização do animal.

**• Banco de Dados:**

**- SQL Server:** Responsável pelo armazenamento persistente e estruturado das informações de usuários, animais registrados, localizações e metadados.

**• Ambiente de Desenvolvimento:**

**- Visual Studio / Visual Studio Code:** Utilizados como IDEs principais para o desenvolvimento da aplicação e controle das dependências.

**- Git & GitHub:** Utilizados para versionamento, controle colaborativo de código, documentação e publicação do projeto.

**• Fluxo de Interação entre Tecnologias:**

A interação entre os componentes ocorre da seguinte forma:

**1.** O usuário acessa a interface do Pet Finder, hospedada no serviço de nuvem da Azure App Service.

**2.** A interface frontend envia uma requisição ao servidor ASP.NET Core, solicitando páginas, filtros, autenticação, entre outros.

**3.** O controlador (Controller) interpreta a requisição, executa a lógica necessária e consulta o Entity Framework Core, quando necessário.

**4.** O banco de dados SQL Server retorna os dados ao backend.

**5.** O backend processa a resposta e envia os dados para a View, que formata e exibe as informações ao usuário.

**6.** Em telas onde há mapa, o iframe do Google Maps carrega diretamente do serviço do Google, sem necessidade de chave de API.

**7.** O usuário visualiza, interage e realiza novas ações que repetem o fluxo.

## Hospedagem

A hospedagem da plataforma **Pet Finder** foi planejada para garantir estabilidade, acessibilidade e praticidade no processo de publicação. Como o projeto tem foco educativo e acadêmico, a hospedagem foi configurada considerando facilidade de implantação e baixo custo, mas mantendo a estrutura necessária para demonstração completa do sistema.

A aplicação foi empacotada e configurada para ser executada em um ambiente de hospedagem compatível com **ASP.NET Core**, podendo ser distribuída em servidores locais, máquinas virtuais ou serviços de nuvem que suportem aplicações **.NET**, como **Azure**. O processo de publicação segue as boas práticas de deploy, utilizando o build gerado pelo Visual Studio, que compila o projeto em modo Release.
