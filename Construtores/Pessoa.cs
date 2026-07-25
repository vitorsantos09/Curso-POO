class Pessoa
{
    //1° Construtor

    public Pessoa()
    {
        Console.WriteLine("Hello World");
    }

    public Pessoa(string Nome)
    {
        Console.WriteLine($"Olá {Nome}");
    }
    public Pessoa(string nome, int idade)
    {
        Console.WriteLine($"Olá {nome} você tem {idade} anos");
    }
}