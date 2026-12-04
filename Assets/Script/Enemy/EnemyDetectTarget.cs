using UnityEngine;

public class EnemyDetectTarget : MonoBehaviour
{
    [HideInInspector]
    public GameObject target;
    Enemy enemy;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryDetect(collision);
    }

    // Stay also fires when the enemy walks back to patrol while the player is still
    // inside the detection area (Enter would not fire again in that case).
    private void OnTriggerStay2D(Collider2D collision)
    {
        TryDetect(collision);
    }

    private void TryDetect(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        target = collision.gameObject;
        enemy.OnTargetDetected();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        // A patrol enemy that is already chasing keeps its target after the player
        // leaves the detection area; Enemy drops it when the chase limit is reached.
        if (enemy.KeepsTargetOutsideTrigger) return;

        target = null;
    }
}
