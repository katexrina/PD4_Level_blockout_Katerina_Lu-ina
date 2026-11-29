using UnityEngine;

/// <summary>
/// Attach to FallZone_Plane.
/// When the player enters the trigger, respawns them at the nearest (previous) spawn point.
/// </summary>
public class KillZone : MonoBehaviour
{
    private void Start()
    {
        // Remove concave MeshCollider (not supported as trigger)
        foreach (var col in GetComponents<Collider>())
            Destroy(col);

        // Add a flat BoxCollider trigger
        var box = gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true;
        // Make it very large and flat so nothing escapes
        box.size = new Vector3(500f, 2f, 500f);
        box.center = Vector3.zero;

        Debug.Log("[KillZone] Ready on " + gameObject.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Accept player by tag OR by CharacterController (fallback)
        bool isPlayer = other.CompareTag("Player") || other.GetComponent<CharacterController>() != null;
        if (!isPlayer) return;

        Debug.Log($"[KillZone] Player hit kill zone! Respawning...");
        var respawn = RespawnManager.Instance;
        if (respawn != null)
            respawn.RespawnPlayer(other.transform);
        else
            Debug.LogWarning("[KillZone] RespawnManager not found!");
    }
}
