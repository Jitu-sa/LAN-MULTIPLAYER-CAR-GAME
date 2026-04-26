using TMPro;
using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public Transform forwardDirection; // assign your finish line transform
    public PlayerController playercontrollercontroller;
    [SerializeField] TextMeshProUGUI LapText;
    public static int lap = -1;

    private void Start()
    {
        lap = -1;
    }
    void Update()
    {
        if (lap>-1)
        {
            LapText.text=lap.ToString();
        }
        else
        {
            LapText.text = "";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 carForward = -other.transform.forward; // Inverted because your car faces -Z
            Vector3 finishForward = forwardDirection.forward;

            float dot = Vector3.Dot(carForward, finishForward);

            if (!playercontrollercontroller.isbrake)
            {
                if (dot > 0.5f)
                {
                    Debug.Log(" Correct direction!");
                    lap += 1;
                }
                else
                {
                    Debug.Log(" Wrong direction!");
                    lap -= 1;
                }
            }

            if (playercontrollercontroller.isbrake)
            {
                if (dot < 0.5f)
                {
                    Debug.Log(" Correct direction!");
                    lap += 1;
                }
                else
                {
                    Debug.Log(" Wrong direction!");
                    lap -= 1;
                }
            }

        }
    }
}
