using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BtnConfirm : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    bool Open()
    {
        GameObject.Find("StoreCanvas").transform.Find("PopupConfirm").gameObject.SetActive(true);
        return true;
    }
}
