using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] Cars;
    void Awake()
    {
        int carno = PlayerPrefs.GetInt("SelectedCarNo", 0);
        GameObject obj = Instantiate(Cars[carno]);
    }
}
