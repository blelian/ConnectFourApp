public class GameState
{
    public enum WinState
    {
        None,
        Player1_Wins,
        Player2_Wins,
        Tie
    }

    public byte PlayerTurn { get; private set; } = 1;
    public byte CurrentTurn { get; private set; }
    private byte[,] board = new byte[6, 7];

    public void ResetBoard()
    {
        board = new byte[6, 7];
        PlayerTurn = 1;
        CurrentTurn = 0;
    }

    public byte PlayPiece(byte col)
    {
        if (col > 6)
            throw new ArgumentException("Invalid column");

        for (int row = 5; row >= 0; row--)
        {
            if (board[row, col] == 0)
            {
                board[row, col] = PlayerTurn;
                CurrentTurn++;
                PlayerTurn = (byte)(PlayerTurn == 1 ? 2 : 1);
                return (byte)row;
            }
        }

        throw new ArgumentException("Column is full");
    }

    public WinState CheckForWin()
    {
        // Horizontal, vertical, diagonal checks
        for (int r = 0; r < 6; r++)
        {
            for (int c = 0; c < 7; c++)
            {
                byte cell = board[r, c];
                if (cell == 0) continue;

                if (c <= 3 &&
                    cell == board[r, c + 1] &&
                    cell == board[r, c + 2] &&
                    cell == board[r, c + 3])
                    return cell == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;

                if (r <= 2 &&
                    cell == board[r + 1, c] &&
                    cell == board[r + 2, c] &&
                    cell == board[r + 3, c])
                    return cell == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;

                if (r <= 2 && c <= 3 &&
                    cell == board[r + 1, c + 1] &&
                    cell == board[r + 2, c + 2] &&
                    cell == board[r + 3, c + 3])
                    return cell == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;

                if (r >= 3 && c <= 3 &&
                    cell == board[r - 1, c + 1] &&
                    cell == board[r - 2, c + 2] &&
                    cell == board[r - 3, c + 3])
                    return cell == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
            }
        }

        return CurrentTurn == 42 ? WinState.Tie : WinState.None;
    }
}
