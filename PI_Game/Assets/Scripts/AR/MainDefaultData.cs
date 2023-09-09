using System;
using UnityEngine;
using TMPro;

public class MyDefaultData : MonoBehaviour
{
    public Constants.CountryData myCountry;
    public CountryList countryList;
    private ImagePathChanger imagePathChanger;

    // Start is called before the first frame update
    void Start()
    {
        // DataManager 싱글톤 인스턴스에 접근
        DataManager dataManager = DataManager.Instance;

        DataManager.UserInfo myData = (DataManager.UserInfo)dataManager.userInfo;

        countryList = CountryList.instance;

        if (countryList != null)
        {
            myCountry = countryList.GetCountryByCode(myData.userFlag);
            SetMyCountryName();
            SetMyCountryRank();

            imagePathChanger = GetComponent<ImagePathChanger>();
            // 이미지 경로 변경 함수 호출
            imagePathChanger.ChangeImagePath(Constants.FlagImagePath + myCountry.code, null);
        }
        else
        {
            Debug.LogError("CountryList instance is null");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // 자정일 경우 랭킹 업데이트
        if (IsMidnight())
        {
            DataManager dataManager = DataManager.Instance;

            dataManager.SetDefaultData();
        }
    }

    // 사용자의 국가명 세팅 
    public TextMeshProUGUI CountryName;
    void SetMyCountryName()
    {
        CountryName.text = myCountry.name;

        if (CountryName.text.Length > 6)
        {
            CountryName.text = myCountry.name.Substring(0, 5) + "..";
        }
    }

    public TextMeshProUGUI CountryRank;
    void SetMyCountryRank()
    {
        string rankWithSuffix = CountryList.instance.GetNumberWithSuffix(myCountry.rank);
        CountryRank.text = rankWithSuffix;
    }

    // 현재 시간이 자정인지 체크하는 함수
    // - 세션이 끊기지 않은 사용자는 자정 체크하여 랭킹 업데이트 필요
    // - 세션 끊긴 사용자의 경우 재접속 시 데이터 조회해오도록 조치 필요
    public bool IsMidnight()
    {
        DateTime currentTime = DateTime.Now;
        DateTime midnight = currentTime.Date.AddDays(1).AddTicks(-1);

        TimeSpan timeDifference = midnight - currentTime;

        return timeDifference.TotalSeconds < 60; // 60초 이내라면 자정이라고 간주
    }
}
