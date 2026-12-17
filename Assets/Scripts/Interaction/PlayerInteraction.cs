using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerInteraction : MonoBehaviour
{
    private List<IInteractable> available = new List<IInteractable>();
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    void OnTriggerEnter(Collider other)
    {
        IInteractable obj = other.GetComponent<IInteractable>();
        if (obj != null)
        {
            if (!available.Contains(obj))
                available.Add(obj);
        }
    }

    void OnTriggerExit(Collider other)
    {
        IInteractable obj = other.GetComponentInParent<IInteractable>();
        if (obj != null)
        {
            available.Remove(obj);
        }
    }

    private void Awake()
    {
        if (inventory == null)
            inventory = GetComponentInParent<PlayerInventory>();
    }
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            IInteractable nearest = FindNearest();
            if (nearest != null) 
            {
                if (nearest is Object unityObj && unityObj == null)
                {
                    available.Remove(nearest);
                    return;
                }

                nearest.Interact(inventory);
            }    
        }  
    }

    private IInteractable FindNearest()
    {
        IInteractable nearest = null;
        float minSqrDistance = float.MaxValue;
        Vector3 myPos = transform.position;

        for (int i = available.Count - 1; i >= 0; i--)
        {
            IInteractable item = available[i];

            if (item is Object unityObj && unityObj == null)
            {
                available.RemoveAt(i);
                continue;
            }

            Component comp = item as Component;
            if (comp != null)
            {
                float sqrDist = (comp.transform.position - myPos).sqrMagnitude;
                if (sqrDist < minSqrDistance)
                {
                    minSqrDistance = sqrDist;
                    nearest = item;
                }
            }    
        }
        return nearest;
    }
}
