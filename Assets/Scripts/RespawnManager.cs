using UnityEngine;
using System.Collections;

/// <summary>
/// Singleton that tracks the last activated spawn point and respawns the player there.
/// Place this on any persistent GameObject in the scene (e.g. "_GameManager").
/// </summary>
public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance { get; private set; }

    private SpawnPoint _lastReached;
    private bool _isRespawning = false;

    [SerializeField] private float respawnDelay = 0.3f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        SpawnPoint[] all = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
        System.Array.Sort(all, (a, b) => a.index.CompareTo(b.index));

        if (all.Length > 0)
        {
            _lastReached = all[0];
            Debug.Log($"[RespawnManager] Found {all.Length} spawn points. Default: {_lastReached.name}");
        }
        else
        {
            Debug.LogWarning("[RespawnManager] No SpawnPoints found!");
        }
    }

    public void RegisterReached(SpawnPoint sp)
    {
        // Don't register while respawning (prevents reset on teleport)
        if (_isRespawning) return;

        if (_lastReached == null || sp.index > _lastReached.index)
        {
            _lastReached = sp;
            Debug.Log($"[RespawnManager] Checkpoint reached: {sp.name} (index {sp.index})");
        }
    }

    public void RespawnPlayer(Transform player)
    {
        if (_isRespawning) return;
        StartCoroutine(DoRespawn(player));
    }

    private IEnumerator DoRespawn(Transform player)
    {
        _isRespawning = true;

        yield return new WaitForSeconds(respawnDelay);

        if (_lastReached != null)
        {
            // Teleport using CharacterController-safe method
            var cc = player.GetComponent<CharacterController>();
            Vector3 target = _lastReached.transform.position + Vector3.up * 1.5f;

            if (cc != null)
            {
                // Warp is the correct CC teleport method
                cc.enabled = false;
                player.position = target;
                player.rotation = _lastReached.transform.rotation;
                yield return null; // wait one frame
                cc.enabled = true;
            }
            else
            {
                player.position = target;
                player.rotation = _lastReached.transform.rotation;
            }

            Debug.Log($"[RespawnManager] Player respawned at {_lastReached.name}");
        }

        // Small cooldown before accepting new checkpoint triggers
        yield return new WaitForSeconds(0.5f);
        _isRespawning = false;
    }
}
