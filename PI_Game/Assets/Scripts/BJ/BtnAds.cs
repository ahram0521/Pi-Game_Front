using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BtnAds : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // GameObject.Find("Canvas").transform.Find("PopupComplete").gameObject.SetActive(true);
        // GameObject.Find("BtnAds").GetComponent<Button>().interactable = false;
        // GameObject.Find("BtnAds").transform.Find("FrameHold").gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick()
    {
        IAPManager.Instance.Purchase(EventSystem.current.currentSelectedGameObject.tag);
    }
}
