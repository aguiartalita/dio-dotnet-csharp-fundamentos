using  exemplosFundamentos_dio.Models;

//Repetidores 


//for
int numero = 5; 


for (int contador = 0; contador <= 10; contador++)
{
  Console.WriteLine($"{numero} x {contador} = {numero * contador}");   
}


//while, interrupção do laço, do while

int numero = 5; 
int contador = 0;

while ( contador <= 10)
{
  Console.WriteLine($"{numero} x {contador} = {numero * contador}");   
    contador++;

    if(contador == 6)
    {
        break;
    }
}


int soma = 0;
int numero = 0;

do
{
    Console.WriteLine("Digite um número:(0 para parar)");
    numero = Convert.ToInt32(Console.ReadLine());

soma += numero; 


}while(numero != 0) ;

Console.WriteLine($"Tota da soma dos números digitados é: {soma}");


//Menu interativo 
string opcao;
bool exibirMenu = true; 

while (exibirMenu)
{
    Console.WriteLine("Digite a sua opção:");
      Console.WriteLine("1 - Cadastrar cliente");
        Console.WriteLine("2 - Buscar cliente");
          Console.WriteLine("3 - Apagar cliente");
            Console.WriteLine("4 - Encerrar");

            opcao =  Console.ReadLine();

    switch (opcao)
    {
        case "1": 
        Console.WriteLine("Cadastro de cliente"); 
        break; 

         case "2": 
        Console.WriteLine("Busca de cliente"); 
        break; 

         case "3": 
        Console.WriteLine("Apagar cliente"); 
        break; 

         case "4": 
        Console.WriteLine("Encerrar"); 
      exibirMenu = false; 
        break;

        default:
        Console.WriteLine("Opção inválida");
        break;

    }
            Console.WriteLine("O programa foi encerrado!");

}






// Pessoa p = new Pessoa();

 p.Nome= "Talita Dev";
 p.Idade=32;
 p.Apresentar();


// //parte operadores condicionais

int quantidadeEmEstoque = 3; 
int quantidadeCompra = 0; 
bool possivelVenda = quantidadeCompra > 0 && quantidadeCompra <= quantidadeEmEstoque; 

Console.WriteLine($"Quantidade em estoque: {quantidadeEmEstoque}");
Console.WriteLine($"Quantidade de compra: {quantidadeCompra}");
Console.WriteLine($"É possível realizar a venda? {possivelVenda}");

if(quantidadeCompra == 0)
{
    Console.WriteLine("Venda inválida");
}
else if (possivelVenda)
{
    Console.WriteLine("Venda realizada.");
}
else 
{
    Console.Write("Desculpe. Não temos a quantidade definida em estoque");
}


Console.WriteLine("Digite uma letra");
string letra =  Console.ReadLine();

switch (letra)
{
    case "a":
    case "e":
    case "i":
    case "o":
    case "u":
    Console.WriteLine("Vogal");
    break;

    default:
    Console.WriteLine("Não é uma vogal");
    break;
}


// //Operadores lógicos
// ///operador OR(Pipe, ||)


bool maiorDeIdade = true; 
bool possuiAutorizcao = false; 

if ( maiorDeIdade || possuiAutorizcao)
{
    Console.WriteLine("Entrada Liberada");
}
else {
    Console.WriteLine("Entrada não liberada");
}


// /// operador AND &&

bool presencaMinima = true; 
double media = 7.5;

if(presencaMinima && media >= 7)
{
    Console.WriteLine("Aprovado!");
}
else {
 Console.WriteLine("Reprovado");
}

// //operador NOT

bool choveu = true; 
bool estaTarde = true; 

if (!choveu && !estaTarde)
{
    Console.WriteLine("Vou pedalar");
}
else {
    Console.WriteLine("Vou pedalar em outro dia");
};
