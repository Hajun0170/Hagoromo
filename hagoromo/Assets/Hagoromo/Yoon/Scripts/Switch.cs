using UnityEngine;

public class Switch : Toggle
{
    private bool isPlayerInRange = false;
    public GameObject explainText;
    private void Update() {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E)) {
            onToggle.Invoke();
        }
    }
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            isPlayerInRange = true;
            explainText.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            isPlayerInRange = false;
            explainText.SetActive(false);
        }
    }
}
