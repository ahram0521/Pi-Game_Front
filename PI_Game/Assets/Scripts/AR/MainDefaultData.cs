using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MyDefaultData : MonoBehaviour
{
    public GameObject apiRequestComponent;

    private AllCountryList myCountry;
    private ImagePathChanger imagePathChanger;
    private DateTime lastUpdate;
    private DataManager dataManager;
    private UserInfo myData;
    private bool isSendUserApi = false;

    // Start is called before the first frame update
    void Start()
    {
        // DataManager 싱글톤 인스턴스에 접근
        dataManager = DataManager.Instance;

        myData = dataManager.userInfo;

        imagePathChanger = GetComponent<ImagePathChanger>();

        lastUpdate = DateTime.Now;

        // userSeq 세팅값을 불러오지 못 할 경우 api 조회 
        if (myData == null || myData.userSeq == 0)
        {
            isSendUserApi = true;

            SetUserInfoInMain();
        } else
        {
            if (dataManager.GetAllCountryList() == null)
            {
                Debug.Log("AllCountryList is null");

                dataManager.SetAllCountryList(() =>
                {
                    myCountry = dataManager.GetCountryByCode(myData.cntryCd);

                    dataManager.SetSettingInfo(myData.userSeq);

                    SetCountryScore();
                    SetMyCountryScore();
                });
            } else
            {
                Debug.Log("set datamanager");
                myCountry = dataManager.GetCountryByCode(myData.cntryCd);

                dataManager.SetSettingInfo(myData.userSeq);

                SetCountryScore();
                SetMyCountryScore();
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        // userSeq 세팅값을 불러오지 못 할 경우 api 조회 
        if (isSendUserApi == false && (myData == null || myData.userSeq == 0))
        {
            isSendUserApi = true;

            SetUserInfoInMain();
        }

        // 자정이거나 마지막 업데이트에서 10분이 지난 경우 랭킹 업데이트
        if (dataManager.IsMidnight() || lastUpdate.AddMinutes(10) <= DateTime.Now)
        {
            SetCountryScore();
            SetMyCountryScore();

            lastUpdate = DateTime.Now;
        }
    }

    // 메인에서 유저 정보 불러와서 세팅하기 
    private void SetUserInfoInMain()
    {
        isSendUserApi = true;

        // API 데이터 조회 
        APIRequest apiRequest = apiRequestComponent.GetComponent<APIRequest>();

        apiRequest.SetUserUUID(SystemInfo.deviceUniqueIdentifier);

        apiRequest.SendCountryListAPIReuqestData("SendGetUserAPIRequest", (responseData) =>
        {
            UserInfo[] userReponseData = JsonHelper.FromJson<UserInfo>(responseData);

            foreach (UserInfo reponseData in userReponseData)
            {
                dataManager.SetUserInfoByApiResponse(reponseData);
                dataManager.SetSettingInfo(reponseData.userSeq);

                myData = reponseData;

                break;
            }

            myCountry = dataManager.GetCountryByCode(myData.cntryCd);

            SetCountryScore();
            SetMyCountryScore();

            isSendUserApi = false;
        });
    }

    private void SetMyCountryScore()
    {
        // imageComponent 초기화
        Image imageComponentFlag = GameObject.Find("UserCountryFlag").GetComponent<Image>();
        TextMeshProUGUI textComponentName = GameObject.Find("UserCountryName").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI textComponentRank = GameObject.Find("UserCountryRank").GetComponent<TextMeshProUGUI>();

        string countryName = dataManager.GetCountryByCode(myData.cntryCd).cdNm;

        // 이미지 경로 변경 함수 호출
        imagePathChanger.ChangeImagePath("CountryFlag/Icon_Flag_" + myData.cntryCd, imageComponentFlag);
        imageComponentFlag.color = new Color32(255, 255, 255, 255);

        textComponentName.text = countryName.Length > 6 ? countryName.Substring(0, 5) + ".." : countryName;

        // API 데이터 조회 
        APIRequest apiRequest = apiRequestComponent.GetComponent<APIRequest>();

        apiRequest.SetMyCountryCd(myData.cntryCd);
        apiRequest.SendCountryListAPIReuqestData("SendMyCountryScoreAPIRequest", (responseData) => {
            MainRankMy[] myCountryScore = JsonHelper.FromJson<MainRankMy>(responseData);

            foreach (MainRankMy myCntry in myCountryScore)
            {
                if (myCntry.ranking > 0)
                {
                    // API로 순위만 받아와서 세팅하기 (해당 국가에 순위가 아직 없을 수도 있음)
                    textComponentRank.text = GetNumberWithSuffix(myCntry.ranking);
                }
            }
        });
    }

    private void SetCountryScore()
    {
        // API 데이터 조회 
        APIRequest apiRequest = apiRequestComponent.GetComponent<APIRequest>();

        apiRequest.SendCountryListAPIReuqestData("SendCountryScoreAPIRequest", (responseData) => {
            MainRank[] countryScore = JsonHelper.FromJson<MainRank>(responseData);

            SetCountryRankImage(countryScore);
            SetCountryRankText(countryScore);
        });
    }

    // ranking 숫자 받아와서 해당하는 번째의 국가이미지 가져오기 
    private void SetCountryRankImage(MainRank[] countryRank)
    {
        int ranking = 1;
        foreach (MainRank targetCntry in countryRank)
        {
            // imageComponent 초기화
            GameObject imageComponentObject = GameObject.Find("MainRankCountry_" + ranking);
            Image imageComponent = imageComponentObject.GetComponent<Image>();

            string iconType = ranking > 3 ? "Sad_" : "Happy_";
            string finalImagePath = "CountryFlagCircle/Icon_" + iconType + targetCntry.cntryCd;

            // 이미지 경로 변경 함수 호출
            imagePathChanger.ChangeImagePath(finalImagePath, imageComponent);
            imageComponent.color = new Color32(255, 255, 255, 255);

            ranking++;
            if (ranking > 8) break;
        }
    }

    private void SetCountryRankText(MainRank[] countryRank)
    {
        int ranking = 1;
        foreach (MainRank targetCntry in countryRank)
        {
            GameObject textComponentObject = GameObject.Find("MainRankCountryName_" + ranking);
            TextMeshProUGUI textComponent = textComponentObject.GetComponent<TextMeshProUGUI>();

            textComponent.text = dataManager.GetCountryByCode(targetCntry.cntryCd).cdNm;

            ranking++;

            if (ranking > 8) break;
        }
    }

    // 순위 뒤에 번째 표시 붙여주는 함수 
    private string GetNumberWithSuffix(int number)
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
