using UnityEngine;

// 싱글톤 패턴을 사용하여 데이터 관리
public class DataManager : MonoBehaviour
{
    // 싱글톤 인스턴스
    private static DataManager instance;

    public object userInfo = null;
    public object countryRank = null;

    // 게임 내에서 공유할 데이터
    public int score = 0;
    public string playerName = "Player";
    // 인터넷 연결 여부 체크
    public bool isConnectionFail = true;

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

            SetDefaultData();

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

    public void SetDefaultData()
    {
        SetUserInfo();
        SetCountryRank("", "", 0);
    }

    // 이하 데이터 관리 메서드 등 추가 가능
    public void SetUserInfo(string uuid = "", string name = "Player 1", string countryCd = "US")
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

    private void SetCountryRank(string code, string name, int rank)
    {
        CountryList country = new CountryList();

        country.SetCountry();

        instance.countryRank = country;
    }
}
