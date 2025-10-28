using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Изпитване_14._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //   Качете тук Solution, който съдержа 1 метод IsPositive(number) -> true / false  ///0 е положително число => true
            // един тест NUnit test Project с методи за тестване на IsPositive -метода

         
            Console.WriteLine("Vuvedi 4islo: ");
            int num = int.Parse(Console.ReadLine());
            PosNegNum chislo = new PosNegNum();
            Console.WriteLine(chislo.IsPositive(num));


        }
    }
}
