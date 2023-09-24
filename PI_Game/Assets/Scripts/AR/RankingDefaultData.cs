using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RankingDefaultData : MonoBehaviour
{
    public GameObject apiRequestComponent;

    public GameObject rankingPrefab; // 개인 랭킹 오브젝트 담을 프리팹
    public Transform parentTransform; // 생성한 오브젝트의 부모 Transform

    private DataManager dataManager;
    private AllCountryList myCountry;
    private ImagePathChanger imagePathChanger;
    private UserInfo myData; // 중복 선언 삭제
    private int myRank = 0;
    private int startY = -90;
    private int boxSpace = 180;
    private DateTime lastUpdate;

    // Start is called before the first frame update
    void Start()
    {
        // DataManager 싱글톤 인스턴스에 접근
        dataManager = DataManager.Instance;

        // 중복 선언이 아니라 이미 클래스 레벨에서 선언한 변수에 대한 할당을 해야합니다.
        myData = dataManager.userInfo;
        myCountry = dataManager.GetCountryByCode(myData.cntryCd);

        imagePathChanger = GetComponent<ImagePathChanger>();

        lastUpdate = DateTime.Now;

        SetMyCountryScoreList();

        // 내 점수 세팅 
        SetMyScore();
    }

    private void Update()
    {
        // 자정이거나 마지막 업데이트에서 10분이 지난 경우 랭킹 업데이트
        if (dataManager.IsMidnight() || lastUpdate.AddMinutes(10) <= DateTime.Now)
        {
            DestoryGameObject("RankingObject(Clone)");

            SetMyCountryScoreList();
            SetMyScore();

            lastUpdate = DateTime.Now;
        }
    }

    private void DestoryGameObject(string objectName)
    {
        // "ObjectName"이라는 이름을 가진 모든 GameObject를 찾아옵니다.
        GameObject[] objects = GameObject.FindObjectsOfType<GameObject>();

        foreach (GameObject obj in objects)
        {
            if (obj.name == objectName)
            {
                // 해당 이름을 가진 GameObject에 대한 처리를 수행합니다.
                Destroy(obj);
            }
        }
    }

    private void SetMyScore()
    {
        SetMyCountryFlag();
        SetMyName();

        APIRequest apiRequest = apiRequestComponent.GetComponent<APIRequest>();

        string sendParam = "cntryCd=" + myData.cntryCd + "&userSeq=" + myData.userSeq;

        apiRequest.SetAPIParameter(sendParam);

        apiRequest.SendCountryListAPIReuqestData("SendMyCountryScoreListAPIRequest", (responseData) => {
            RankMy[] myScoreInfo = JsonHelper.FromJson<RankMy>(responseData);

            foreach (RankMy myScore in myScoreInfo)
            {
                SetMyRank(myScore.score);
            }
        });
    }

    private void SetMyCountryFlag()
    {
        Image flagImageObject = GameObject.Find("MyCountryFlag").GetComponent<Image>();

        // 이미지 경로 변경 함수 호출
        imagePathChanger.ChangeImagePath("CountryFlag/Icon_Flag_" + myCountry.code, flagImageObject);
    }

    // 사용자 닉네임 세팅 
    private void SetMyName()
    {
        TextMeshProUGUI MyName = GameObject.Find("MyName").GetComponent<TextMeshProUGUI>();

        MyName.text = myData.userNm;
    }

    // 사용자 게임 점수 세팅 
    private void SetMyRank(int score)
    {
        TextMeshProUGUI MyScore = GameObject.Find("MyScore").GetComponent<TextMeshProUGUI>();

        MyScore.text = score.ToString();
    }

    private void SetMyScoreBottom()
    {
        GameObject myRankImageComponent = GameObject.Find("MedalOrSad");
        Image myRankImage = myRankImageComponent.GetComponent<Image>();

        GameObject myRankTextComponent = GameObject.Find("MyRankText");
        TextMeshProUGUI myRankText = myRankTextComponent.GetComponent<TextMeshProUGUI>();

        myRankImage.color = new Color32(255, 255, 255, 0);
        myRankText.text = "";

        if (myRank < 4)
        {
            string imageUrl = "RankMedal/Medal_Icon_" + (myRank > 0 ? myRank : "sad");
            Sprite sprite = Resources.Load<Sprite>(imageUrl);
            
            myRankImage.sprite = sprite;
            myRankImage.color = new Color32(255, 255, 255, 255);
        }
        else
        {
            myRankText.text = myRank.ToString();
        }
    }

    private void SetMyCountryScoreList()
    {
        APIRequest apiRequest = apiRequestComponent.GetComponent<APIRequest>();

        string sendParam = "cntryCd=" + myData.cntryCd;

        apiRequest.SetAPIParameter(sendParam);

        apiRequest.SendCountryListAPIReuqestData("SendMyCountryScoreListAPIRequest", (responseData) => {
            RankMy[] myCntryScoreList = JsonHelper.FromJson<RankMy>(responseData);
            
            int userRank = 1;
            foreach (RankMy scoreList in myCntryScoreList)
            {
                StartCoroutine(LoadRankArea(scoreList, userRank));

                userRank++;
            }

            SetMyScoreBottom();
        });
    }

    IEnumerator LoadRankArea(RankMy scoreList, int rank)
    {
        if (rankingPrefab == null)
        {
            Debug.LogWarning("Prefab, sprites, and positions must be set.");
            yield break;
        }

        if (scoreList.userSeq == myData.userSeq)
        {
            myRank = rank;
        }

        // 랭킹 영역 프리팹을 복제
        GameObject rankingParentGO = Instantiate(rankingPrefab, parentTransform);
        GameObject rankingGO = rankingParentGO.transform.Find("RankingArea").gameObject;

        GameObject rankMedalObject = rankingGO.transform.Find("medalRankImage").gameObject;
        GameObject rankTextObject = rankingGO.transform.Find("otherRankText").gameObject;

        GameObject textObject = rankingGO.transform.Find("scoreUserName").gameObject;
        GameObject scoreObject = rankingGO.transform.Find("score").gameObject;

        // UI Image 컴포넌트 가져오기
        Image rankMedalImage = rankMedalObject.GetComponent<Image>();

        TextMeshProUGUI textComponent = textObject.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI scoreComponent = scoreObject.GetComponent<TextMeshProUGUI>();

        if (rank < 4)
        {
            // Resource 폴더에서 이미지 로드
            string imageUrl = "RankMedal/Medal_Icon_" + rank;
            Sprite sprite = Resources.Load<Sprite>(imageUrl);

            // 이미지 설정
            rankMedalImage.sprite = sprite;

            // GameObject의 RectTransform 컴포넌트 가져오기
            RectTransform parentRectTransform = rankMedalImage.GetComponent<RectTransform>();

            // 새로운 너비와 높이를 설정
            parentRectTransform.sizeDelta = new Vector2((int)sprite.texture.width + 14, parentRectTransform.rect.height);

            rankTextObject.SetActive(false);
        } else
        {
            TextMeshProUGUI rankTextComponent = rankTextObject.GetComponent<TextMeshProUGUI>();

            rankTextComponent.text = rank.ToString();
            rankMedalObject.SetActive(false);
        }

        textComponent.text = scoreList.userNm;
        scoreComponent.text = scoreList.score.ToString();

        RectTransform transform = rankingGO.GetComponent<RectTransform>();
        
        int rectWidth = (int)transform.rect.width;
        int rectHeight = (int)transform.rect.height;

        int posX = 0;
        int posY = startY - (boxSpace * (rank - 1));

        Vector2 imagePos = new Vector2(posX, posY);

        // 이미지 위치 설정
        RectTransform rectTransform = rankingParentGO.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = imagePos;
    }
}
