using System;

class Program
{
    static void Main()
    {
        Console.Write("Usuário, o que você pensa sobre mim? ");
        string entrada = Console.ReadLine();

        if (entrada.Length > 10)
        {
            entrada = entrada.Substring(0, 10);
        }

        Console.WriteLine("Você é muito sem graça!\n");
        Console.WriteLine("- E sabe o que eu penso de você?");
        Console.WriteLine(entrada + "... NÃO, PERA.");
        Console.WriteLine("Tô nervoso");
    }
}

