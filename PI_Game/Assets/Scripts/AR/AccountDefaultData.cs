using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Linq;

public class AccountDeafultData : MonoBehaviour
{
    [System.Serializable]
    public class SendUserApiData
    {
        public string userNm;
        public string cntryCd;
        public string uuid;
    }

    public GameObject apiRequestComponent;

    public TMP_InputField myName;
    public Text myCountry;
    public Button JoinBtn;
    public TextMeshProUGUI checkInternet;

    private Text EngNamePlz;

    private DataManager dataManager;

    private SendUserApiData sendUserData;
    private UserInfo loadedData;

    private void Start()
    {
        // DataManager 싱글톤 인스턴스에 접근
        dataManager = DataManager.Instance;

        EngNamePlz = GameObject.Find("InputNamePlz").GetComponent<Text>();

        LoadUserDataPlayerPrefs();

        if (loadedData != null)
        {
            if (loadedData.userSeq > 0)
            {
                dataManager.SetAllCountryList();
                SceneManager.LoadScene("MainScene");

                return;
            }
        }

        // 버튼의 클릭 이벤트에 함수 연결
        JoinBtn.onClick.AddListener(OnButtonClick);
    }

    public void OnButtonClick()
    {
        string nameVal = myName.text;
        string countryVal = myCountry.text;

        Debug.Log("click button");

        if (nameVal.All(char.IsWhiteSpace) || string.IsNullOrWhiteSpace(nameVal))
        {
            EngNamePlz.text = "Please Enter English Name";
            return;
        }

        EngNamePlz.text = "";

        if (countryVal == "")
        {
            return;
        }

        sendUserData = new SendUserApiData();

        // inputField에서 텍스트 값 가져오기
        sendUserData.uuid = SystemInfo.deviceUniqueIdentifier;
        sendUserData.userNm = myName.text;
        sendUserData.cntryCd = myCountry.text;

        CreateGameAccount(sendUserData);
    }

    private void CreateGameAccount(SendUserApiData myAccount)
    {
        bool failInternet = Application.internetReachability == NetworkReachability.NotReachable;

        checkInternet.gameObject.SetActive(failInternet);

        if (failInternet)
        {
            Debug.Log("Invalid Text: ");
            return;
        }

        string bodyJSON = JsonUtility.ToJson(myAccount);

        // API 데이터 조회 
        APIRequest apiRequest = apiRequestComponent.GetComponent<APIRequest>();
        apiRequest.SetAPIBodyData(bodyJSON);

        apiRequest.SendCountryListAPIReuqestData("SendUserJoinAPIRequest", (responseData) =>
        {
            UserInfo[] accountInfo = JsonHelper.FromJson<UserInfo>(responseData);

            foreach(UserInfo account in accountInfo)
            {
                // PlayerPrefs 에 사용자 데이터 저장 
                SetUserPlayerPrefs(account);
                dataManager.SetUserInfo();
                dataManager.SetSettingInfo();

                break;
            }

            Debug.Log("Processed Text: ");

            // 유효한 경우 씬 이동
            SceneManager.LoadScene("MainScene");
        });
    }

    private void SetUserPlayerPrefs(UserInfo accountInfo)
    {
        string accountJSON = JsonUtility.ToJson(accountInfo);
        PlayerPrefs.SetString("UserInfo", accountJSON);
        PlayerPrefs.Save(); // 실제로 디스크에 저장하는 명령입니다. 호출하지 않으면 저장이 보장되지 않을 수 있습니다.
    }

    // PlayerPrefs에 저장된 사용자 정보가 있는지 체크 
    private void LoadUserDataPlayerPrefs()
    {
        if (PlayerPrefs.HasKey("UserInfo"))
        {
            string json = PlayerPrefs.GetString("UserInfo");

            if (json == "" || json == null) return;

            loadedData = JsonUtility.FromJson<UserInfo>(json);
        }
    }
}
