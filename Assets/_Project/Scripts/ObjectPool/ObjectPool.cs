using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
  // --- Generic Object Pool Configuration ----------------
  private readonly T _prefab;
  private readonly Queue<T> _pool = new Queue<T>();
  private readonly Transform _parent;
  private GameObject missilePrefab;
  private int initialSize;

  // --- Constructor: Assigns Fields & Pre-Warms the Pool ---
  public ObjectPool(T prefab, int initialSize, Transform parent = null)
  {
    _prefab = prefab;
    _parent = parent;

    // Pre-warm the pool immediately upon creation
    for (int i = 0; i < initialSize; i++)
    {
      CreateNew();
    }
  }

  public ObjectPool(GameObject missilePrefab, int initialSize, Transform parent)
  {
    this.missilePrefab = missilePrefab;
    this.initialSize = initialSize;
    _parent = parent;
  }

  // --- Instantiates a Single Object, Disables & Queues It ---
  private T CreateNew()
  {
    T obj = Object.Instantiate(_prefab, _parent);
    obj.gameObject.SetActive(false);
    _pool.Enqueue(obj);
    return obj;
  }

  // --- Retrieves an Object, Positions & Activates It --------
  public T Get(Vector3 position, Quaternion rotation)
  {
    if (_pool.Count == 0)
    {
      CreateNew();
    }

    T item = _pool.Dequeue();
    item.transform.SetPositionAndRotation(position, rotation);
    item.gameObject.SetActive(true);
    return item;
  }

  // --- Disables Object & Safely Returns It to Queue -------
  public void Return(T item)
  {
    // Guard against double-returning the same object in one frame
    if (item == null || !item.gameObject.activeSelf) return;

    item.gameObject.SetActive(false);
    _pool.Enqueue(item);
  }
}
