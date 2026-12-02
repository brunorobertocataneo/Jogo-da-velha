# Jogo da Velha em C# 🎮

Jogo da velha para dois jogadores no terminal, desenvolvido em C# na disciplina de **Estrutura de Dados I**.

**Autores:** Bruno Roberto Cataneo e Alexandre da Silva Rocha.

## Funcionalidades

- Tabuleiro 3 × 3 representado por uma matriz.
- Alternância dos jogadores **X** e **O**.
- Detecção de vitórias por linha, coluna ou diagonal, além de empates.
- Validação de entradas: aceita somente posições livres de **1 a 9**.
- **Revanche:** jogue quantas partidas quiser sem reiniciar o programa.
- **Placar acumulado** de vitórias de X, vitórias de O e empates durante a execução.

## Como executar

Instale o **SDK do .NET 9** e, na raiz do repositório, rode:

```bash
dotnet run --project JogoDaVelha.csproj
```

## Como jogar

O tabuleiro começa assim:

```text
 [1] [2] [3]
 [4] [5] [6]
 [7] [8] [9]
```

1. O jogador **X** começa.
2. Digite o número de uma posição disponível e pressione **Enter**.
3. O jogador **O** joga em seguida. A partida acaba quando alguém completa três símbolos em linha ou quando o tabuleiro fica cheio.
4. No fim, digite **S** para uma nova partida ou **N** para sair. O placar permanece até encerrar o programa.

## Estrutura

- [`Program.cs`](Program.cs): lógica do jogo, validação, tabuleiro e placar.
- [`JogoDaVelha.csproj`](JogoDaVelha.csproj): configuração do projeto .NET.
