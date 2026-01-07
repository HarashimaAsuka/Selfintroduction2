using UnityEngine;

public enum BounceResultType
{
    ShowText,
    LaunchGame
}


public class BounceCounter : MonoBehaviour
{
    [Header("Bounce Settings")]
    public int maxBounceCount = 10;
    public Collider2D[] walls;

    [Header("Result Type")]
    public BounceResultType resultType;

    [Header("Show Text")]
    public GameObject resultText;

    [Header("Launch Game")]
    public GameLauncher gameLauncher;
    public string gameID;   // ← 起動したいゲーム識別子

    private int bounceCount = 0;
    private bool isFinished = false;

    void Start()
    {
        if (resultText != null)
        {
            resultText.SetActive(false);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isFinished) return;

        foreach (Collider2D wall in walls)
        {
            if (collision.collider == wall)
            {
                bounceCount++;
                Debug.Log($"{gameObject.name} Bounce: {bounceCount}");

                if (bounceCount >= maxBounceCount)
                {
                    isFinished = true;
                    ExecuteResult();
                }
                break;
            }
        }
    }

    void ExecuteResult()
    {
        switch (resultType)
        {
            case BounceResultType.ShowText:
                if (resultText != null)
                {
                    resultText.SetActive(true);
                }
                break;

            case BounceResultType.LaunchGame:
                if (gameLauncher != null)
                {
                    gameLauncher.LaunchGameByBounce(gameID);
                }
                break;
        }
    }
}
