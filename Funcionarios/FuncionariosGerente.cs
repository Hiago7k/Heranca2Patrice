
namespace Heranca2Patrice.Funcionarios;

internal class FuncionariosGerente : Funcionarios
{

    public override void Executar(List<Funcionarios> listaDeFuncionarios)
    {
        base.Executar(listaDeFuncionarios);
        base.ExibirFuncionarios();
        Console.WriteLine("Mostrar todos os funcionarios da empresa cujo o cargo e Gerente");
        foreach (var funcionario in listaDeFuncionarios)
        {
            if (funcionario.CargoDoFuncionario == "Gerente")
            {
                Console.WriteLine($"Nome: {funcionario.NomeDoFuncionario}, Salário: {funcionario.SalarioDoFuncionario}, Cargo: {funcionario.CargoDoFuncionario}");
            }
        }
    }

    public FuncionariosGerente(string nomeDoFuncionario, decimal salarioDoFuncionario, string cargoDoFuncionario)
        : base(nomeDoFuncionario, salarioDoFuncionario, cargoDoFuncionario)
    {
        if (cargoDoFuncionario != "Gerente")
        {
            throw new ArgumentException("O cargo do funcionário deve ser 'Gerente' para esta classe.");
        }
        else
        {
            NomeDoFuncionario = nomeDoFuncionario;
            SalarioDoFuncionario = salarioDoFuncionario;
            CargoDoFuncionario = cargoDoFuncionario;
        }
    }
}
