using System;
using UnityEngine;
using System.Collections.Generic;

// 사용자의 기본 정보
[System.Serializable]
public class UserInfo
{
    public int userSeq;
    public string userNm;
    public string cntryCd;
    public string uuid;
}

// 사용자의 세팅 정보
[System.Serializable]
public class SettingInfo
{
    public int settingSeq;
    public int userSeq;
    public int keypadSeq;
    public int themeSeq;
    public string adsYn;
}

// 싱글톤 패턴을 사용하여 데이터 관리
public class DataManager : MonoBehaviour
{
    // 싱글톤 인스턴스
    private static DataManager instance;

    public UserInfo userInfo;
    public SettingInfo settingInfo;
    private AllCountryList[] allCountryList;
    private Dictionary<string, AllCountryList> allCountryDic;
    private UserInfo accountData;

    public void Start()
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
    public void SetUserInfo()
    {
        if (PlayerPrefs.HasKey("UserInfo")) {
            string json = PlayerPrefs.GetString("UserInfo");
            accountData = JsonUtility.FromJson<UserInfo>(json);

            //SetSettingInfo(accountData.userSeq);
        }

        instance.userInfo = accountData;
    }

    // API에서 조회한 유저데이터로 userInfo 재세팅 
    public void SetUserInfoByApiResponse(UserInfo userData)
    {
        instance.userInfo = userData;
    }

    public void SetAllCountryList(Action onCompleteCallback = null)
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
                    allCountryDic.Add(country.code, country);
                }

                onCompleteCallback?.Invoke();
            });
        }
    }

    public void SetSettingInfo(int userSeq = 0)
    {
        userSeq = userSeq > 0 ? userSeq : userInfo.userSeq;

        // settingInfo 초기화
        if (settingInfo.userSeq == 0)
        {
            GameObject apiComponent = GameObject.Find("APIRequestComponent");
            if (apiComponent == null) return;

            // API 데이터 조회 
            APIRequest apiRequest = apiComponent.GetComponent<APIRequest>();

            apiRequest.SetMyUserSeq(userSeq);

            apiRequest.SendCountryListAPIReuqestData("SendUserSettingAPIRequest", (responseData) => {
                SettingInfo[] mySettingInfo = JsonHelper.FromJson<SettingInfo>(responseData);

                foreach (SettingInfo setting in mySettingInfo)
                {
                    instance.settingInfo = setting;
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

    // 현재 시간이 자정인지 체크하는 함수
    public bool IsMidnight()
    {
        DateTime currentTime = DateTime.Now;
        DateTime midnight = currentTime.Date.AddDays(1).AddTicks(-1);

        TimeSpan timeDifference = midnight - currentTime;

        return timeDifference.TotalSeconds < 60; // 60초 이내라면 자정이라고 간주
    }
}
