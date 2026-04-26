using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.VisualScripting;

public class PlayerController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    [SerializeField] WheelCollider frontLeftWheel, frontRightWheel, backLeftWheel, backRightWheel;

    [Header("Wheel Transforms (for visuals)")]
    [SerializeField] Transform frontLeftTransform, frontRightTransform;

    [Header("Smokes")]
    [SerializeField] ParticleSystem smoke1;
    [SerializeField] ParticleSystem smoke2;
    [SerializeField] GameObject boostsmoke1;
    [SerializeField] GameObject boostsmoke2;

    [Header("Tyre mark")]
    [SerializeField] TrailRenderer tyremark1;
    [SerializeField] TrailRenderer tyremark2;

    [Header("Car Settings")]
    [SerializeField] float maxMotorTorque = 1500f;
    [SerializeField] float accelerationRate = 500f;
    [SerializeField] float brakeForce = 3000f;
    [SerializeField] float maxSteerAngle = 45f;
    [SerializeField] float steerSpeed = 5f;
    [SerializeField] float speed;
    [SerializeField] float currentTorque = 0f;
    [SerializeField] float currentSteer = 0f;

    [Header("Camera shake")]
    [SerializeField] CinemachineCamera vcam;
    private CinemachineBasicMultiChannelPerlin perlin;
    [SerializeField] Volume ColourVolume;
    Vignette cornercolour;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] Slider BoostEnergySlider;
    [SerializeField] TextMeshProUGUI timer;
    [SerializeField] TextMeshProUGUI Startertimer;
    [SerializeField] TextMeshProUGUI finaltime;
    [SerializeField] GameObject gamecanvas;
    [SerializeField] GameObject gameovercanvas;
    [SerializeField] GameObject gamestartercanvas;
    [SerializeField] GameObject OnGameBoostButton;

    [Header("SOUND")]
    [SerializeField] AudioSource enginesound;
    [SerializeField] AudioSource boostsound;
    [SerializeField] AudioSource driftsound;
    [SerializeField] AudioSource crashsound;

    [Header("Air check")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float groundCheckDistance = 1.0f;
    [SerializeField] bool flying = false;

    float time = 0;
    float timeconstant = 1;
    float startertime = -4;
    private Rigidbody rb;
    bool isdrifting=false;
    bool isboosting=false;
    bool isgamestsrted=false;
    bool isfrontacceleration = false;
    bool isbackacceleration=false;

    public bool isdrift;
    public bool isboost;
    public bool isbrake;
    public static bool iscrash =false;
    public static float boostenegry;

    private void Start()
    {
        AutoAssignValue();

        Debug.Log("start method executed");
        StartCoroutine(GameStarter());

        boostenegry = 100;

        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.5f, 0);

        vcam.GetComponent<CinemachineCamera>();
        perlin = vcam.GetComponent<CinemachineBasicMultiChannelPerlin>();
        ColourVolume.GetComponent<Volume>();
        if (ColourVolume.profile.TryGet(out cornercolour))
        {
            Debug.Log("Vignette override found!");
        }
        else
        {
            Debug.LogError("Vignette override missing in Volume Profile!");
        }

        if (SceneManager.GetActiveScene().buildIndex==2)
        {
            //
        }
    }

    void AutoAssignValue()
    {
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>(true);

        foreach (GameObject obj in allObjects)
        {
            if (obj.activeInHierarchy && obj.name.StartsWith("CinemachineCamera"))
            {
                vcam = obj.GetComponent<Unity.Cinemachine.CinemachineCamera>();
            }

            else if (obj.activeInHierarchy && obj.name.StartsWith("Global Volume"))
            {
                ColourVolume = obj.GetComponent<UnityEngine.Rendering.Volume>();
            }

            else if (obj.name.StartsWith("speedometer"))
            {
                speedText = obj.GetComponent<TMPro.TextMeshProUGUI>();
            }

            else if (obj.name.StartsWith("Boost energy bar"))
            {
                BoostEnergySlider = obj.GetComponent<UnityEngine.UI.Slider>();
            }

            else if (obj.name.StartsWith("Timer"))
            {
                timer = obj.GetComponent<TMPro.TextMeshProUGUI>();
            }

            else if (obj.name.StartsWith("Start Timer"))
            {
                Startertimer = obj.GetComponent<TMPro.TextMeshProUGUI>();
            }

            else if (obj.name.StartsWith("score text"))
            {
                finaltime = obj.GetComponent<TMPro.TextMeshProUGUI>();
            }

            else if (obj.name.StartsWith("Game canvas"))
            {
                gamecanvas = obj;
            }

            else if (obj.name.StartsWith("Game over canvas"))
            {
                gameovercanvas = obj;
            }

            else if (obj.name.StartsWith("Game Starter Canvas"))
            {
                gamestartercanvas = obj;
            }

            else if (obj.name.StartsWith("Boost button"))
            {
                OnGameBoostButton = obj;
            }
        }
    }

    private void Update()
    {
        if (FinishLine.lap==3)
        {
            isgamestsrted = false;
            timeconstant = 0;
            gamestartercanvas.SetActive(false);
            gameovercanvas.SetActive(true);
            gamecanvas.SetActive(false);

            int minutes = Mathf.FloorToInt(time / 60);
            int seconds = Mathf.FloorToInt(time % 60);
            finaltime.text = "Time=" + minutes + ":" + seconds;
        }
        if (isgamestsrted)
        {
            gamecanvas.SetActive(true);
            ButtonExecution();
            HandleSteering();
            ShowSpeed();
            ShowBoost();
            carsound();
            Airtime();
            Timer();
            Startertimer.text = "";
        }
        if (!isgamestsrted)
        {
            enginesound.volume = 0;
            driftsound.volume = 0;
            boostsound.volume = 0;
            smoke1.Stop();
            smoke2.Stop();
            tyremark1.emitting = false;
            tyremark2.emitting = false;
            boostsmoke1.SetActive(false);
            boostsmoke2.SetActive(false);

            startertime += Time.deltaTime;
            int seconds = Mathf.FloorToInt(startertime % 60 *-1);
            Startertimer.text = seconds.ToString();
        }
    }

    IEnumerator GameStarter()
    {
        yield return new WaitForSeconds(3);
        isgamestsrted = true;
    }

    void Timer()
    {
        time +=timeconstant *Time.deltaTime;
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        timer.text =minutes+":"+seconds;
    }

    void Airtime()
    {
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        flying = !isGrounded;

        if (flying)
        {
            boostenegry += 10f * Time.deltaTime;
        }
    }

    public void BoostButton(bool value)
    {
        isboost = value;
    }

    public void BrakeButton(bool value)
    {
        isbrake = value;
    }

    public void DriftButton(bool value)
    {
        isdrift = value;
    }

    public void ResetButton()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public void FrontAccelerationButton(bool value)
    {
        isfrontacceleration=value;
    }

    public void BackAccelerationButton(bool value)
    {
        isbackacceleration = value;
    }

    void ButtonExecution()
    {
        if (isboost)
        {
            boost();
        }
        if (isbrake)
        {
            smoke1.Stop();
            smoke2.Stop();
            brake();
        }
        if (!isbrake && !isboost && SceneManager.GetActiveScene().buildIndex!=2)        {
            autoaccelerate();
        }
        if (isdrift)
        {
            Drift();
        }
        if (!isbrake && !isdrift)
        {
            smoke1.Stop();
            smoke2.Stop();
            tyremark1.emitting = false;
            tyremark2.emitting = false;
            isdrifting = false;
        }
        if (!isdrift && !isboost)
        {
            camerashake(0);
        }
        if (!isdrift)
        {
            ChangeStiffness(backLeftWheel, 5f);
            ChangeStiffness(backRightWheel, 5f);
        }
        if (!isboost)
        {
            boostsmoke1.SetActive(false);
            boostsmoke2.SetActive(false);
            isboosting = false;
            if (vcam.Lens.FieldOfView > 60)
            {
                vcam.Lens.FieldOfView -= 10 * Time.deltaTime;
            }

            if (cornercolour.intensity.value > 0)
            {
                cornercolour.intensity.value -= 0.4f * Time.deltaTime;
            }
        }

        if (isfrontacceleration)
        {
            accelerationRate = 500f;
            autoaccelerate();
        }
        if (isbackacceleration)
        {
            accelerationRate = -500f;
            autoaccelerate();
        }
        if (!isfrontacceleration && !isbackacceleration && !isboost && SceneManager.GetActiveScene().buildIndex == 2)
        {
            SetBrakes(brakeForce);
            backLeftWheel.motorTorque = 0;
            backRightWheel.motorTorque = 0;
            currentTorque = 0;
        }
    }

    void carsound()
    {
        if (isboosting)
        {
            boostsound.volume=1;
            enginesound.volume = 0;
        }
        if (!isboosting)
        {
            boostsound.volume=0;
            float enginevolume = speed / 100;
            enginesound.volume = enginevolume;
        }

        if (isdrifting)
        {
            driftsound.volume=1;
        }
        if (!isdrifting)
        {
            driftsound.volume = 0;
        }

        if (iscrash)
        {
            crashsound.volume = speed/100f;
        }
        if (!iscrash)
        {
            crashsound.volume = 0;
        }
    }


    void Drift()
    {
        ChangeStiffness(backLeftWheel, 1.5f);
        ChangeStiffness(backRightWheel, 1.5f);

        smoke1.Play();
        smoke2.Play();

        tyremark();
        camerashake(0.15f);

        isdrifting = true;
    }

    void ChangeStiffness(WheelCollider wheel, float stiffness)
    {
        WheelFrictionCurve friction = wheel.sidewaysFriction;
        friction.stiffness = stiffness;
        wheel.sidewaysFriction = friction;
    }

    public void camerashake(float amplitude)
    {
        perlin.FrequencyGain = 100;
        perlin.AmplitudeGain = amplitude;
    }
    void tyremark()
    {
        tyremark1.emitting = true;
        tyremark2.emitting = true;
    }

    void boost()
    {
        if (boostenegry>0)
        {
            camerashake(0.15f);
            backLeftWheel.motorTorque = 5000;
            backRightWheel.motorTorque = 5000;
            boostsmoke1.SetActive(true);
            boostsmoke2.SetActive(true);
            boostenegry -= 5f * Time.deltaTime;
            isboosting=true;
            OnGameBoostButton.GetComponent<Image>().color = UnityEngine.ColorUtility.TryParseHtmlString("#3DC3FF", out var c) ? c : Color.white;

            if (vcam.Lens.FieldOfView<75)
            {
                vcam.Lens.FieldOfView += 10 * Time.deltaTime;
            }

            if (cornercolour.intensity.value<0.5)
            {
                cornercolour.intensity.value += 0.4f * Time.deltaTime;
            }
        }
        else
        {
            backLeftWheel.motorTorque = 0;
            backRightWheel.motorTorque = 0;
            boostsmoke1.SetActive(false);
            boostsmoke2.SetActive(false);
            isboosting = false;
            OnGameBoostButton.GetComponent<Image>().color = UnityEngine.ColorUtility.TryParseHtmlString("#FFFFFF", out var c) ? c : Color.white;
            if (vcam.Lens.FieldOfView > 60)
            {
                vcam.Lens.FieldOfView -= 10 * Time.deltaTime;
            }

            if (cornercolour.intensity.value > 0)
            {
                cornercolour.intensity.value -= 0.4f * Time.deltaTime;
            }
        }
    }

    void autoaccelerate()
    {
        currentTorque += accelerationRate * Time.deltaTime;
        currentTorque = Mathf.Clamp(currentTorque, -maxMotorTorque, maxMotorTorque);

        SetBrakes(0); // release brakes

        if (speed<100)
        {
            SetBrakes(0);
            backLeftWheel.motorTorque = currentTorque;
            backRightWheel.motorTorque = currentTorque;
        }
        else
        {
            SetBrakes(brakeForce);
            backLeftWheel.motorTorque = 0;
            backRightWheel.motorTorque = 0;
        }
    }

    void brake()
    {
        if (speed > 30) // still moving forward
        {
            // Apply brakes until car slows down
            SetBrakes(brakeForce);
            backLeftWheel.motorTorque = 0;
            backRightWheel.motorTorque = 0;
            tyremark();
            isdrifting = true;
        }
        else
        {
            // Release brakes fully for reverse
            SetBrakes(0);

            // Apply strong reverse torque
            backLeftWheel.motorTorque = -maxMotorTorque;
            backRightWheel.motorTorque = -maxMotorTorque;
            isdrifting=false;
        }
    }

    void SetBrakes(float force)
    {
        frontLeftWheel.brakeTorque = force;
        frontRightWheel.brakeTorque = force;
        backLeftWheel.brakeTorque = force;
        backRightWheel.brakeTorque = force;
    }

void HandleSteering()
{
    float targetSteer = 0f;

    // Get phone tilt on X-axis
    float tilt = Input.acceleration.x;

    // Sensitivity control
    float steerInput = Mathf.Clamp(tilt * 2f, -1f, 1f);

    // Convert tilt to steering angle
    targetSteer = steerInput * maxSteerAngle;

    // Smooth steering
    currentSteer = Mathf.Lerp(currentSteer, targetSteer, Time.deltaTime * steerSpeed);

    // Apply to wheels
    frontLeftWheel.steerAngle = currentSteer;
    frontRightWheel.steerAngle = currentSteer;

    // Visual rotation (optional)
    frontLeftTransform.localRotation = Quaternion.Euler(0, currentSteer, 0);
    frontRightTransform.localRotation = Quaternion.Euler(0, currentSteer, 0);
}


    void ShowSpeed()
    {
        speed = rb.linearVelocity.magnitude * 3.6f; // m/s ? km/h
        if (speedText != null)
            speedText.text = Mathf.RoundToInt(speed) + "";
    }

    void ShowBoost()
    {
        BoostEnergySlider.value = boostenegry;
    }
}
