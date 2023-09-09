using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class BtnTab : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick()
    {
        GameObject clickObj = EventSystem.current.currentSelectedGameObject;
        GameObject kpTxtObj = GameObject.Find("BtnKeypad").transform.Find("TxtTab").gameObject;
        GameObject bgTxtObj = GameObject.Find("BtnBg").transform.Find("TxtTab").gameObject;
        GameObject underObj = GameObject.Find("ImgUnder").gameObject;
        Vector3 underObjPos = underObj.transform.localPosition;

        switch (clickObj.transform.Find("TxtTab").GetComponent<TextMeshProUGUI>().text)
        {
            case "Keypad":
                kpTxtObj.GetComponent<TextMeshProUGUI>().color = new Color32(255, 255, 255, 255);
                bgTxtObj.GetComponent<TextMeshProUGUI>().color = new Color32(117, 169, 240, 255);
                underObjPos.x = -245;
                GameObject.Find("StoreCanvas").transform.Find("SvBgList").gameObject.SetActive(false);
                GameObject.Find("StoreCanvas").transform.Find("SvKeypadList").gameObject.SetActive(true);
                break;
            case "Background":
                bgTxtObj.GetComponent<TextMeshProUGUI>().color = new Color32(255, 255, 255, 255);
                kpTxtObj.GetComponent<TextMeshProUGUI>().color = new Color32(117, 169, 240, 255);
                underObjPos.x = 245;
                GameObject.Find("StoreCanvas").transform.Find("SvKeypadList").gameObject.SetActive(false);
                GameObject.Find("StoreCanvas").transform.Find("SvBgList").gameObject.SetActive(true);
                break;
        }

        underObj.transform.localPosition = underObjPos;
    }
}
