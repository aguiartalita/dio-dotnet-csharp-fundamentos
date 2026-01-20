using  exemplosFundamentos_dio.Models;

Pessoa p = new Pessoa();

 p.Nome= "Talita Dev";
 p.Idade=32;
 p.Apresentar();


//parte operadores condicionais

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


//Operadores lógicos
///operador OR(Pipe, ||)


bool maiorDeIdade = true; 
bool possuiAutorizcao = false; 

if ( maiorDeIdade || possuiAutorizcao)
{
    Console.WriteLine("Entrada Liberada");
}
else {
    Console.WriteLine("Entrada não liberada");
}


/// operador AND &&

bool presencaMinima = true; 
double media = 7.5;

if(presencaMinima && media >= 7)
{
    Console.WriteLine("Aprovado!");
}
else {
 Console.WriteLine("Reprovado");
}

//operador NOT

bool choveu = true; 
bool estaTarde = true; 

if (!choveu && !estaTarde)
{
    Console.WriteLine("Vou pedalar");
}
else {
    Console.WriteLine("Vou pedalar em outro dia");
};
