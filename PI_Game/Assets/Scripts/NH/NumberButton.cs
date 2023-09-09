using UnityEngine;
using UnityEngine.UI;

public class NumberButton : MonoBehaviour
{
    public int number;
    private GameManager gameManager;

    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        GetComponent<Button>().onClick.AddListener(() => {
            gameManager.CheckNumber(number);
        });
    }
}