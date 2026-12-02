// Estrutura de Dados I
// Bruno Roberto Cataneo e Alexandre da Silva Rocha

using System;

namespace Jogo_da_Velha
{
    class Program
    {
        static void Main(string[] args)
        {
            int vitoriasX = 0;
            int vitoriasO = 0;
            int empates = 0;
            bool jogarNovamente;

            do
            {
                string[,] tabuleiro = CriarTabuleiro();
                string turno = "X";
                int jogadas = 0;
                bool venceu = false;

                while (jogadas < 9 && !venceu)
                {
                    Console.Clear();
                    MostrarPlacar(vitoriasX, vitoriasO, empates);
                    MostrarTabuleiro(tabuleiro);
                    Console.WriteLine($"\nVez do jogador {turno}");
                    Console.Write("Escolha uma posição livre (1-9): ");

                    string? entrada = Console.ReadLine();
                    if (!int.TryParse(entrada, out int posicao) || posicao < 1 || posicao > 9)
                    {
                        AvisarJogadaInvalida();
                        continue;
                    }

                    int linha = (posicao - 1) / 3;
                    int coluna = (posicao - 1) % 3;
                    if (tabuleiro[linha, coluna] == "X" || tabuleiro[linha, coluna] == "O")
                    {
                        AvisarJogadaInvalida();
                        continue;
                    }

                    tabuleiro[linha, coluna] = turno;
                    jogadas++;
                    venceu = VerificarVencedor(tabuleiro, turno);

                    if (!venceu)
                        turno = turno == "X" ? "O" : "X";
                }

                Console.Clear();
                if (venceu)
                {
                    if (turno == "X") vitoriasX++;
                    else vitoriasO++;
                }
                else
                {
                    empates++;
                }

                MostrarPlacar(vitoriasX, vitoriasO, empates);
                MostrarTabuleiro(tabuleiro);
                Console.WriteLine(venceu ? $"\nJogador {turno} venceu!" : "\nEmpate!");

                Console.Write("\nJogar novamente? (S/N): ");
                string? resposta = Console.ReadLine()?.Trim();
                while (!string.Equals(resposta, "S", StringComparison.OrdinalIgnoreCase) &&
                       !string.Equals(resposta, "N", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Digite S para jogar novamente ou N para sair: ");
                    resposta = Console.ReadLine()?.Trim();
                    if (resposta == null) break;
                }

                jogarNovamente = string.Equals(resposta, "S", StringComparison.OrdinalIgnoreCase);
            }
            while (jogarNovamente);

            Console.WriteLine("\nObrigado por jogar!");
        }

        static string[,] CriarTabuleiro()
        {
            string[,] tabuleiro = new string[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    tabuleiro[i, j] = (i * 3 + j + 1).ToString();
            return tabuleiro;
        }

        static void MostrarTabuleiro(string[,] tabuleiro)
        {
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    Console.Write($" [{tabuleiro[i, j]}]");
                Console.WriteLine();
            }
        }

        static void MostrarPlacar(int x, int o, int empates)
        {
            Console.WriteLine($"Placar | X: {x} | O: {o} | Empates: {empates}");
        }

        static void AvisarJogadaInvalida()
        {
            Console.WriteLine("Jogada inválida ou posição ocupada! Pressione Enter para tentar novamente...");
            Console.ReadLine();
        }

        static bool VerificarVencedor(string[,] tabuleiro, string turno)
        {
            for (int i = 0; i < 3; i++)
                if ((tabuleiro[i, 0] == turno && tabuleiro[i, 1] == turno && tabuleiro[i, 2] == turno) ||
                    (tabuleiro[0, i] == turno && tabuleiro[1, i] == turno && tabuleiro[2, i] == turno))
                    return true;

            return (tabuleiro[0, 0] == turno && tabuleiro[1, 1] == turno && tabuleiro[2, 2] == turno) ||
                   (tabuleiro[0, 2] == turno && tabuleiro[1, 1] == turno && tabuleiro[2, 0] == turno);
        }
    }
}
