using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Text;
using UnityEngine.Networking;

public class GameManager : MonoBehaviour
{
    [Header("UI Components")]
    public Button[] numberButtons;
    public TextMeshProUGUI scoreText, timerText, inputText, countdownText, comboText, failScoreText, resultScoreText;
    public GameObject countObject, startObject, gameOverPopup, timeUpPopup, shadowObject;
    private Image[] effectImages;

    [Header("Game Settings")]
    private const float COUNTDOWN_DURATION = 1.0f;
    private const float HIGHLIGHT_INTERVAL = 0.5f;
    private const int BASE_SCORE = 50;
    private const int COMBO_THRESHOLD = 10;
    public const float gameTimer = 31.41f;
    private float timer;
    private float waitTime = 0.0f;
    private int score = 0;
    private int currentIndex = 0;
    private int highlightedNumber = -1;
    private int comboCount = 0;
    private bool gameStarted = false;
    private bool hasFailedOnce = false;
    private Coroutine highlightCoroutine;
    private PiCalculator piCalculator;
    private AdManager adManager;
    public Sprite[] keypadSprites;
    public Sprite[] themeSprites;
    private SoundManager soundManager;

    void Start()
    {
        InitializeGame();
    }

    void Update()
    {
        GameUpdate();
    }

    private void UpdateUserSettings()
    {
        if (DataManager.Instance.settingInfo.keypadSeq != 0
            && DataManager.Instance.settingInfo.themeSeq != 0)
        {
            int keypadSeq = DataManager.Instance.settingInfo.keypadSeq;
            int themeSeq = DataManager.Instance.settingInfo.themeSeq;

            SetKeypad(keypadSeq - 101);
            SetTheme(themeSeq - 201);
        }
        else
        {
            GoToHomeScene();
        }
    }

    private void SetKeypad(int keypadSeq)
    {
        if (keypadSeq < keypadSprites.Length)
        {
            foreach (var button in numberButtons)
            {
                Image keypadImg = button.GetComponent<Image>();
                keypadImg.sprite = keypadSprites[keypadSeq];
                keypadImg.type = Image.Type.Sliced;
            }
        }
    }

    private void SetTheme(int themeSeq)
    {
        if (themeSeq < themeSprites.Length)
        {
            GameObject backgroundObject = GameObject.Find("BgImg");
            backgroundObject.GetComponent<Image>().sprite = themeSprites[themeSeq];
        }
    }

    private void InitializeGame()
    {
        UpdateUserSettings();

        adManager = FindObjectOfType<AdManager>();

        CacheReferences();

        Time.timeScale = 1;

        piCalculator = new PiCalculator();
        timer = gameTimer;

        comboText.gameObject.SetActive(false);
        countObject.SetActive(false);
        startObject.SetActive(false);
        gameOverPopup.SetActive(false);
        timeUpPopup.SetActive(false);
        shadowObject.SetActive(false);

        StartCoroutine(StartCountdown());
    }

    private void CacheReferences()
    {
        effectImages = new Image[numberButtons.Length];

        for (int i = 0; i < numberButtons.Length; i++)
        {
            effectImages[i] = numberButtons[i].transform.Find("Effect").GetComponent<Image>();
        }
    }

    private void GameUpdate()
    {
        if (!gameStarted) return;

        UpdateTimer();
        CheckHighlightNextNumber();
    }

    private void UpdateTimer()
    {
        timer -= Time.deltaTime;
        timerText.text = timer.ToString("00.00");

        if (timer <= 0)
        {
            timer = 0;
            EndGame(true);
        }
    }

    private void CheckHighlightNextNumber()
    {
        waitTime += Time.deltaTime;

        if (ShouldHighlightNextNumber())
        {
            HighlightNextNumber();
        }
    }

    private bool ShouldHighlightNextNumber()
    {
        return waitTime >= HIGHLIGHT_INTERVAL && highlightedNumber == -1;
    }

    IEnumerator StartCountdown()
    {
        soundManager = SoundManager.instance;
        soundManager.PlayBGM("ingame");

        countObject.SetActive(true);

        for (int i = 3; i >= 1; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(COUNTDOWN_DURATION);
        }

        countObject.SetActive(false);
        startObject.SetActive(true);
        yield return new WaitForSeconds(COUNTDOWN_DURATION);
        startObject.SetActive(false);

        gameStarted = true;
    }

    private void HighlightNextNumber()
    {
        int nextNumber = piCalculator.GetNumberAt(currentIndex);
        highlightedNumber = nextNumber;

        if (highlightCoroutine != null) StopCoroutine(highlightCoroutine);

        highlightCoroutine = StartCoroutine(FadeInImage(effectImages[nextNumber], HIGHLIGHT_INTERVAL));
    }

    public void CheckNumber(int number)
    {
        if (!gameStarted) return;

        if (highlightedNumber != -1 && highlightCoroutine != null)
        {
            StopHighlighting();
        }

        ProcessPlayerInput(number);

        soundManager.PlaySFX("keypad");
    }

    private void StopHighlighting()
    {
        StopCoroutine(highlightCoroutine);
        StartCoroutine(FadeOutImage(effectImages[highlightedNumber], HIGHLIGHT_INTERVAL));
        highlightedNumber = -1;
    }

    private void ProcessPlayerInput(int number)
    {
        if (number == piCalculator.GetNumberAt(currentIndex))
        {
            comboCount++;

            int earnedScore = BASE_SCORE;
            if (comboCount > COMBO_THRESHOLD)
            {
                earnedScore += comboCount;
                UpdateComboText(comboCount);
            }

            score += earnedScore;
            scoreText.text = score.ToString();
            inputText.text += number.ToString();
            currentIndex++;
            waitTime = 0.0f;

            AdjustInputField();
        }
        else
        {
            comboText.gameObject.SetActive(false);
            comboCount = 0;
            EndGame(false);
        }
    }

    private void UpdateComboText(int count)
    {
        comboText.gameObject.SetActive(true);
        comboText.text = $"{count} Combo!";
    }

    private void AdjustInputField()
    {
        RectTransform inputFieldRect = inputText.GetComponentInParent<RectTransform>();
        while (inputText.preferredWidth > inputFieldRect.rect.width)
        {
            if (inputText.text.Length > 1) inputText.text = inputText.text.Substring(1);
            else break;
        }
    }

    IEnumerator FadeInImage(Image image, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float alpha = Mathf.Lerp(0, 1, elapsed / duration);
            image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }
        image.color = new Color(image.color.r, image.color.g, image.color.b, 1);
    }

    IEnumerator FadeOutImage(Image image, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float alpha = Mathf.Lerp(1, 0, elapsed / duration);
            image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
    }

    private void EndGame(bool isTimeUp)
    {
        gameStarted = false;
        PauseGame();

        shadowObject.SetActive(true);

        int userSeqInt = DataManager.Instance.userInfo.userSeq;
        string userSeq = userSeqInt.ToString();

        if (isTimeUp || hasFailedOnce)
        {
            StartCoroutine(SendScoreToServer(userSeq, score));

            timeUpPopup.SetActive(true);
            resultScoreText.text = score.ToString();
        }
        else
        {
            hasFailedOnce = true;
            gameOverPopup.SetActive(true);
            failScoreText.text = score.ToString();

            Button continueBtn = gameOverPopup.transform.Find("ContinueBtn").GetComponent<Button>();
            continueBtn.onClick.AddListener(() => {
                if (DataManager.Instance.settingInfo.adsYn == "N")
                {
                    GameManager gameManager = FindObjectOfType<GameManager>();
                    if (gameManager != null)
                    {
                        gameManager.ResumeGame();
                        gameManager.RestartGame();
                    }
                }
                else
                {
                    if (adManager != null)
                    {
                        adManager.ShowRewardedAd();
                    }
                }
            });

            Button homeBtn = gameOverPopup.transform.Find("HomeBtn").GetComponent<Button>();
            homeBtn.onClick.AddListener(() => {
                StartCoroutine(SendScoreToServer(userSeq, score));
            });
        }
    }

    IEnumerator SendScoreToServer(string userSeq, int finalScore)
    {
        if (string.IsNullOrEmpty(userSeq) || finalScore < 0)
        {
            yield break;
        }

        string json = "{\"userSeq\": \"" + userSeq + "\", \"score\": " + finalScore.ToString() + "}";

        UnityWebRequest request = new UnityWebRequest("http://43.201.39.209:5432/api/v1/game/score/create", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();
    }

    public void GoToHomeScene()
    {
        SceneManager.LoadScene("MainScene");
        soundManager.PlayBGM("main");
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
    }

    public void RestartGame()
    {
        gameOverPopup.SetActive(false);
        timeUpPopup.SetActive(false);
        shadowObject.SetActive(false);

        InitializeGame();

        StartCoroutine(StartCountdown());
    }
}