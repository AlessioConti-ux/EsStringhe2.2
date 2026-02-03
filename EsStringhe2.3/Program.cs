namespace EsStringhe2._3
{

        internal class Program
        {
            static void Main(string[] args)
            {
                Console.Write("Inserisci una frase ");
                string frase = Console.ReadLine();

                string[] parole = frase.Split(' ');

                Console.WriteLine("Farse con parole invertite:");

                for (int i = parole.Length - 1; i >= 0; i--)
                {

                    Console.Write(parole[i]);

                    if (i > 0)
                        Console.Write(" ");
                }
            }
        }
    }
