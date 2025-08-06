using System;

class Calculadora
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("======= CALCULADORA =======");
            Console.WriteLine("1 - Somar");
            Console.WriteLine("2 - Subtrair");`
            Console.WriteLine("3 - Dividir");
            Console.WriteLine("4 - Multiplicar");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opção: ");

            
            bool entradaValida = int.TryParse(Console.ReadLine(), out opcao);

            if (!entradaValida)
            {
                Console.WriteLine("Entrada inválida. Pressione ENTER para tentar novamente.");
                Console.ReadLine();
                continue;
            }

            if (opcao == 5)
            {
                Console.WriteLine("Encerrando o programa...");
                break;
            }

            if (opcao < 1 || opcao > 5)
            {
                Console.WriteLine("Opção inválida! Pressione ENTER para tentar novamente.");
                Console.ReadLine();
                continue;
            }

            Console.Write("Digite o primeiro número: ");
            double valor1 = double.Parse(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            double valor2 = double.Parse(Console.ReadLine());

            double resultado = 0;
            bool valido = true;

            switch (opcao)
            {
                case 1:
                    resultado = valor1 + valor2;
                    break;
                case 2:
                    resultado = valor1 - valor2;
                    break;
                case 3:
                    if (valor2 == 0)
                    {
                        Console.WriteLine("Não é possível dividir por zero.");
                        valido = false;
                    }
                    else
                    {
                        resultado = valor1 / valor2;
                    }
                    break;
                case 4:
                    resultado = valor1 * valor2;
                    break;
            }

            if (valido)
            {
                Console.WriteLine($"Resultado: {resultado}");
            }

            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();

        } while (true); 
    }
}







