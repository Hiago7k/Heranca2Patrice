namespace Heranca2Patrice.Funcionarios;

internal class FuncionariosAssistentes : Funcionarios
{
    public override void Executar(List<Funcionarios> listaDeFuncionarios)
    {
        base.Executar(listaDeFuncionarios);
        base.ExibirFuncionarios();
        Console.WriteLine("Mostrar todos os funcionarios da empresa cujo o cargo e Assistente de Negocios");
        foreach (var funcionario in listaDeFuncionarios)
        {
            if (funcionario.CargoDoFuncionario == "Assistente de Negocios")
            {
                Console.WriteLine($"Nome: {funcionario.NomeDoFuncionario}, Salário: {funcionario.SalarioDoFuncionario}, Cargo: {funcionario.CargoDoFuncionario}");
            }
        }
    }
    public FuncionariosAssistentes(string nomeDoFuncionario, decimal salarioDoFuncionario, string cargoDoFuncionario)
        : base(nomeDoFuncionario, salarioDoFuncionario, cargoDoFuncionario)
    {
        if (cargoDoFuncionario != "Assistente de Negocios")
        {
            throw new ArgumentException("O cargo do funcionário deve ser 'Assistente de Negocios' para esta classe.");
        }
        else
        {
            NomeDoFuncionario = nomeDoFuncionario;
            SalarioDoFuncionario = salarioDoFuncionario;
            CargoDoFuncionario = cargoDoFuncionario;
        }
    }

}
