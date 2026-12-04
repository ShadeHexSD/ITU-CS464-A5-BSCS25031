using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject coinPrefab;
    [SerializeField] PickupPool pool;
    [SerializeField] Transform player;
    [SerializeField] float interval = 1.5f;
    [SerializeField] int maxCoins = 5;
    [SerializeField] float area = 7f;
    [SerializeField] float phaseStep = 0.9f;

    float nextPhase;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        if ((pool == null && coinPrefab == null) || player == null)
        {
            Debug.LogError("Spawner needs a Pool (or Coin Prefab) and Player reference.", this);
            return;
        }

        InvokeRepeating(nameof(SpawnCoin), 1f, Mathf.Max(0.1f, interval));
    }

    void SpawnCoin()
    {
        if (pool != null)
        {
            if (pool.ActiveCount >= maxCoins) return;
        }
        else if (transform.childCount >= maxCoins)
        {
            return;
        }

        float x = Random.Range(-area, area);
        float z = Random.Range(-area, area);
        Vector3 pos = transform.position + new Vector3(x, 0.5f, z);

        if ((pos - player.position).sqrMagnitude < 4f)
            return;

        if (pool != null)
        {
            pool.Rent(pos, nextPhase);
            nextPhase += phaseStep;
        }
        else
        {
            Instantiate(coinPrefab, pos, Quaternion.identity, transform);
        }
    }
}
