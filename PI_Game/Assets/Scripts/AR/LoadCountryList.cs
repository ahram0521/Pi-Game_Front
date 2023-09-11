using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class LoadCountryList : MonoBehaviour
{
    public GameObject imagePrefab; // 이미지를 담을 프리팹
    public Transform parentTransform; // 생성한 오브젝트의 부모 Transform

    private DataManager dataManager;
    private AllCountryList[] allCountryList;
    

    private GameObject[] images;
    private int boxPerLine = 4;
    private int startX = -315;
    private int flagIdx = 1;
    private int lineNumber = 1;

    private void Start()
    {
        dataManager = DataManager.Instance;

        allCountryList = dataManager.GetAllCountryList();

        // 이미지 URL 배열 순회
        foreach (AllCountryList country in allCountryList)
        {
            StartCoroutine(LoadImage(country.code));

            flagIdx++;
        }
    }

    private IEnumerator LoadImage(string countryCd)
    {
        if (imagePrefab == null)
        {
            Debug.LogWarning("Prefab, sprites, and positions must be set.");
            yield break;
        }

        string imageUrl = "CountryFlag/Icon_Flag_" + countryCd;
        AllCountryList countryInfo = dataManager.GetCountryByCode(countryCd);

        // Resource 폴더에서 이미지 로드
        Sprite sprite = Resources.Load<Sprite>(imageUrl);

        // 이미지를 담을 프리팹을 복제
        GameObject imageGO = Instantiate(imagePrefab, parentTransform);
        GameObject selectObject = imageGO.transform.Find("CompleteSelectBtn").gameObject;

        GameObject imageObject = selectObject.transform.Find("SelectionCountryImage").gameObject;
        GameObject textObject = selectObject.transform.Find("SelectionCountryName").gameObject;

        // UI Image 컴포넌트 가져오기
        //Image imageComponent = imageGO.GetComponent<Image>();
        Image imageComponent = imageObject.GetComponent<Image>();

        Text textComponent = textObject.GetComponent<Text>();

        RectTransform transform = imageGO.GetComponent<RectTransform>();

        if (flagIdx == 1)
        {
            selectObject.transform.Find("CheckIcon").gameObject.SetActive(true);
        }

        selectObject.GetComponent<Button>().onClick.AddListener(() => {
            Debug.Log("test click ");
            selectObject.GetComponent<CreateAccountButtons>().OnImageClick(parentTransform, imageGO, textObject, countryInfo);
        });

        // 이미지 설정
        imageComponent.sprite = sprite;
        textComponent.text = countryCd;

        int rectWidth = (int) transform.rect.width;
        int rectHeight = (int) transform.rect.height;

        float line = (float)flagIdx / (float) boxPerLine;
        int flagLine = (int) Mathf.Ceil(line);
        int boxSpace = (80 * (flagLine - 1));
        int addHeightSize = flagLine;

        int posX = startX + (210 * (lineNumber - 1));
        int posY = (rectHeight * addHeightSize + boxSpace) * -1;
        //Debug.Log("rectHeight : " + rectHeight + " // flagLine : " + flagLine + " // boxSpace : " + boxSpace);

        Vector2 imagePos = new Vector2(posX, posY);

        // 이미지 위치 설정
        RectTransform rectTransform = imageGO.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = imagePos;

        lineNumber++;
        if ((float)flagIdx % (float)boxPerLine == 0)
        {
            lineNumber = 1;
        }

        // 이미지 GameObject를 배열에 저장
        //images[i] = imageGO;
    }
}
