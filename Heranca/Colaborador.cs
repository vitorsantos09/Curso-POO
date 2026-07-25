class Colaborador : Pessoa
{
    //Atributos
    private string? _cargo;
    private double _salario; // atributos privados começam com _e a primeira letra minuscula

    //Construtor para receber e enviar valores ao program pelos atributos serem privates
    public Colaborador(string nome, int idade, string cargo, double salario) : base(nome,idade) 
    
    // : base passa como parametro os atributos da classe pai : Pessoa, tirando a necessidade de inicializar os atributos no Construtor filho pois ja está sendo inicializado no construtor pai

    // Nome maisculo é atributo da classe pai: Pessoa, logo o parametro será inicializado com o nome minusculo
    {
        _cargo = cargo;
        _salario = salario;

        ApresentarPessoa();
        ApresentarColaborador();
    }

    //Metodo para apresentar os dados
    private void ApresentarColaborador()
    {
        Console.WriteLine($"Cargo {_cargo}");
        Console.WriteLine($"Salario {_salario}");
    }
}