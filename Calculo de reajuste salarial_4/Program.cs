using System;

namespace Calculo_de_reajuste_salarial_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Program p = new Program();
            double Salario;

            Console.WriteLine("Informe o seu salario: (use ponto ao invés de virgula)");

            Console.WriteLine();

            Console.Write("Salario: ");
            double.TryParse(Console.ReadLine(), out Salario);

            Console.WriteLine();

            Console.Write("Salario atual: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(Salario.ToString());

            Console.ResetColor();
            Console.WriteLine();

            Console.WriteLine("\a");

            Console.Write("Novo salario: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(p.CalculaSalario(Salario));

            Console.ReadKey();

        }

        private double CalculaSalario(double Salario)
        {
            double NovoSalario = 0;

            if (Salario >= 1700)
            {
                NovoSalario = (Salario + 200);
            }
            else
            {
                NovoSalario = (Salario + 300);
            }

            return NovoSalario;
        }

    }
}
