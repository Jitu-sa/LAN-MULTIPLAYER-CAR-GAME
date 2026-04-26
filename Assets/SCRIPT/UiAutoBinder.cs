using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIAutoBinder : MonoBehaviour
{
    void Start()
    {
        BindAllButtons();
    }

    public void BindAllButtons()
    {
        // Find the player (you can change this condition if needed)
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null)
        {
            Debug.LogWarning("No PlayerController found to bind UI buttons.");
            return;
        }

        // Find all EventTrigger components in the scene
        EventTrigger[] triggers = FindObjectsOfType<EventTrigger>(true);

        foreach (EventTrigger trigger in triggers)
        {
            string buttonName = trigger.gameObject.name.ToLower();

            trigger.triggers.Clear(); // Clear existing bindings

            // BOOST button
            if (buttonName.Contains("boost"))
            {
                AddEvent(trigger, EventTriggerType.PointerDown, () => player.BoostButton(true));
                AddEvent(trigger, EventTriggerType.PointerUp, () => player.BoostButton(false));
            }

            // BRAKE button
            else if (buttonName.Contains("brake"))
            {
                AddEvent(trigger, EventTriggerType.PointerDown, () => player.BrakeButton(true));
                AddEvent(trigger, EventTriggerType.PointerUp, () => player.BrakeButton(false));
            }

            // DRIFT button
            else if (buttonName.Contains("drift"))
            {
                AddEvent(trigger, EventTriggerType.PointerDown, () => player.DriftButton(true));
                AddEvent(trigger, EventTriggerType.PointerUp, () => player.DriftButton(false));
            }

            // RESET button
            else if (buttonName.Contains("reset"))
            {
                AddEvent(trigger, EventTriggerType.PointerClick, () => player.ResetButton());
            }

            //Front acceleration button
            else if (buttonName.Contains("front"))
            {
                AddEvent(trigger, EventTriggerType.PointerDown, () => player.FrontAccelerationButton(true));
                AddEvent(trigger, EventTriggerType.PointerUp, () => player.FrontAccelerationButton(false));
            }

            //Back acceleration button
            else if (buttonName.Contains("back"))
            {
                AddEvent(trigger, EventTriggerType.PointerDown, () => player.BackAccelerationButton(true));
                AddEvent(trigger, EventTriggerType.PointerUp, () => player.BackAccelerationButton(false));
            }
        }

        Debug.Log("UI Buttons bound automatically!");
    }

    private void AddEvent(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction action)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener((eventData) => action());
        trigger.triggers.Add(entry);
    }
}
