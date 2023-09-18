using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class APIRequest : MonoBehaviour
{
    // 대리자 선언
    public delegate void APICallback(string responseData);

    private int myUserSeq;
    private string myCountryCd = null;
    private string apiURL = "http://43.201.39.209:5432/api/v1"; // API 엔드포인트 URL
    private string bodyJSON = "";
    private string param = "";
    private string userUUID = "";

    private APICallback callbackFunction;
    private bool isRequesting = false; // API 요청 중인지 여부를 추적하는 변수

    public void SetMyUserSeq(int userSeq)
    {
        myUserSeq = userSeq;
    }

    public void SetMyCountryCd(string cntryCd)
    {
        myCountryCd = cntryCd;
    }

    public void SetUserUUID(string uuid)
    {
        userUUID = uuid;
    }

    public void SetAPIBodyData(string data)
    {
        bodyJSON = data;
    }

    public void SetAPIParameter(string paramData)
    {
        param = paramData;
    }

    // API 요청 함수
    public void SendCountryListAPIReuqestData(string apiName, APICallback callback)
    {
        // API 요청 중이라면 대기하고 재요청
        if (isRequesting)
        {
            StartCoroutine(WaitAndRetry(apiName, callback));
            return;
        }

        // 대리자 변수에 콜백 함수 할당
        callbackFunction = callback;

        // API 요청 보내기
        StartCoroutine(apiName);
    }

    // API 요청을 대기하고 재요청하는 코루틴
    IEnumerator WaitAndRetry(string apiName, APICallback callback)
    {
        while (isRequesting)
        {
            yield return new WaitForSeconds(1f); // 1초 대기
        }

        // 이전 요청이 완료되면 새로운 요청 시작
        SendCountryListAPIReuqestData(apiName, callback);
    }


    // ######################################################

    // 전체 국가 랭킹 API 조회 
    IEnumerator SendCountryScoreAPIRequest()
    {
        // API 요청 중 상태를 설정
        isRequesting = true;

        string url = apiURL + "/game/score/cntry";

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);

            callbackFunction(null); // null 데이터를 콜백에 전달
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            callbackFunction(responseJSON); // 응답 데이터를 콜백에 전달
        }

        // API 요청 완료 후 상태를 해제
        isRequesting = false;
    }

    // 내 국가 랭킹 API 조회 
    IEnumerator SendMyCountryScoreAPIRequest()
    {
        // API 요청 중 상태를 설정
        isRequesting = true;

        string url = apiURL + "/game/score/" + myCountryCd;

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);

            callbackFunction(null); // null 데이터를 콜백에 전달
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            callbackFunction(responseJSON); // 응답 데이터를 콜백에 전달
        }

        // API 요청 완료 후 상태를 해제
        isRequesting = false;
    }


    // 국가 리스트 API 조회 
    IEnumerator SendCountryListAPIRequest()
    {
        // API 요청 중 상태를 설정
        isRequesting = true;

        string url = apiURL + "/code/list/CNTRY";

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);

            callbackFunction(null); // null 데이터를 콜백에 전달
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            callbackFunction(responseJSON); // 응답 데이터를 콜백에 전달
        }

        // API 요청 완료 후 상태를 해제
        isRequesting = false;
    }


    // 회원가입 정보 저장 
    IEnumerator SendUserJoinAPIRequest()
    {
        // API 요청 중 상태를 설정
        isRequesting = true;

        string url = apiURL + "/user/join";

        // UnityWebRequest 생성
        UnityWebRequest request = new UnityWebRequest(url, "POST");
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // 요청 바디 데이터 설정
        byte[] bodyRaw = Encoding.UTF8.GetBytes(bodyJSON);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);

            callbackFunction(null); // null 데이터를 콜백에 전달
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            callbackFunction(responseJSON); // 응답 데이터를 콜백에 전달
        }

        // API 요청 완료 후 상태를 해제
        isRequesting = false;
    }

    // 회원가입 여부 체크 
    IEnumerator SendGetUserAPIRequest()
    {
        // API 요청 중 상태를 설정
        isRequesting = true;

        string url = apiURL + "/user/get/" + userUUID;

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);

            callbackFunction(null); // null 데이터를 콜백에 전달
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            callbackFunction(responseJSON); // 응답 데이터를 콜백에 전달
        }

        // API 요청 완료 후 상태를 해제
        isRequesting = false;
    }


    // 국가별 개인 랭킹 API 조회 
    IEnumerator SendMyCountryScoreListAPIRequest()
    {
        // API 요청 중 상태를 설정
        isRequesting = true;

        string url = apiURL + "/game/score/user";

        if (param != "")
        {
            url += "?" + param;
        }

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);

            callbackFunction(null); // null 데이터를 콜백에 전달
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            callbackFunction(responseJSON); // 응답 데이터를 콜백에 전달
        }

        // API 요청 완료 후 상태를 해제
        isRequesting = false;
    }

    // 사용자 세팅 API 조회 
    IEnumerator SendUserSettingAPIRequest()
    {
        // API 요청 중 상태를 설정
        isRequesting = true;

        string url = apiURL + "/setting/get/" + myUserSeq;

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);

            callbackFunction(null); // null 데이터를 콜백에 전달
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            callbackFunction(responseJSON); // 응답 데이터를 콜백에 전달
        }

        // API 요청 완료 후 상태를 해제
        isRequesting = false;
    }
}
