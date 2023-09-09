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

    private static string itemRemoveAdsId = "1";
    private static string[] itemKeyapdIds = {"101", "102", "103", "104", "105", "106", "107", "108", "109", "110"};
    private static string[] itemBgIds = {"201", "202", "203", "204", "205", "206", "207", "208", "209", "210", "211", "212", "213", "214", "215", "216", "217", "218"};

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

        GameObject.Find("Canvas").transform.Find("PopupFail").gameObject.SetActive(true);
        GameObject popupObj = GameObject.Find("PopupFail").transform.Find("TxtSubtitle").gameObject;
        popupObj.GetComponent<TextMeshProUGUI>().text = "IAP Initialization Fail";
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"유니티 IAP 초기화 실패 {error} {message}");
        GameObject.Find("Canvas").transform.Find("PopupFail").gameObject.SetActive(true);
        GameObject popupObj = GameObject.Find("PopupFail").transform.Find("TxtSubtitle").gameObject;
        popupObj.GetComponent<TextMeshProUGUI>().text = message;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
    {
        Debug.LogWarning($"구매 실패 - {product.definition.id}, {reason}");
        GameObject.Find("Canvas").transform.Find("PopupFail").gameObject.SetActive(true);
        GameObject popupObj = GameObject.Find("PopupFail").transform.Find("TxtSubtitle").gameObject;
        popupObj.GetComponent<TextMeshProUGUI>().text = reason.ToString();
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        var product = args.purchasedProduct;

        Debug.Log($"구매 성공 - ID : {product.definition.id}");
        GameObject.Find("Canvas").transform.Find("PopupComplete").gameObject.SetActive(true);

        if (product.definition.id == itemRemoveAdsId) {
            Debug.Log("Remove Ads 구매 완료");

            GameObject.Find("BtnAds").GetComponent<Button>().interactable = false;
            GameObject.Find("BtnAds").transform.Find("FrameHold").gameObject.SetActive(true);
        } else {
            Debug.Log("Item 구매 완료");

            GameObject clickObj = GameObject.FindWithTag(product.definition.id);
            GameObject efctObj = clickObj.transform.Find("FrameSelect").gameObject;
            GameObject txtObj = clickObj.transform.Find("TxtPrice").gameObject;

            clickObj.transform.GetComponent<Image>().sprite = Resources.Load<Sprite>("Sprite/Frame_CardFrame03_Dim");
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
            string productId = result["productId"] as string;
            long purchaseTime = (long)result["purchaseTime"];
            int purchaseState = (int)(long)result["purchaseState"];
            string developerPayload = result["developerPayload"] as string;
            string purchaseToken = result["purchaseToken"] as string;

            Debug.Log("Order ID: " + orderId);
        }

        // if (product.hasReceipt)
        // {
        //     var validator = new CrossPlatformValidator(GooglePlayTangle.Data(), AppleTangle.Data(), Application.identifier);

        //     try
        //     {
        //         var result = validator.Validate(product.receipt);
        //         foreach (IPurchaseReceipt productReceipt in result)
        //         {
        //             GooglePlayReceipt googlePlayReceipt = productReceipt as GooglePlayReceipt;
        //             if (googlePlayReceipt != null)
        //             {
        //                 if (null != googlePlayReceipt) {
        //                     Debug.Log($"Product ID : {googlePlayReceipt.productID}");
        //                     Debug.Log($"Purchase date : {googlePlayReceipt.purchaseDate.ToLocalTime()}");
        //                     Debug.Log($"Transaction ID : {googlePlayReceipt.transactionID}");
        //                     Debug.Log($"Purchase token : {googlePlayReceipt.purchaseToken}");
        //                 }
        //             }
        //         }
        //     }
        //     catch (IAPSecurityException)
        //     {
        //         Debug.LogError("Invalid receipt");
        //         return PurchaseProcessingResult.Complete;
        //     }
        // }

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