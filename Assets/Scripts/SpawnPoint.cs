using UnityEngine;

/// <summary>
/// Place this on any GameObject to mark it as a spawn point.
/// Player must walk through the trigger to activate it.
/// </summary>
public class SpawnPoint : MonoBehaviour
{
    [Tooltip("Unique index - lower = earlier in level")]
    public int index = 0;

    private void Start()
    {
        // Ensure we have a large-enough trigger collider
        // Remove any existing collider and replace with a big BoxCollider
        foreach (var col in GetComponents<Collider>())
            Destroy(col);

        var box = gameObject.AddComponent<BoxCollider>();
        box.size = new Vector3(6f, 4f, 6f);  // big zone, hard to miss
        box.center = Vector3.zero;
        box.isTrigger = true;

        Debug.Log($"[SpawnPoint] {gameObject.name} (index {index}) ready at {transform.position}");
    }

    private void OnTriggerEnter(Collider other)
    {
        // Accept player by tag OR by CharacterController (fallback)
        bool isPlayer = other.CompareTag("Player") || other.GetComponent<CharacterController>() != null;
        if (!isPlayer) return;

        Debug.Log($"[SpawnPoint] Triggered by: {other.name} → checkpoint {index}");
        var respawn = RespawnManager.Instance;
        if (respawn != null)
            respawn.RegisterReached(this);
        else
            Debug.LogWarning("[SpawnPoint] RespawnManager not found!");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0.3f, 0.3f);
        Gizmos.DrawCube(transform.position, new Vector3(6f, 4f, 6f));
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(6f, 4f, 6f));

#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 2.5f,
            $"SP{index}: {gameObject.name}");
#endif
    }
}
