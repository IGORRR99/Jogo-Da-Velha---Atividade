using System;

class JogoDaVéia
{
    static char[,] board = {
        { '1', '2', '3' },
        { '4', '5', '6' },
        { '7', '8', '9' }
    };

    static int jogadorAtual = 1; // Jogador 1 começa
    static char simboloJogador; // X ou O
    static int jogadas = 0;

    static void Main()
    {
        int escolha;
        bool ganhador = false;

        do
        {
            Console.Clear();
            DesenharBoard();

            simboloJogador = jogadorAtual == 1 ? 'X' : 'O';
            Console.WriteLine($"Jogador {jogadorAtual} ({simboloJogador}), escolha uma posição (1-9): ");

            if (!int.TryParse(Console.ReadLine(), out escolha) || escolha < 1 || escolha > 9)
            {
                Console.WriteLine("Entrada inválida! Escolha um número entre 1 e 9");
                Console.ReadKey();
                continue;
            }

            if (!MarcarEscolha(escolha))
            {
                Console.WriteLine("Posição já ocupada!");
                Console.ReadKey();
                continue;
            }

            jogadas++;
            ganhador = VerificarGanhador();

            if (!ganhador)
                jogadorAtual = jogadorAtual == 1 ? 2 : 1;

        } while (!ganhador && jogadas < 9);

        Console.Clear();
        DesenharBoard();

        if (ganhador)
            Console.WriteLine($" Jogador {jogadorAtual} venceu!");
        else
            Console.WriteLine("Empate!");

        Console.ReadKey();
    }

    static void DesenharBoard()
    {
        Console.WriteLine(" JOGO DA VELHA ");
        Console.WriteLine();
        for (int i = 0; i < 3; i++)
    
        {
             Console.WriteLine($" {board[i, 0]} | {board[i, 1]} | {board[i, 2]} ");
            if (i < 2) Console.WriteLine("---|---|---");
        }
        Console.WriteLine();
    }

    static bool MarcarEscolha(int escolha)
    {
        int linha = (escolha - 1) / 3;
        int coluna = (escolha - 1) % 3;

        if (board[linha, coluna] == 'X' || board[linha, coluna] == 'O')
            return false;

        board[linha, coluna] = simboloJogador;
        return true;
    }

    static bool VerificarGanhador()
    {
        for (int i = 0; i < 3; i++)
            if (board[i, 0] == simboloJogador &&
                board[i, 1] == simboloJogador &&
                board[i, 2] == simboloJogador)
                return true;

        for (int i = 0; i < 3; i++)
            if (board[0, i] == simboloJogador &&
                board[1, i] == simboloJogador &&
                board[2, i] == simboloJogador)
                return true;

        if (board[0, 0] == simboloJogador &&
            board[1, 1] == simboloJogador &&
            board[2, 2] == simboloJogador)
            return true;

        if (board[0, 2] == simboloJogador &&
            board[1, 1] == simboloJogador &&
            board[2, 0] == simboloJogador)
            return true;

        return false;
    }
}
