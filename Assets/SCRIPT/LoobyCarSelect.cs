using UnityEngine;

public class LoobyCarSelect : MonoBehaviour
{
    [SerializeField] int TotalCar;
    [SerializeField] GameObject[] Cars;
    [SerializeField] GameObject LeftArrowButtonObject;
    [SerializeField] GameObject RightArrowButtonObject;
    int SelectedCarNo;
    void Start()
    {
        CarSelect();
    }

    void Update()
    {
        if (SelectedCarNo == 0)
        {
            LeftArrowButtonObject.SetActive(false);
        }
        else
        {
            LeftArrowButtonObject.SetActive(true);
        }


        if (SelectedCarNo == TotalCar - 1)
        {
            RightArrowButtonObject.SetActive(false);
        }
        else
        {
            RightArrowButtonObject.SetActive(true);
        }
    }

    public void LeftArrowButton()
    {
        SelectedCarNo -= 1; ;
        PlayerPrefs.SetInt("SelectedCarNo", SelectedCarNo);
        CarSelect();
    }

    public void RightArrowButton()
    {
        SelectedCarNo += 1; ;
        PlayerPrefs.SetInt("SelectedCarNo", SelectedCarNo);
        CarSelect();
    }

    void CarSelect()
    {
        GameObject[] existingCars = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject car in existingCars)
        {
            Destroy(car);
        }

        int carno = PlayerPrefs.GetInt("SelectedCarNo", 0);

        GameObject obj = Instantiate(Cars[carno]);

        foreach (var comp in obj.GetComponents<Component>())
        {
            if (!(comp is Transform))
            {
                Destroy(comp);
            }
        }

        foreach (Transform child in obj.transform)
        {
            if (child.name == "sounds" || child.name == "Canvas")
                Destroy(child.gameObject);

            foreach (Transform grandchild in child)
            {
                if (grandchild.name == "ParticleSystem(Shift)" || grandchild.name == "WheelParticle(Brake)" || grandchild.name == "tyre mark")
                    Destroy(grandchild.gameObject);
            }
        }

        obj.transform.position = new Vector3(1.23f, 0, -1.14f);
        obj.transform.rotation = Quaternion.Euler(0, 180, 0);
    }
}
