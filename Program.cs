using Heranca2Patrice.Funcionarios;

Funcionarios funcionario = new Funcionarios("Roberto", 1234m, "Assistente de Negocios");
funcionario.AdicionarFuncionarioNaLista(funcionario);

Funcionarios fun2 = new Funcionarios("Patrice", 3000m, "Analista de Negocios Junior");
funcionario.AdicionarFuncionarioNaLista(fun2);

Funcionarios fun3 = new Funcionarios("Giovani", 4500m, "Analista de Negocios Pleno");
funcionario.AdicionarFuncionarioNaLista(fun3);

Funcionarios fun4 = new Funcionarios("Nathalia", 5500m, "Analista de Negocios Senior");
funcionario.AdicionarFuncionarioNaLista(fun4);

Funcionarios fun5 = new Funcionarios("Edson", 8000m, "Gerente");
funcionario.AdicionarFuncionarioNaLista(fun5);

Funcionarios fun6 = new Funcionarios("Maicon", 8000m, "Gerente");
funcionario.AdicionarFuncionarioNaLista(fun6);

Funcionarios fun7 = new Funcionarios("Fernanda", 8000m, "Gerente");
funcionario.AdicionarFuncionarioNaLista(fun7);



Funcionarios fun8 = new Funcionarios("Maike", 13000m, "Ceo");
funcionario.AdicionarFuncionarioNaLista(fun8);


FuncionariosGerente gerente = new FuncionariosGerente("Edson", 8000m, "Gerente");
gerente.Executar(funcionario.listaDeFuncionarios);
Console.WriteLine();


FuncionariosAnalista Analista = new FuncionariosAnalista("Nathalia", 5500m, "Analista de Negocios Senior");
Analista.Executar(funcionario.listaDeFuncionarios);

Console.WriteLine();

FuncionariosAssistentes assistente = new FuncionariosAssistentes("Roberto", 1234m, "Assistente de Negocios");
assistente.Executar(funcionario.listaDeFuncionarios);
