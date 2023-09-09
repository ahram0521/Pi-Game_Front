using UnityEngine;
using UnityEngine.UI;

public class MainCountryRankImage : MonoBehaviour
{
    public int ranking;
    public Image imageComponent;
    private ImagePathChanger imagePathChanger;
    private string ImagePath;

    // Start is called before the first frame update
    void Start()
    {
        ImagePath = "CountryFlagCircle/Icon_";

        // imageComponent 초기화
        imageComponent = GetComponent<Image>();

        imagePathChanger = new ImagePathChanger();

        SetCountryRankImage();
    }

    // ranking 숫자 받아와서 해당하는 번째의 국가이미지 가져오기 
    public void SetCountryRankImage()
    {
        MainRank targetCntry = CountryList.instance.GetMainRankCntryCd(ranking);

        string iconType = ranking > 3 ? "sad_" : "happy_";
        string finalImagePath = ImagePath + iconType + targetCntry.cntryCd;

        // 이미지 경로 변경 함수 호출
        imagePathChanger.ChangeImagePath(finalImagePath, imageComponent);
    }
}
