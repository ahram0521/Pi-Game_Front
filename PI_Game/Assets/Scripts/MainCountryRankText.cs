using UnityEngine;
using TMPro;

public class MainCountryRankText : MonoBehaviour
{
    public int ranking;
    public TextMeshProUGUI countryNameArea;

    // Start is called before the first frame update
    void Start()
    {
        SetCountryRankText();
    }

    // JSON 데이터를 어디에 저장해놓고 불러올지 정리 필요
    // ranking 숫자 받아와서 해당하는 번째의 국가명 가져오기 
    void SetCountryRankText()
    {
        MainRank targetCntry = CountryList.instance.GetMainRankCntryCd(ranking);
        Constants.CountryData cntryInfo = CountryList.instance.GetCountryByCode(targetCntry.cntryCd);

        countryNameArea.text = cntryInfo.name;
    }
}
