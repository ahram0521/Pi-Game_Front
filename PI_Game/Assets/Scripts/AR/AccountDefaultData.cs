using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class AccountDeafultData : MonoBehaviour
{
    public TextMeshProUGUI myName;
    public TextMeshProUGUI myCountry;
    public Button JoinBtn;
    public string JoinValid;
    public TextMeshProUGUI checkInternet;

    protected DataManager dataManager;

    public class newAccount
    {
        public string uuid;
        public string name;
        public string countryCd;
    }

    private newAccount inputMyAccount;

    private void Start()
    {
        // DataManager 싱글톤 인스턴스에 접근
        dataManager = DataManager.Instance;

        // 버튼의 클릭 이벤트에 함수 연결
        JoinBtn.onClick.AddListener(OnButtonClick);
    }

    public void OnButtonClick()
    {
        string nameVal = myName.text;
        string countryVal = myCountry.text;

        if (nameVal == "" || countryVal == "")
        {
            return;
        }

        inputMyAccount = new newAccount();

        // inputField에서 텍스트 값 가져오기
        inputMyAccount.uuid = SystemInfo.deviceUniqueIdentifier;
        inputMyAccount.name = myName.text;
        inputMyAccount.countryCd = myCountry.text;

        bool isValid = CreateGameAccount();

        if (isValid)
        {
            Debug.Log("Processed Text: ");

            // 전역 변수에 유저 정보 저장 
            //dataManager.SetUserInfo(inputMyAccount.uuid, inputMyAccount.name, inputMyAccount.countryCd);

            // 유효한 경우 씬 이동
            SceneManager.LoadScene("MainScene");
        }
        else
        {
            Debug.Log("Invalid Text: ");
            // 유효하지 않은 경우에 대한 처리
        }
    }

    private bool CreateGameAccount()
    {
        bool failInternet = Application.internetReachability == NetworkReachability.NotReachable;

        checkInternet.gameObject.SetActive(failInternet);

        if (failInternet)
        {
            return false;
        }

        // DB에 데이터 insert 후 완료 여부 반환
        return true;
    }
}
