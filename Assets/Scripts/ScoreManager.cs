using TMPro;

public class ScoreManager
{
    private int _score;
    private int _pieceScore = 1;
    private int _rowMultiplier = 2;
    private TMP_Text _scoreText;
    
    public ScoreManager(TMP_Text scoreText)
    {
        _score = 0;
        _scoreText = scoreText;
        UpdateLabel();
    }

    public int GetScore()
    {
        return _score;
    }

    private void UpdateLabel()
    {
        _scoreText.text = $"{_score}";
    }

    public void ResetScore()
    {
        _score = 0;
        UpdateLabel();
    }

    public void ScorePiece()
    {
        _score += _pieceScore;
        UpdateLabel();
    }

    public void ScoreRow(int y, int z)
    {
        _score += _rowMultiplier * (2*y + z);
        UpdateLabel();
    }
}