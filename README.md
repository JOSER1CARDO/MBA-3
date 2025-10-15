# ** Tech - Sistema de ensino com DDD, TDD, CQRS e SOLID

## **1. Apresentação**

Bem-vindo ao repositório do projeto Tech,esse projeto faz parte da entrega do MBA DevXpert Full Stack .NET, referente ao Módulo 3 – Arquitetura, Modelagem e Qualidade de Software.  




### **Autor**
- **José Ricardo de Castro** 

## **2. Proposta do Projeto**

O objetivo Desenvolver uma plataforma educacional online com múltiplos bounded contexts 
(BC), aplicando DDD, TDD, CQRS e padrões arquiteturais para gestão eficiente de 
conteúdos educacionais, alunos e processos financeiros. 

&nbsp;&nbsp;&nbsp;Gestão de Conteúdo Programático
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


!!sendo desenvolvida mais pastas para a estrega final 

A estrutura do projeto :

- src/
  - Tech.Api       # API principal
  - Tech.Autenticacao.Data        # Repositório de autenticação
  - Tech.Conteudo.Application     # AppServices do BC Conteúdo Programático
  - Tech.Conteudo.Data            # Repositório do BC Conteúdo Programático
  - Tech.Conteudo.Domain          # Domínio do BC Conteúdo Programático
  - Tech.Core                     # Camada CORE da solução
	
- README.md - Arquivo de Documentação do Projeto
- FEEDBACK.md - Arquivo para Consolidação dos Feedbacks
- .gitignore - Arquivo de Ignoração do Git

## **5. Funcionalidades Implementadas**

!!Ate o presente momento para a primeira entrega, sendo desenvolvido mais funcionalidades para a entrega final 


 - **BOUND CONTEXT 1 – GESTÃO DE CONTEÚDO**  
&nbsp;&nbsp;&nbsp;Criar, editar e remover Cursos.  
&nbsp;&nbsp;&nbsp;Adicionar / remover Aulas vinculadas a um curso.  
&nbsp;&nbsp;&nbsp;Definir Conteúdo Programático (Value Object) — descrição detalhada, objetivos, carga horária, pré-requisitos.  
&nbsp;&nbsp;&nbsp;Definir status de disponibilidade (ativo/inativo).  
&nbsp;&nbsp;&nbsp;Visualizar detalhes de um curso (carga horária, aulas, conteúdo).entre outros
  
 - ** BOUND CONTEXT 2 – GESTÃO DE ALUNOS  
&nbsp;&nbsp;&nbsp;Realizar matrícula em um curso
&nbsp;&nbsp;&nbsp;Visualizar histórico de matrículas (cursos em andamento e concluídos)
&nbsp;&nbsp;&nbsp;Acompanhar progresso em aulas (ex: % concluído)
&nbsp;&nbsp;&nbsp;Visualizar e gerenciar alunos matriculados em cada curso
&nbsp;&nbsp;&nbsp;Acompanhar o histórico de aprendizado de um aluno

- ** OUND CONTEXT 3 – PAGAMENTO E FATURAMENTO
&nbsp;&nbsp;&nbsp;Consultar status de pagamento (pendente, aprovado, recusado)
&nbsp;&nbsp;&nbsp;Consultar histórico de pagamentos
&nbsp;&nbsp;&nbsp;Consultar status de pagamento (pendente, aprovado, recusado)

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

  - ** Ate o momento nao tem seed de dados para testes mais Complexos

## **10. Avaliação**

- Este projeto é parte de um curso acadêmico e não aceita contribuições externas. 
- Para feedbacks ou dúvidas utilize o recurso de Issues
- O arquivo `FEEDBACK.md` é um resumo das avaliações do instrutor e deverá ser modificado apenas por ele.