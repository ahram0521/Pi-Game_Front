using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class APIManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 사용자 구매 아이템 정보 조회
    public static IEnumerator GetUserItem(string userSeq, string type, Action<string> callback)
    {
        string url = "http://43.201.39.209:5432/api/v1/purchase/list?userSeq=" + userSeq + "&type=" + type;

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);
            callback?.Invoke(null);
        }
        else
        {
            callback?.Invoke(request.downloadHandler.text);
        }
    }

    // 사용자 세팅 정보 조회
    public static IEnumerator GetUserSetting(string userSeq, Action<string> callback)
    {
        string url = "http://43.201.39.209:5432/api/v1/setting/get/" + userSeq;

        // UnityWebRequest 생성 및 설정
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("Content-Type", "application/json"); // JSON 데이터라고 알려줌

        // API 요청 보내기
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            // 네트워크 오류 또는 HTTP 오류 처리
            Debug.LogError("API 요청 오류: " + request.error);
            callback?.Invoke(null);
        }
        else
        {
            callback?.Invoke(request.downloadHandler.text);
        }
    }

    // 구매 정보 전송
    public static IEnumerator SendPurchaseInfo(string goodsType, string productId, string orderId, string trxToken, string purchaseDt)
    {
        if (string.IsNullOrEmpty(goodsType) || string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(trxToken) || string.IsNullOrEmpty(purchaseDt))
        {
            yield break;
        }

        string json = "{\"userSeq\": \"" + DataManager.Instance.userInfo.userSeq + "\", \"goodsType\": \"" + goodsType + "\", \"productId\": \"" + productId + "\", \"orderId\": \"" + orderId + "\", \"trxToken\": \"" + trxToken + "\", \"purchaseDt\": \"" + purchaseDt + "\"}";
        // string json = "{\"userSeq\": \"" + DataManager.Instance.userInfo.userSeq + "\", \"goodsType\": \"" + goodsType + "\", \"productId\": \"" + productId + "\", \"orderId\": \"" + orderId + "\", \"trxToken\": \"" + trxToken + "\"}";

        UnityWebRequest request = new UnityWebRequest("http://43.201.39.209:5432/api/v1/purchase/trx", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();
    }

    // 아이템 구매 정보 전송
    public static IEnumerator SendPurchaseItem(string userSeq, string goodsType, string productId)
    {
        if (string.IsNullOrEmpty(userSeq) || string.IsNullOrEmpty(goodsType) || string.IsNullOrEmpty(productId))
        {
            yield break;
        }

        string json = "{\"userSeq\": \"" + userSeq + "\", \"goodsType\": \"" + goodsType + "\", \"productId\": \"" + productId + "\"}";

        UnityWebRequest request = new UnityWebRequest("http://43.201.39.209:5432/api/v1/purchase/product", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();
    }

    // 광고 제거 구매 정보 전송
    public static IEnumerator SendRemoveAds()
    {
        if (string.IsNullOrEmpty(StoreManager.userSeq))
        {
            yield break;
        }

        string url = "http://43.201.39.209:5432/api/v1/setting/ads?userSeq=" + StoreManager.userSeq;

        UnityWebRequest request = new UnityWebRequest(url, "PUT");
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();
    }

    // 아이템 적용 정보 전송
    public static IEnumerator SendItemSetting()
    {
        // if (string.IsNullOrEmpty(StoreManager.userSeq) || string.IsNullOrEmpty(StoreManager.settingInfo.data.keypadSeq.ToString()) || string.IsNullOrEmpty(StoreManager.settingInfo.data.themeSeq.ToString()))
        if (string.IsNullOrEmpty(StoreManager.userSeq) || string.IsNullOrEmpty(DataManager.Instance.settingInfo.keypadSeq.ToString()) || string.IsNullOrEmpty(DataManager.Instance.settingInfo.themeSeq.ToString()))
        {
            yield break;
        }

        // string json = "{\"userSeq\": \"" + StoreManager.userSeq + "\", \"keypadSeq\": \"" + StoreManager.settingInfo.data.keypadSeq.ToString() + "\", \"themeSeq\": \"" + StoreManager.settingInfo.data.themeSeq.ToString() + "\"}";
        string json = "{\"userSeq\": \"" + StoreManager.userSeq + "\", \"keypadSeq\": \"" + DataManager.Instance.settingInfo.keypadSeq.ToString() + "\", \"themeSeq\": \"" + DataManager.Instance.settingInfo.themeSeq.ToString() + "\"}";

        UnityWebRequest request = new UnityWebRequest("http://43.201.39.209:5432/api/v1/setting/update", "PUT");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();
    }
}
