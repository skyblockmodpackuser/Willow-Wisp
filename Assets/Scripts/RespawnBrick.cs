using UnityEngine;

public class RespawnBrick : MonoBehaviour
{
    [Tooltip("Drag your RespawnPoint empty object here")]
    public Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RespawnPlayer(other.gameObject);
        }
    }

    private void RespawnPlayer(GameObject player)
    {
        // Temporarily disable CharacterController if your player uses one,
        // otherwise it will override transform.position changes.
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // Reset velocity if the player uses a Rigidbody
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Move the player to the spawn point
        player.transform.position = respawnPoint.position;
        Physics.SyncTransforms();

        if (cc != null) cc.enabled = true;
    }
}