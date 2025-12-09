namespace Heranca2Patrice.Funcionarios;


internal class Funcionarios
{
    public virtual void Executar(List<Funcionarios> listaDeFuncionarios)
    {
        // Metodo Vazio para ser Sobrescrito
    
    }


    public Funcionarios(string nomeDoFuncionario, decimal salarioDoFuncionario, string cargoDoFuncionario)
    {
        NomeDoFuncionario = nomeDoFuncionario;
        SalarioDoFuncionario = salarioDoFuncionario;
        CargoDoFuncionario = cargoDoFuncionario;
    }

    public string NomeDoFuncionario { get; set; }
    public decimal SalarioDoFuncionario { get; set; }
    public string CargoDoFuncionario { get; set; }



    // Nossa Lista para Armazenar os Funcionarios
    //  Aqui o ideial seria utilizar o Dictionary. para separar o Nome Do salario
   public List<Funcionarios> listaDeFuncionarios = new List<Funcionarios>();

  

    public void AdicionarFuncionarioNaLista(Funcionarios funcionario)
    {
        listaDeFuncionarios.Add(funcionario);
    }

    public void ExibirFuncionarios()
    { 
        foreach (var funcionario in listaDeFuncionarios)
        {

            Console.WriteLine($"\nNome: {funcionario.NomeDoFuncionario}, Salário: {funcionario.SalarioDoFuncionario:C} {funcionario.CargoDoFuncionario}");
        }
    }
}
