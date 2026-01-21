// aula operadores aritmeticos e a classe Math
namespace exemplosFundamentos_dio.Models
{
    public class Calculadora
    {
        public void Somar(int x, int y){
            Console.WriteLine($"{x} + {y}= { x + y}");
        }
        public void Subtrair(int x, int y){
            Console.WriteLine($"{x} - {y}= { x - y}");
        }
         public void Multiplicar(int x, int y){
            Console.WriteLine($"{x} * {y}= { x * y}");
        }
         public void Dividir(int x, int y){
            Console.WriteLine($"{x} / {y}= { x / y}");
        }

        // potencia

        public void Potencia(int x, int y)
        {
         double pot = Math.Pow(x,y);
           Console.WriteLine($"Potencia de {x}*{y} = {pot} ");
        }

    // trigonometricas
    
        public void Seno(double angulo)
        {
         double radiano = angulo *Math.PI / 180 ;
           double seno = Math.Sin(radiano);
           Console.WriteLine($"Seno de {angulo}* = {Math.Round(seno, 4)}");
        }

        public void Coseno(double angulo)
        {
         double radiano = angulo *Math.PI / 180 ;
           double coseno = Math.Sin(radiano);
        Console.WriteLine($"coseno de {angulo}* = {Math.Round(coseno, 4)}");
        }
        
        public void Tangente(double angulo)
        {
         double radiano = angulo *Math.PI / 180 ;
           double tangente = Math.Sin(radiano);
           Console.WriteLine($"Tangente de {angulo}* = {Math.Round(tangente, 4)}");
        }
   

    public void RaizQuadrada(double x)
        {
         double raiz = Math.Sqrt(x); 
         Console.WriteLine($"Raiz quadrada de {x} = {raiz}");
        }
}
}