using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class BtnItem : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Reset()
    {
        string selectTab = this.gameObject.transform.parent.transform.parent.transform.parent.name;
        Transform ctntObj = GameObject.Find(selectTab).transform.Find("Viewport").transform.Find("Content");

        foreach(Transform item in ctntObj)
        {
            if (item.Find("TxtPrice").GetComponent<TextMeshProUGUI>().text == "Applying")
            {
                item.gameObject.GetComponent<Button>().interactable = true;
                item.Find("FrameSelect").gameObject.SetActive(false);
                item.Find("TxtPrice").GetComponent<TextMeshProUGUI>().text = "Purchased";
                item.Find("TxtPrice").GetComponent<TextMeshProUGUI>().font = Resources.Load<TMP_FontAsset>("Font/LilitaOne-Regular SDF");
                item.Find("TxtPrice").GetComponent<TextMeshProUGUI>().fontSize = 55;
                item.Find("TxtPrice").GetComponent<TextMeshProUGUI>().color = new Color32(0, 68, 125, 255);
            }
        }
    }

    public void OnClick()
    {
        GameObject clickObj = EventSystem.current.currentSelectedGameObject;
        GameObject efctObj = clickObj.transform.Find("FrameSelect").gameObject;
        GameObject txtObj = clickObj.transform.Find("TxtPrice").gameObject;

        switch (clickObj.transform.Find("TxtPrice").GetComponent<TextMeshProUGUI>().text)
        {
            case "Applying":
                break;
            case "Purchased":
                if (clickObj.transform.parent.parent.parent.name == "SvKeypadList") {
                    // StoreManager.settingInfo.data.keypadSeq = int.Parse(clickObj.tag);
                    DataManager.Instance.settingInfo.keypadSeq = int.Parse(clickObj.tag);
                } else if (clickObj.transform.parent.parent.parent.name == "SvBgList") {
                    // StoreManager.settingInfo.data.themeSeq = int.Parse(clickObj.tag);
                    DataManager.Instance.settingInfo.themeSeq = int.Parse(clickObj.tag);
                }
                StartCoroutine(APIManager.SendItemSetting());

                Reset();
                clickObj.GetComponent<Button>().interactable = false;
                clickObj.transform.GetComponent<Image>().sprite = Resources.Load<Sprite>("Sprite/Frame_CardFrame03_Dim");
                efctObj.gameObject.SetActive(true);
                txtObj.GetComponent<TextMeshProUGUI>().text = "Applying";
                txtObj.GetComponent<TextMeshProUGUI>().font = Resources.Load<TMP_FontAsset>("Font/LilitaOne-Regular Outline_Extended ASCII_120 SDF");
                txtObj.GetComponent<TextMeshProUGUI>().fontSize = 55;
                txtObj.GetComponent<TextMeshProUGUI>().color = new Color32(80, 213, 0, 255);
                break;
            default:
                IAPManager.Instance.Purchase(clickObj.tag);
                break;
        }
    }
}
