using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using TMPro;

public class CarCollisonHandeller : MonoBehaviour
{
    public PlayerController playercontrollercontroller;

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("railing"))
        {
            StartCoroutine(crashhandaller());
        }

        if (collision.gameObject.CompareTag("Terrain"))
        {
            Debug.Log("refresh");
            StartCoroutine(MoveNearNearestRoadNode());
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("BoostBootle"))
        {
            Debug.Log("collide with player");
            if (PlayerController.boostenegry < 70)
            {
                PlayerController.boostenegry += 30;
            }
            if (PlayerController.boostenegry < 100 && PlayerController.boostenegry > 70)
            {
                PlayerController.boostenegry += 100 - PlayerController.boostenegry;
            }
            Destroy(other.gameObject);
        }
    }

    IEnumerator crashhandaller()
    {
        PlayerController.iscrash = true;
        playercontrollercontroller.camerashake(5f);
        yield return new WaitForSeconds(2);
        PlayerController.iscrash = false;
        playercontrollercontroller.camerashake(0);
    }

    IEnumerator MoveNearNearestRoadNode()
    {
        yield return new WaitForSeconds(2);
        GameObject[] nodes = GameObject.FindGameObjectsWithTag("RoadNode");

        GameObject nearest = null;
        float minDist = Mathf.Infinity;
        Vector3 currentPos = transform.position;

        // Find nearest RoadNode
        foreach (GameObject node in nodes)
        {
            if (node == gameObject) continue; // skip self if same tag
            float dist = Vector3.Distance(currentPos, node.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = node;
            }
        }

        // Move this object just above the nearest RoadNode
        if (nearest != null)
        {
            Vector3 newPos = nearest.transform.position;
            newPos.y += 0f; //offset only on Y-axis
            transform.position = newPos;
        }
    }
}
