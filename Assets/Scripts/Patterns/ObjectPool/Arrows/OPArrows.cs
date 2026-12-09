
using UnityEngine;
using System.Collections.Generic;

public class OPArrows : MonoBehaviour
{
    [Header("Pool Settings")]
    public ArrowProjectile arrowPrefab;
    public int startingPoolSize = 10;

    private Queue<ArrowProjectile> availableArrows =
        new Queue<ArrowProjectile>();

    private void Awake()
    {
        for (int i = 0; i < startingPoolSize; i++)
        {
            CreateArrow();
        }
    }

    private void CreateArrow()
    {
        ArrowProjectile arrow = Instantiate(arrowPrefab, transform);

        arrow.SetPool(this);
        arrow.gameObject.SetActive(false);

        availableArrows.Enqueue(arrow);
    }

    public ArrowProjectile GetArrow(Vector3 position, Quaternion rotation)
    {
        // Create another arrow if the pool is empty.
        if (availableArrows.Count == 0)
        {
            CreateArrow();
        }

        ArrowProjectile arrow = availableArrows.Dequeue();

        arrow.transform.SetPositionAndRotation(position, rotation);
        arrow.gameObject.SetActive(true);

        return arrow;
    }

    public void ReturnArrow(ArrowProjectile arrow)
    {
        if (arrow == null)
            return;

        arrow.gameObject.SetActive(false);

        availableArrows.Enqueue(arrow);
    }
}
