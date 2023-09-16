using System;
using System.Collections.Generic;
using MiniJSON;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;
using TMPro;

public class IAPManager : MonoBehaviour, IStoreListener
{
    private IStoreController storeController; 
    private IExtensionProvider storeExtensionProvider; 

    private static IAPManager instance;

    private string itemRemoveAdsId = "1";
    // private static string[] itemKeyapdIds = {"101", "102", "103", "104", "105", "106", "107", "108", "109", "110"};
    private string[] itemKeyapdIds = {"101", "102", "103", "104", "105", "106", "107", "108", "109", "110"};
    // private static string[] itemBgIds = {"201", "202", "203", "204", "205", "206", "207", "208", "209", "210", "211", "212", "213", "214", "215", "216", "217", "218"};
    private string[] itemBgIds = {"201", "202", "203", "204", "205", "206", "207", "208", "209", "210", "211", "212", "213", "214", "215", "216", "217", "218"};

    private void InitUnityIAP()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        builder.AddProduct(itemRemoveAdsId, ProductType.NonConsumable, new IDs(){{itemRemoveAdsId, GooglePlay.Name}});

        foreach (string id in itemKeyapdIds)
        {
            builder.AddProduct(id, ProductType.NonConsumable, new IDs(){{id, GooglePlay.Name}});
        }

        foreach (string id in itemBgIds)
        {
            builder.AddProduct(id, ProductType.NonConsumable, new IDs(){{id, GooglePlay.Name}});
        }

        UnityPurchasing.Initialize(this, builder);
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extension)
    {
        Debug.Log("유니티 IAP 초기화 성공");
        storeController = controller;
        storeExtensionProvider = extension;
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"유니티 IAP 초기화 실패 {error}");

        GameObject.Find("StoreCanvas").transform.Find("PopupFail").gameObject.SetActive(true);
        GameObject popupObj = GameObject.Find("PopupFail").transform.Find("TxtSubtitle").gameObject;
        popupObj.GetComponent<TextMeshProUGUI>().text = "IAP Initialization Fail";
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"유니티 IAP 초기화 실패 {error} {message}");
        GameObject.Find("StoreCanvas").transform.Find("PopupFail").gameObject.SetActive(true);
        GameObject popupObj = GameObject.Find("PopupFail").transform.Find("TxtSubtitle").gameObject;
        popupObj.GetComponent<TextMeshProUGUI>().text = message;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
    {
        Debug.LogWarning($"구매 실패 - {product.definition.id}, {reason}");
        GameObject.Find("StoreCanvas").transform.Find("PopupFail").gameObject.SetActive(true);
        GameObject popupObj = GameObject.Find("PopupFail").transform.Find("TxtSubtitle").gameObject;
        popupObj.GetComponent<TextMeshProUGUI>().text = reason.ToString();
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        var product = args.purchasedProduct;

        // int userSeqInt = DataManager.Instance.userInfo.userSeq;
        // string userSeq = DataManager.Instance.userInfo.userSeq.ToString();
        // string userSeq = "47";
        string productId = product.definition.id;
        string productType = "AD";
        if (Array.Exists(itemKeyapdIds, i => i.Equals(productId))) {
            productType = "KP";
        } else if (Array.Exists(itemBgIds, i => i.Equals(productId))) {
            productType = "TM";
        }

        StartCoroutine(APIManager.SendPurchaseItem(StoreManager.userSeq, productType, productId));

        Debug.Log($"구매 성공 - ID : {product.definition.id}");
        GameObject.Find("StoreCanvas").transform.Find("PopupComplete").gameObject.SetActive(true);

        if (product.definition.id == itemRemoveAdsId) {
            Debug.Log("Remove Ads 구매 완료");

            StartCoroutine(APIManager.SendRemoveAds());

            GameObject.Find("BtnAds").GetComponent<Button>().interactable = false;
            GameObject.Find("BtnAds").transform.Find("FrameHold").gameObject.SetActive(true);
        } else {
            Debug.Log("Item 구매 완료");

            GameObject targetObj = GameObject.FindWithTag(product.definition.id);
            GameObject efctObj = targetObj.transform.Find("FrameSelect").gameObject;
            GameObject txtObj = targetObj.transform.Find("TxtPrice").gameObject;

            targetObj.transform.GetComponent<Image>().sprite = Resources.Load<Sprite>("Sprite/Frame_CardFrame03_Dim");
            txtObj.GetComponent<TextMeshProUGUI>().text = "Purchased";
            txtObj.GetComponent<TextMeshProUGUI>().font = Resources.Load<TMP_FontAsset>("Font/LilitaOne-Regular SDF");
            txtObj.GetComponent<TextMeshProUGUI>().fontSize = 55;
            txtObj.GetComponent<TextMeshProUGUI>().color = new Color32(0, 68, 125, 255);
        }

        if (product.hasReceipt) {
            var receiptDict = Json.Deserialize(product.receipt) as Dictionary<string, object>;
            string payload = (string)receiptDict["Payload"];

            var payloadDict = Json.Deserialize(payload) as Dictionary<string, object>;
            string json = (string)payloadDict["json"];

            var result = Json.Deserialize(json) as Dictionary<string, object>;

            string orderId = result["orderId"] as string;
            // string productId = result["productId"] as string;
            string purchaseToken = result["purchaseToken"] as string;
            long longPurchaseTime = (long)result["purchaseTime"];
            System.DateTime dateTime = new System.DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(longPurchaseTime).ToLocalTime();
            string purchaseTime = dateTime.ToString("yyyy-MM-ddTHH:mm:ss.fff");

            StartCoroutine(APIManager.SendPurchaseInfo(productType, productId, orderId, purchaseToken, purchaseTime));
        }

        return PurchaseProcessingResult.Complete;
    }

    public void Purchase(string productId)
    {
        var product = storeController.products.WithID(productId);
        if (product != null && product.availableToPurchase) {
            Debug.Log($"구매 시도 - {product.definition.id}");
            storeController.InitiatePurchase(product);
        } else {
            Debug.Log($"구매 시도 불가 - {productId}");
        }
    }

    public static IAPManager Instance {
        get {
            if (instance != null) {
                return instance;
            }

            instance = FindObjectOfType<IAPManager>();

            if (instance == null) {
                instance = new GameObject("IAP Manager").AddComponent<IAPManager>();
            }

            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        InitUnityIAP();
    }
}