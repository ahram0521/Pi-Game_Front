using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MainRank
{
    public string cntryCd;
    public int score;
    public string userNm;
}

[System.Serializable]
public class MainRankMy
{
    public string cntryCd;
    public int score;
    public string userNm;
}

[System.Serializable]
public class AllCountryList
{
    public int cdSeq;
    public string cdGrp;
    public string cdNm;
    public string code;
}

public class CountryList : MonoBehaviour
{
    public GameObject apiComponent;
    public static CountryList instance;

    // CountryList 안에 Dictionary<string, AllCountryList> 변수 추가
    private Dictionary<string, AllCountryList> countryList;


    // 쓰는 곳 없어보임 확인 후 삭제 필요 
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
            //SetMainRank();    // TEMP 변경 필요 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetCountry()
    {
        // countryList 초기화
        if (countryList == null)
        {
            countryList = new Dictionary<string, AllCountryList>();

            apiComponent = GameObject.Find("APIRequsetComponent");

            // API 데이터 조회 
            APIRequest apiRequest = apiComponent.GetComponent<APIRequest>();

            apiRequest.SendCountryListAPIReuqestData("SendCountryListAPIRequest", (responseData) => {
                AllCountryList[] allCountryList = JsonHelper.FromJson<AllCountryList>(responseData);

                foreach (AllCountryList list in allCountryList)
                {
                    countryList.Add(list.code, list);
                }
            });
        }
    }

    // 특정 코드에 해당하는 국가 정보 가져오기
    public AllCountryList GetCountryByCode(string code)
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
}
