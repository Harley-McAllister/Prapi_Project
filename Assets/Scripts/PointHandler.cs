using UnityEngine;
using TMPro;

public class PointHandler : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI pointText;

    int points = 0;


    private void Awake()
    {
        Debug.Log("Im wide awake -- Katy Perry 2012");
        ReturnPoints();
        UpdateHud();
    }

    private void ReturnPoints()
    {
        points = GameManager.instance.TotalKills;
        Debug.Log("Pretty please go fetch the points");
    }

    private void UpdateHud()
    {
        pointText.text = ("Number killed:" + points.ToString());
    }

}
