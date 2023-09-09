using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MainRank
{
    public string cntryCd;
    public int score;
}

public class CountryList : MonoBehaviour
{
    public static CountryList instance;

    public static CountryList Instance
    {
        get
        {
            return instance;
        }
    }

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            SetCountry();
            SetMainRank();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // CountryList 안에 Dictionary<string, Country> 변수 추가
    private Dictionary<string, Constants.CountryData> countryList;

    // #### TEMP #### //
    // prefab 에 국가 리스트 존재 여부 확인하여 없을 경우 DB 조회하여 세팅 필요
    // 세팅 완료 된 후에는 prefab 국가 리스트 가져다가 쓰는 걸로
    public void SetCountry()
    {
        // countryList 초기화
        if (countryList == null)
        {
            countryList = new Dictionary<string, Constants.CountryData>();
        }

        // DB에서 조회해온 데이터로 세팅 필요
        foreach (Constants.CountryData obj in Constants.CountryConstants)
        {
            // #### TEMP #### //
            // 랭킹 정보는 DB 조회 값 배열에 저장하여 국가코드로 해당하는 순위 넣어주기
            // 개인 스코어 테이블에서 group by 필요 
            obj.rank = 1;

            countryList.Add(obj.code, obj);
        }
    }

    // 메인 로비 국가별 등수 정보 세팅
    public MainRank[] mainRanks;
    public void SetMainRank()
    {
        // DB에서 조회해온 데이터로 세팅 필요
        string jsonArrayText = "[{\"cntryCd\":\"KR\",\"score\":10000},{\"cntryCd\":\"US\",\"score\":5000},{\"cntryCd\":\"JP\",\"score\":1000}]";

        // JSON 데이터를 C# 객체로 변환
        mainRanks = JsonHelper.FromJson<MainRank>(jsonArrayText);
    }

    // 메인 로비 해당 등수에 해당하는 국가코드/스코어 반환 
    public MainRank GetMainRankCntryCd(int rankNum)
    {
        return mainRanks[rankNum - 1];
    }

    // 특정 코드에 해당하는 국가 정보 가져오기
    public Constants.CountryData GetCountryByCode(string code)
    {
        if (countryList.ContainsKey(code))
        {
            return countryList[code];
        }
        else
        {
            Debug.LogError("Country code not found: " + code);
            return null;
        }
    }

    // 순위 뒤에 번째 표시 붙여주는 함수 
    public string GetNumberWithSuffix(int number)
    {
        string strNum = number.ToString();

        // 11, 12, 13은 항상 "th" 접미사
        if (number >= 11 && number <= 13)
        {
            return strNum + "th";
        }

        string suffix;

        switch (number % 10)
        {
            case 1:
                suffix = "st";
                break;
            case 2:
                suffix = "nd";
                break;
            case 3:
                suffix = "rd";
                break;
            default:
                suffix = "th";
                break;
        }

        return strNum + suffix;
    }
}
