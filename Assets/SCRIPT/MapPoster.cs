using UnityEngine;
using UnityEngine.UI;

public class MapPoster : MonoBehaviour
{
    [SerializeField] Sprite[] posterTexture;
    Image image;

    void OnEnable()
    {
        int SceneIndex = PlayerPrefs.GetInt("SceneIndex", 0);
        image = GetComponent<Image>();
        image.sprite = posterTexture[SceneIndex-1];
    }
}
