using UnityEngine;
using System.Collections.Generic;

// 싱글톤 패턴을 사용하여 데이터 관리
public class DataManager : MonoBehaviour
{
    // 싱글톤 인스턴스
    private static DataManager instance;

    public object userInfo = null;
    private AllCountryList[] allCountryList;
    private Dictionary<string, AllCountryList> allCountryDic;

    // 사용자의 기본 정보 
    public class UserInfo
    {
        public string   uuid;
        public string   userName;
        public string   userFlag;
        public int      userScore;
    }

    public void Awake()
    {
        // 인스턴스가 없을 경우 새로 생성
        if (instance == null)
        {
            instance = FindObjectOfType<DataManager>();

            // 새로운 씬에 인스턴스가 없을 경우 새로 생성
            if (instance == null)
            {
                GameObject singleton = new GameObject(typeof(DataManager).Name);
                instance = singleton.AddComponent<DataManager>();
            }

            SetUserInfo();
            SetAllCountryList();

            DontDestroyOnLoad(instance.gameObject);
        }
    }

    // 싱글톤 인스턴스 가져오기
    public static DataManager Instance
    {
        get
        {
            return instance;
        }
    }

    // 이하 데이터 관리 메서드 등 추가 가능
    public void SetUserInfo(string uuid = "", string name = "Player 1", string countryCd = "IT")
    {
        if (uuid == "")
        {
            uuid = SystemInfo.deviceUniqueIdentifier;
        }
        UserInfo playerData = new UserInfo();

        // 단말기 uuid 정보 
        playerData.uuid = uuid;
        playerData.userName = name;
        playerData.userFlag = countryCd;
        playerData.userScore = 102930;

        instance.userInfo = playerData;
    }

    public void SetAllCountryList()
    {
        // allCountryList 초기화
        if (allCountryList == null)
        {
            GameObject apiComponent = GameObject.Find("APIRequestComponent");
            if (apiComponent == null) return;

            // API 데이터 조회 
            APIRequest apiRequest = apiComponent.GetComponent<APIRequest>();

            apiRequest.SendCountryListAPIReuqestData("SendCountryListAPIRequest", (responseData) => {
                allCountryList = JsonHelper.FromJson<AllCountryList>(responseData);
                allCountryDic = new Dictionary<string, AllCountryList>();

                foreach (AllCountryList country in allCountryList)
                {
                    Debug.Log("api country :: " + country.code);
                    allCountryDic.Add(country.code, country);
                }
            });
        }
    }

    public AllCountryList[] GetAllCountryList()
    {
        return allCountryList;
    }

    public Dictionary<string, AllCountryList> GetAllCountryDic()
    {
        return allCountryDic;
    }

    // 특정 코드에 해당하는 국가 정보 가져오기
    public AllCountryList GetCountryByCode(string code)
    {
        if (allCountryDic.ContainsKey(code))
        {
            return allCountryDic[code];
        }
        else
        {
            Debug.LogError("Country code not found: " + code);
            return null;
        }
    }
}
