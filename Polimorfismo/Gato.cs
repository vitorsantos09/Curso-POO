class Gato : Animal
{
     public override void Som() //metodo herdado da classe animal com mesmo nome usando polimorfismo override para sobreescrever os valores do metodo
    {
        Console.WriteLine("Miau");
    }
}