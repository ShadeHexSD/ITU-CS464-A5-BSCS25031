using System.Collections.Generic;
using UnityEngine;

public class PickupPool : MonoBehaviour
{
    [SerializeField] Coin prefab;
    [SerializeField] int prewarmCount = 12;

    readonly Stack<Coin> free = new Stack<Coin>();
    public int ActiveCount { get; private set; }

    void Start()
    {
        for (int i = 0; i < prewarmCount; i++)
        {
            free.Push(Make());
        }
    }

    Coin Make()
    {
        Coin item = Instantiate(prefab, transform);
        item.SetPool(this);
        item.gameObject.SetActive(false);
        return item;
    }

    public Coin Rent(Vector3 position, float phase)
    {
        Coin item = free.Count > 0 ? free.Pop() : Make();
        item.transform.SetPositionAndRotation(position, Quaternion.identity);
        item.ResetForReuse(phase);
        item.gameObject.SetActive(true);
        ActiveCount++;
        return item;
    }

    public void Return(Coin item)
    {
        if (item == null) return;
        item.gameObject.SetActive(false);
        free.Push(item);
        if (ActiveCount > 0) ActiveCount--;
    }
}
