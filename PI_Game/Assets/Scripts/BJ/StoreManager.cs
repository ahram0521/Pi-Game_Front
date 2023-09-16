using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// 아이템 구매 정보 
[System.Serializable]
public class ItemListResponse
{
    public int code;
    public string httpStatus;
    public string message;
    public ItemInfo[] data;
}

[System.Serializable]
public class ItemInfo
{
    public int uuid;
    public string goodsType;
    public string productId;
}

// 사용자 세팅 정보
// [System.Serializable]
// public class SettingResponse
// {
//     public int code;
//     public string httpStatus;
//     public string message;
//     public SettingInfo data;
// }

public class StoreManager : MonoBehaviour
{
    // public static string userSeq = "47";
    public static string userSeq = DataManager.Instance.userInfo.userSeq.ToString();
    // public static SettingResponse settingInfo;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(InitializeStore());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator InitializeStore()
    {
        yield return StartCoroutine(InitializePurchased());
        yield return StartCoroutine(InitializeApplying());

        GameObject.Find("SvBgList").gameObject.SetActive(false);
    }

    IEnumerator InitializePurchased()
    {
        ItemListResponse itemAdList = new ItemListResponse();
        ItemListResponse itemKeypadList = new ItemListResponse();
        ItemListResponse itemBgList = new ItemListResponse();

        yield return StartCoroutine(APIManager.GetUserItem(userSeq, "AD", (response) => {
            itemAdList = JsonUtility.FromJson<ItemListResponse>(response);
            if (itemAdList.code != 200) {
                Debug.LogError(itemAdList.message);
                SceneManager.LoadScene("MainScene");
            }
        }));
        yield return StartCoroutine(APIManager.GetUserItem(userSeq, "KP", (response) => {
            itemKeypadList = JsonUtility.FromJson<ItemListResponse>(response);
            if (itemKeypadList.code != 200) {
                Debug.LogError(itemKeypadList.message);
                SceneManager.LoadScene("MainScene");
            }
        }));
        yield return StartCoroutine(APIManager.GetUserItem(userSeq, "TM", (response) => {
            itemBgList = JsonUtility.FromJson<ItemListResponse>(response);
            if (itemBgList.code != 200) {
                Debug.LogError(itemBgList.message);
                SceneManager.LoadScene("MainScene");
            }
        }));

        ItemInfo[] itemList = new ItemInfo[itemAdList.data.Length + itemKeypadList.data.Length + itemBgList.data.Length];
        itemAdList.data.CopyTo(itemList, 0);
        itemKeypadList.data.CopyTo(itemList, itemAdList.data.Length);
        itemBgList.data.CopyTo(itemList, itemAdList.data.Length + itemKeypadList.data.Length);

        foreach (ItemInfo item in itemList)
        {
            if (item.productId == "1") {
                GameObject.Find("BtnAds").GetComponent<Button>().interactable = false;
                GameObject.Find("BtnAds").transform.Find("FrameHold").gameObject.SetActive(true);
            } else {
                GameObject targetObj = GameObject.FindWithTag(item.productId);
                GameObject efctObj = targetObj.transform.Find("FrameSelect").gameObject;
                GameObject txtObj = targetObj.transform.Find("TxtPrice").gameObject;

                targetObj.transform.GetComponent<Image>().sprite = Resources.Load<Sprite>("Sprite/Frame_CardFrame03_Dim");
                txtObj.GetComponent<TextMeshProUGUI>().text = "Purchased";
                txtObj.GetComponent<TextMeshProUGUI>().font = Resources.Load<TMP_FontAsset>("Font/LilitaOne-Regular SDF");
                txtObj.GetComponent<TextMeshProUGUI>().fontSize = 55;
                txtObj.GetComponent<TextMeshProUGUI>().color = new Color32(0, 68, 125, 255);
            }
        }
    }

    IEnumerator InitializeApplying()
    {
        // yield return StartCoroutine(APIManager.GetUserSetting(userSeq, (response) => {
        //     settingInfo = JsonUtility.FromJson<SettingResponse>(response);
        //     if (settingInfo.code != 200) {
        //         Debug.LogError(settingInfo.message);
        //         SceneManager.LoadScene("MainScene");
        //     }
        // }));

        // string[] itemList = {settingInfo.data.keypadSeq.ToString(), settingInfo.data.themeSeq.ToString()};
        string[] itemList = {DataManager.Instance.settingInfo.keypadSeq.ToString(), DataManager.Instance.settingInfo.themeSeq.ToString()};

        foreach (string itemId in itemList)
        {
            GameObject targetObj = GameObject.FindWithTag(itemId);
            GameObject efctObj = targetObj.transform.Find("FrameSelect").gameObject;
            GameObject txtObj = targetObj.transform.Find("TxtPrice").gameObject;

            targetObj.GetComponent<Button>().interactable = false;
            targetObj.transform.GetComponent<Image>().sprite = Resources.Load<Sprite>("Sprite/Frame_CardFrame03_Dim");
            efctObj.gameObject.SetActive(true);
            txtObj.GetComponent<TextMeshProUGUI>().text = "Applying";
            txtObj.GetComponent<TextMeshProUGUI>().font = Resources.Load<TMP_FontAsset>("Font/LilitaOne-Regular Outline_Extended ASCII_120 SDF");
            txtObj.GetComponent<TextMeshProUGUI>().fontSize = 55;
            txtObj.GetComponent<TextMeshProUGUI>().color = new Color32(80, 213, 0, 255);
        }

        yield return true;
    }
}
