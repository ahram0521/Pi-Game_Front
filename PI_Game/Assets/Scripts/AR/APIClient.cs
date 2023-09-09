using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class APIRequest : MonoBehaviour
{
    public string reponseJson;
    private string apiURL = "http://localhost:8080/api/v1"; // API 엔드포인트 URL

    // API 요청 함수
    public void SendCountryListAPIReuqestData()
    {
        // 코루틴을 사용하여 API 요청 및 응답을 처리합니다.
        StartCoroutine(SendCountryScoreAPIRequest());
    }

    // 전체 국가 랭킹 API 조회 
    IEnumerator SendCountryScoreAPIRequest()
    {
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
        }
        else
        {
            // API 응답 처리
            string responseJSON = request.downloadHandler.text;

            // 응답 JSON 데이터를 원하는 형식으로 파싱 또는 처리합니다.
            // 예: JSONUtility.FromJson, MiniJSON 등의 라이브러리를 사용하여 파싱

            // 이후 데이터 처리 또는 UI 업데이트 등을 수행합니다.
            Debug.Log("API 응답 데이터: " + responseJSON);

            reponseJson = responseJSON;
        }
    }
}
