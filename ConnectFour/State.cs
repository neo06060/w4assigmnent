public class State
{
    public int[] Board { get; set; } = new int[42]; 
    // 0 = empty, 1 = player1, 2 = player2

    public int CurrentPlayer { get; set; } = 1;
    public bool GameOver { get; set; } = false;

    public void ResetGame()
    {
        Board = new int[42];
        CurrentPlayer = 1;
        GameOver = false;
    }

    public void PlayPiece(int column)
    {
        if (GameOver) return;

        for (int row = 5; row >= 0; row--)
        {
            int index = row * 7 + column;

            if (Board[index] == 0)
            {
                Board[index] = CurrentPlayer;

                CurrentPlayer = CurrentPlayer == 1 ? 2 : 1;
                return;
            }
        }
    }
}