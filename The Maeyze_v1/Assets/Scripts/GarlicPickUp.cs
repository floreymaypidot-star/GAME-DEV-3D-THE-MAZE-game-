using UnityEngine;

// Ilagay sa bawang. Kusang napupulot kapag malapit na ang player.
public class GarlicPickup : MonoBehaviour
{
    [SerializeField] private float pickupRange = 4f;    // gaano kalapit para mapulot

    private PlayerGarlic _player;

    void Start()
    {
        _player = FindObjectOfType<PlayerGarlic>();
        if (_player == null) Debug.LogError("GarlicPickup: walang PlayerGarlic. Idagdag ito sa Player.");
    }

    void Update()
    {
        if (_player == null) return;

        Vector3 offset = _player.transform.position - transform.position;
        offset.y = 0f;    // layo sa sahig lang, hindi kasama ang taas
        if (offset.sqrMagnitude > pickupRange * pickupRange) return;

        if (_player.TryPickUp())    // false kapag puno na ang dala
        {
            enabled = false;
            Destroy(gameObject);
        }
    }

    // Dilaw na bilog sa Scene view para makita ang abot
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}