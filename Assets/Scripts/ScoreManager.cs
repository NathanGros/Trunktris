public class ScoreManager
{
    private int _score;
    private int _pieceScore = 1;
    private int _rowMultiplier = 10;

    public ScoreManager()
    {
        _score = 0;
    }

    public int GetScore()
    {
        return _score;
    }

    public void ResetScore()
    {
        _score = 0;
    }

    public void ScorePiece()
    {
        _score += _pieceScore;
    }

    public void ScoreRow(int y, int z)
    {
        _score += _rowMultiplier * (2*y + z);
    }
}