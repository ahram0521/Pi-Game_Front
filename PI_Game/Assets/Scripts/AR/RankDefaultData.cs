using System;
using UnityEngine;
using TMPro;

public class RankDefaultData : MonoBehaviour
{
    public Constants.CountryData myCountry;
    private ImagePathChanger imagePathChanger;
    private DataManager.UserInfo myData; // 중복 선언 삭제

    // Start is called before the first frame update
    void Start()
    {
        // DataManager 싱글톤 인스턴스에 접근
        DataManager dataManager = DataManager.Instance;

        // 중복 선언이 아니라 이미 클래스 레벨에서 선언한 변수에 대한 할당을 해야합니다.
        myData = (DataManager.UserInfo)dataManager.userInfo;

        SetMyName();
        SetMyRank();

        CountryList countryList = CountryList.instance;

        if (countryList != null)
        {
            myCountry = countryList.GetCountryByCode(myData.userFlag);

            imagePathChanger = GetComponent<ImagePathChanger>();
            // 이미지 경로 변경 함수 호출
            imagePathChanger.ChangeImagePath(Constants.FlagImagePath + myCountry.code, null);
        }

    }

    // Update is called once per frame
    void Update()
    {
        return;
    }

    // 사용자 닉네임 세팅 
    public TextMeshProUGUI MyName;
    void SetMyName()
    {
        MyName.text = myData.userName;
    }

    // 사용자 게임 점수 세팅 
    public TextMeshProUGUI MyScore;
    void SetMyRank()
    {
        MyScore.text = myData.userScore.ToString();
    }
}
