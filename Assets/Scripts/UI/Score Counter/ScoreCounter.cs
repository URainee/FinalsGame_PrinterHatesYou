using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreCounter;

    private void Start()
    {
        UIManager.Instance.OnScore += Score;
    }

    private void Score(int passScore, int passMax)
    {
        _scoreCounter.text = $"Papers Printed - ({passScore}/{passMax})";
    }
}
