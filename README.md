# ** Tech - Sistema de ensino com DDD, TDD, CQRS e SOLID

## **1. Apresentação**

Bem-vindo ao repositório do projeto Tech,esse projeto faz parte da entrega do MBA DevXpert Full Stack .NET, referente ao Módulo 3 – Arquitetura, Modelagem e Qualidade de Software.  




### **Autor**
- **José Ricardo de Castro** 

## **2. Proposta do Projeto**

O objetivo Desenvolver uma plataforma educacional online com múltiplos bounded contexts 
(BC), aplicando DDD, TDD, CQRS e padrões arquiteturais para gestão eficiente de 
conteúdos educacionais, alunos e processos financeiros. 

&nbsp;&nbsp;&nbsp;Gestão de Conteúdo 
&nbsp;&nbsp;&nbsp;Gestão de Alunos e Matrículas
&nbsp;&nbsp;&nbsp;Faturamento e Processamento de Pagamentos



## **3. Tecnologias Utilizadas**

- **Linguagem de Programação:** C#
- **Frameworks:**
  - ASP.NET Core Web API
  - Entity Framework Core
- **Banco de Dados:**
  - SQLite (para rapidas execução em testes)
- **Autenticação e Autorização:**
  - ASP.NET Core Identity
  - JWT (JSON Web Token) para autenticação na API
- **Documentação da API:** 
  - Swagger

## **4. Estrutura do Projeto**


A estrutura do projeto :

- src/
  - Tech.Api       # API principal
  - Tech.Aluno.Data       
  - Tech.Aluno.Application     
  - Tech.Aluno.Domain
  - Tech.Auth.Data       
  - Tech.Auth.Application     
  - Tech.Auth.Domain  
  - Tech.Conteudo.Data       
  - Tech.Conteudo.Application     
  - Tech.Conteudo.Domain
  - Tech.Faturamento.Data       
  - Tech.Faturamento.Application     
  - Tech.Faturamento.Domain
  - Tech.Core
 
- Teste/
  - Tech.Faturamento.Tests
  - Tech.Aluno.Tests       
  - Tech.Conteudo.Tests                
	
- README.md - Arquivo de Documentação do Projeto
- FEEDBACK.md - Arquivo para Consolidação dos Feedbacks
- .gitignore - Arquivo de Ignoração do Git

## **5. Funcionalidades Implementadas**

A aplicação é composta por diferentes Bounded Contexts, cada um responsável por um conjunto específico de regras e funcionalidades.

BC Alunos
Gerenciamento completo do aluno, incluindo cadastro, matrícula e acompanhamento do histórico acadêmico.

BC Conteúdo Programático
Administração de cursos e aulas, permitindo o controle estruturado do conteúdo educacional.

BC Pagamentos
Controle do processo de pagamento relacionado à matrícula dos alunos, incluindo status e validações.

Autenticação e Autorização
Mecanismo de controle de acesso com diferenciação de perfis, garantindo permissões distintas para alunos e administradores.

API RESTful
Exposição de endpoints para integração via API, com regras de acesso baseadas em autenticação e autorização.

Documentação da API
Geração automática da documentação dos endpoints utilizando Swagger, facilitando o consumo e entendimento da API.

## **6. Como Executar o Projeto**

### **Pré-requisitos**

- .NET SDK 8.0 ou superior
- Visual Studio 2022 ou superior (ou qualquer IDE de sua preferência)
- Navegador moderno:
  Qualquer navegador atualizado como Microsoft Edge, Google Chrome, Brave, Firefox, ETC.


### **Passos para Execução**

1. **Clone o Repositório:**
   - `git clone https://github.com/JOSER1CARDO/MBA-3.git`
   - `cd Tech`

2. **Configuração do Banco de Dados:**
   - No arquivo `appsettings.json`, configure a string de conexão do SQLite.
   - Rode o projeto para que a configuração do Seed crie o banco e popule com os dados básicos

3. **Executar a API:**
   - `cd src/Tech.Api/`
   - `dotnet run`
   - Acesse a documentação da API em: https://localhost:7130

## **7. Instruções de Configuração**

- **JWT para API:** As chaves de configuração do JWT estão no `appsettings.json`.
- **Migrações do Banco de Dados:** As migrações são gerenciadas pelo Entity Framework Core. SEED DE DADOS NAO INPLEMENTADO ATE O MOMENTO.

## **8. Documentação da API**

A documentação da API está disponível através do Swagger. Após iniciar a API, acesse a documentação em:

 https://localhost:7130/swagger/index.html
 
 ## **9. Testes**

  A solução possui cobertura completa de testes unitários, garantindo confiabilidade e segurança na evolução do código.

✅ 100% dos Commands, Handlers, Entidades e Value Objects possuem testes unitários.

✅ Event Handlers testados com simulação de integração, validando cenários reais de execução.

✅ Consultas (Queries) implementadas com mocks e validação de retorno, garantindo consistência dos dados.

✅ Testes focados em regras de negócio, validações e fluxos críticos da aplicação.
