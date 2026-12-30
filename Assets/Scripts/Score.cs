using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI txt;

    public void setScore(int value)
    {
        txt.text = value.ToString();
    }
}
