using System;

class PedraPapelTesoura
{
    static int vitorias = 0;
    static int derrotas = 0;
    static int empates = 0;
    static Random random = new Random();

    static void Main()
    {
        Console.CursorVisible = false;
        string jogadorNome = NomeDoJogador();
        MenuPrincipal(jogadorNome);
    }

    static string NomeDoJogador()
    {
        Console.Clear();
        Console.WriteLine("=== PEDRA, PAPEL OU TESOURA ===\n");
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(nome))
            nome = "Jogador";
        return nome;
    }

    static void MenuPrincipal(string jogador)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== PEDRA, PAPEL OU TESOURA ===\n");
            Console.WriteLine($"Jogador: {jogador}");
            Console.WriteLine();
            Console.WriteLine($"Vitórias: {vitorias}   Derrotas: {derrotas}   Empates: {empates}\n");

            Console.WriteLine("1 - Jogar contra o Computador");
            Console.WriteLine("2 - 2 Jogadores (local)");
            Console.WriteLine("3 - Sair");

            Console.Write("\nEscolha: ");
            string input = Console.ReadLine();

            if (input == "1")
                JogoContraPC(jogador);
            else if (input == "2")
                JogoDoisJogadores();
            else if (input == "3")
                Environment.Exit(0);
        }
    }

    static void JogoContraPC(string jogador)
    {
        while (true)
        {
            Console.Clear();
            MostrarPlacar();

            int escolhaJogador = LerEscolha();
            if (escolhaJogador == 4) return;

            int escolhaPC = random.Next(1, 4);

            Console.Clear();
            MostrarPlacar();

            Console.WriteLine($"\n{jogador}: {NomeEscolha(escolhaJogador)}");
            Console.WriteLine($"Computador: {NomeEscolha(escolhaPC)}");

            VerificarResultado(escolhaJogador, escolhaPC);

            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
        }
    }

    static void JogoDoisJogadores()
    {
        while (true)
        {
            Console.Clear();
            MostrarPlacar();

            Console.WriteLine("Jogador 1:");
            int escolha1 = LerEscolha();
            if (escolha1 == 4) return;

            Console.Clear();
            MostrarPlacar();

            Console.WriteLine("Jogador 2:");
            int escolha2 = LerEscolha();
            if (escolha2 == 4) return;

            Console.Clear();
            MostrarPlacar();

            Console.WriteLine($"\nJogador 1: {NomeEscolha(escolha1)}");
            Console.WriteLine($"Jogador 2: {NomeEscolha(escolha2)}");

            VerificarResultado(escolha1, escolha2, doisJogadores: true);

            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
        }
    }

    static void MostrarPlacar()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"Vitórias: {vitorias}   ");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($"Derrotas: {derrotas}   ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"Empates: {empates}");
        Console.ResetColor();
        Console.WriteLine("\n");
    }

    static int LerEscolha()
    {
        while (true)
        {
            Console.WriteLine("\nEscolha:");
            Console.WriteLine("1 - Pedra ");
            Console.WriteLine("2 - Papel ");
            Console.WriteLine("3 - Tesoura ");
            Console.WriteLine("4 - Voltar ao menu");

            Console.Write("\nDigite o número: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int escolha) && escolha >= 1 && escolha <= 4)
                return escolha;
        }
    }

    static string NomeEscolha(int escolha)
    {
        return escolha switch
        {
            1 => "Pedra ",
            2 => "Papel ",
            3 => "Tesoura ",
            _ => ""
        };
    }

    static void VerificarResultado(int j1, int j2, bool doisJogadores = false)
    {
        if (j1 == j2)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nEMPATE!");
            empates++;
        }
        else if ((j1 == 1 && j2 == 3) || (j1 == 2 && j2 == 1) || (j1 == 3 && j2 == 2))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(doisJogadores ? "\nJogador 1 VENCEU!" : "\nVOCÊ VENCEU!");
            vitorias++;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(doisJogadores ? "\nJogador 2 VENCEU!" : "\nVOCÊ PERDEU!");
            derrotas++;
        }
        Console.ResetColor();
    }
}