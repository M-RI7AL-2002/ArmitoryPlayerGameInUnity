using UnityEngine;
using TMPro;

public class GeometryZone : MonoBehaviour
{
    public string correctObjectName;          // Example: "Cube"
    public TextMeshProUGUI messageText;       // Drag a TMP text object from Canvas
    private bool isCorrect = false;

    private void Start()
    {
        Debug.Log($"{gameObject.name}: GeometryZone script started.");
        if (messageText != null)
            messageText.text = "";
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{gameObject.name}: Trigger entered by {other.name}");

        if (other.CompareTag("Pickable"))
        {
            if (other.name.Contains(correctObjectName))
            {
                isCorrect = true;
                Debug.Log($"{gameObject.name}: Correct object placed ({other.name})");

                if (messageText != null)
                    messageText.text = $" {correctObjectName} is in the right zone!";
            }
            else
            {
                isCorrect = false;
                Debug.Log($"{gameObject.name}: Wrong object ({other.name})");

                if (messageText != null)
                    messageText.text = $" Wrong object. This zone is for {correctObjectName}.";
            }
        }
        else
        {
            Debug.Log($"{gameObject.name}: Object entered trigger but is not pickable.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"{gameObject.name}: Trigger exited by {other.name}");

        if (other.CompareTag("Pickable"))
        {
            if (messageText != null)
                messageText.text = "";

            isCorrect = false;
            Debug.Log($"{gameObject.name}: Object removed from zone ({other.name})");
        }
    }
}
