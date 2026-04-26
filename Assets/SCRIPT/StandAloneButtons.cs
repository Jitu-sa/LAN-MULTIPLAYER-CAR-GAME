using UnityEngine;
using UnityEngine.SceneManagement;

public class StandAloneButtons : MonoBehaviour
{
    [SerializeField] GameObject LoobyCanvas;
    [SerializeField] GameObject CarSelectCanvas;
    [SerializeField] GameObject MapSelectCanvas;

    public void MapButton(int SceneIndexReturned)
    {
        int SceneIndex=SceneIndexReturned;
        PlayerPrefs.SetInt("SceneIndex",SceneIndex);
        MapSelectCanvas.SetActive(false);
        LoobyCanvas.SetActive(true);

    }
    public void StartButton()
    {
        int SceneIndex = PlayerPrefs.GetInt("SceneIndex", 0);
        SceneManager.LoadScene(SceneIndex);
    }

    public void GarageButton()
    {
        CarSelectCanvas.SetActive(true);
        LoobyCanvas.SetActive(false);
    }

    public void SelectButton() 
    {
        LoobyCanvas.SetActive(true);
        CarSelectCanvas.SetActive(false);
    }

    public void MapSelectButton()
    {
        MapSelectCanvas.SetActive(true);
        LoobyCanvas.SetActive(false);
    }
}
