using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreateAccountButtons : MonoBehaviour
{
    private Text hiddenCountryCd;
    private TextMeshProUGUI myCountryInput;

    private void Start()
    {
        hiddenCountryCd = GameObject.Find("hiddenCountryCd").GetComponent<Text>();
        myCountryInput = GameObject.Find("CountryName").GetComponent<TextMeshProUGUI>();
    }

    public void OnImageClick(Transform parentTransform, GameObject imageGO, GameObject textObject, AllCountryList countryInfo)
    {
        Debug.Log("On Image Click !!");
        // 전체 체크박스 해제 
        parentTransform.Find("CheckIcon").gameObject.SetActive(false);
        imageGO.transform.Find("CheckIcon").gameObject.SetActive(true);

        hiddenCountryCd.text = textObject.GetComponent<Text>().text;
        myCountryInput.text = countryInfo.cdNm;
    }
}
