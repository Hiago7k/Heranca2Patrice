
namespace Heranca2Patrice.Funcionarios;

internal class FuncionariosAnalista : Funcionarios

{
    public override void Executar(List<Funcionarios> listaDeFuncionarios)
    {
        base.Executar(listaDeFuncionarios);
        base.ExibirFuncionarios();
        Console.WriteLine("Mostrar todos os funcionarios da empresa cujo o cargo e Analista de Negocios");
        foreach (var funcionario in listaDeFuncionarios)
        {
            if (funcionario.CargoDoFuncionario.Contains("Analista de Negocios"))
            {
                Console.WriteLine($"Nome: {funcionario.NomeDoFuncionario}, Salário: {funcionario.SalarioDoFuncionario}, Cargo: {funcionario.CargoDoFuncionario}");
            }
        }
    }
    public FuncionariosAnalista(string nomeDoFuncionario, decimal salarioDoFuncionario, string cargoDoFuncionario)
        : base(nomeDoFuncionario, salarioDoFuncionario, cargoDoFuncionario)
    {
        if (!cargoDoFuncionario.Contains("Analista de Negocios"))
        {
            throw new ArgumentException("O cargo do funcionário deve ser 'Analista de Negocios' para esta classe.");
        }
        else
        {
            NomeDoFuncionario = nomeDoFuncionario;
            SalarioDoFuncionario = salarioDoFuncionario;
            CargoDoFuncionario = cargoDoFuncionario;
        }
    }
}
