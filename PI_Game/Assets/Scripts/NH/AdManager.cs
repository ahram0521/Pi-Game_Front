using UnityEngine;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    public GameObject failPopupError;
    private RewardedAd rewardedAd;
    // private string _adUnitId = "ca-app-pub-3940256099942544/5224354917";
    private string _adUnitId = "ca-app-pub-9066156135695581/9361365253";

    private void Start()
    {
        MobileAds.Initialize(initStatus => { });

        failPopupError.SetActive(false);

        LoadRewardedAd();
    }

    private void LoadRewardedAd()
    {
        AdRequest adRequest = new AdRequest.Builder().Build();
        RewardedAd.Load(_adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    failPopupError.SetActive(true);
                }
                return;
            }

            rewardedAd = ad;
            RegisterEventHandlers(rewardedAd);
        });
    }

    private void RegisterEventHandlers(RewardedAd ad)
    {
        ad.OnAdFullScreenContentClosed += () =>
        {
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.ResumeGame();
                gameManager.RestartGame();
            }

            LoadRewardedAd();
        };
    }

    public void ShowRewardedAd()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            failPopupError.SetActive(true);
            return;
        }

        if (rewardedAd != null)
        {
            rewardedAd.Show((Reward reward) =>
            {
                GameManager gameManager = FindObjectOfType<GameManager>();
                if (gameManager != null)
                {
                    gameManager.ResumeGame();
                }
            });

            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.PauseGame();
            }
        }
        else
        {
            failPopupError.SetActive(true);
        }
    }
}
