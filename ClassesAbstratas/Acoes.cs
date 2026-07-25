abstract class Acoes
{
    // Metodos obrigatórios
    public abstract void Falar();
    public abstract void Andar();

    // Metodos opcionais

    public void Pular()
    {
        Console.WriteLine("Estou pulando");
    }
}