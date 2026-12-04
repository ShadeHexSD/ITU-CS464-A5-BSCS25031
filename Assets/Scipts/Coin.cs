using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int value = 1;
    [SerializeField] AudioClip pickupSound;
    [SerializeField] GameObject sparklePrefab;

    bool collected;
    PickupPool pool;
    PickupSpin spin;

    public int Value => value;

    void Awake()
    {
        spin = GetComponent<PickupSpin>();
    }

    public void SetPool(PickupPool owner) => pool = owner;

    public void ResetForReuse(float phase)
    {
        collected = false;
        if (spin != null) spin.SetPhase(phase);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        // Once the level is over the HUD/score should not change any more. Respawning is
        // deliberately NOT a blocker: a coin touched during the death animation still counts.
        if (GameManager.Instance != null && !GameManager.Instance.CanCollect) return;
        if (GameManager_03.Instance != null && !GameManager_03.Instance.CanCollect) return;

        collected = true;

        // Lecture event for ScoreListener & HUD
        GameEvents.RaiseCoinCollected(value);

        // Lecture 09 requirement: play pickup through SfxPlayer (not on destroyed object)
        if (SfxPlayer.Instance != null && pickupSound != null)
        {
            SfxPlayer.Instance.Play(pickupSound);
        }

        // Particle effect (skipped when pooled to keep GC at 0 B)
        if (sparklePrefab != null && pool == null)
        {
            Instantiate(sparklePrefab, transform.position, Quaternion.identity);
        }

        // Keep backwards compatibility with GameManager if present
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(value);
        }
        else if (GameManager_03.Instance != null)
        {
            GameManager_03.Instance.AddScore(value);
        }

        if (pool != null)
        {
            pool.Return(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
