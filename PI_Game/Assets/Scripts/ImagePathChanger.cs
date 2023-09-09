using UnityEngine;
using UnityEngine.UI;

public class ImagePathChanger : MonoBehaviour
{
    public Image imageComponent; // Image 컴포넌트를 참조할 변수

    // 함수를 통해 이미지 경로 변경
    public void ChangeImagePath(string imagePath, Image imageElement = null)
    {
        if (imageElement != null)
        {
            imageComponent = imageElement;
        }

        // Resources 폴더에서 이미지 로드
        Sprite newSprite = Resources.Load<Sprite>(imagePath);

        // 로드된 이미지로 변경
        imageComponent.sprite = newSprite;
    }
}
