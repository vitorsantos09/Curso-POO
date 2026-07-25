//Exemplo 01

Pessoa obj1 = new Pessoa();
    obj1.Nome = "Vitor";
   // obj1.Apresentação();

 //Exemplo 02

 Pessoa obj2 = new();

 obj2.Nome = "Stella";
 obj2.Apresentação();

 // Exemplo 03

 Pessoa obj3 = new() // como a classe pessoa ja foi referenciada la em cima, os outros objetos não precisam referenciar ela novamente, só sendo instanciados novos objetos como no exemplo 02 e 03
 {
     Nome = "Ricardo", // instanciar um objeto e ja passar valores aos atributos
     Idade = 23
 };

 string retorno = obj3.VerificarIdade(); // Crio uma variavel retorno que recebe o valor do metodo de return string, e nela, será exibido se é maior ou menor de idade
 Console.WriteLine(retorno);