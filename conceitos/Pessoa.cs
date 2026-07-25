class Pessoa
{
    //Atributos

    public string? Nome;
    public int Idade;

    //Metodo de Apresentação

    public void Apresentação() //Sem retorno
    {
        Console.WriteLine($" Ola meu nome é {Nome}");
    }
    public string VerificarIdade()
    {
        return Idade >= 18 ? "Maior de 18" : "Menor de Idade"; // Verificação de Idade retornando string, ? indica (Se caso ou então) e o : indica(Senão)
    }
}
