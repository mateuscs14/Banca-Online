Banca Online — API e Plataforma de Reforço Escolar

API em ASP.NET e interface web (wwwroot/index.html) para intermediação de aulas de reforço escolar do 1º ao 6º ano do Ensino Fundamental, com integração a banco de dados relacional externo e implantação em nuvem.

1. Descrição do Projeto

O Banca Online reúne fluxos de autenticação, gestão de perfis, consulta de professores, agendamentos e painéis por perfil (Responsável, Professor e Administrador).

2. Tecnologias Utilizadas

Back-end: C# / ASP.NET (Web API + arquivos estáticos em wwwroot)

Banco de Dados: Relacional em nuvem (ex.: TiDB Cloud / compatível com MySQL)

Versionamento: Git e GitHub

Deploy: Plataforma em nuvem (ex.: Render)

Testes de API: Swagger / OpenAPI e Postman

Front-end: HTML5, Tailwind CSS, JavaScript e Lucide Icons

3. Instruções de Execução

Local

Clone o repositório e abra a solução no Visual Studio ou VS Code.

Configure a connection string e a chave JWT em variáveis de ambiente ou configuração local (não versionar secrets.json, bin/ ou obj/).

Restaure os pacotes e execute a aplicação (dotnet restore / dotnet run).

Produção (Nuvem)

Provisione o banco externo e libere o acesso de rede necessário.

Defina variáveis de ambiente no serviço de hospedagem (ex.: ConnectionStrings__DefaultConnection, chave JWT e ambiente de produção).

Faça o deploy pela branch principal do GitHub e valide as rotas no Swagger/Postman e a abertura da interface online.

4. Endpoints da API (Referência)

POST /api/Auth/cadastro — Cadastro de usuário

POST /api/Auth/login — Autenticação e emissão de token

GET /api/Perfil/meu — Consulta do perfil autenticado

PUT /api/Perfil/responsavel — Atualização de responsável e aluno

PUT /api/Perfil/professor — Atualização de perfil, disciplinas e valores do professor

GET /api/Professores — Listagem de professores

GET /api/Agendamentos — Listagem de agendamentos

Segurança: credenciais de administrador e segredos não são publicados no repositório.

5. Referências (ABNT)

MICROSOFT. Documentação do ASP.NET Core. Disponível em: https://learn.microsoft.com/aspnet/core/. Acesso em: 21 dez. 2026.

PINGCAP. TiDB Cloud Documentation. Disponível em: https://docs.pingcap.com/tidbcloud/. Acesso em: 21 dez. 2026.
