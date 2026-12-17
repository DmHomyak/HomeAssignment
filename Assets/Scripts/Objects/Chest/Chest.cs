using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [SerializeField] private Animator animator;

    private bool isLooted;
    private bool isAnimating;

    private static readonly int OpenHash = Animator.StringToHash("Open");
    private static readonly int CloseHash = Animator.StringToHash("Close");

    private static readonly int IdleState = Animator.StringToHash("Idle");
    private static readonly int OpenState = Animator.StringToHash("ChestOpen");
    private static readonly int CloseState = Animator.StringToHash("ChestClose");

    public void Interact(PlayerInventory inventory)
    {
        if (isAnimating || animator.IsInTransition(0))
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        if (state.shortNameHash == IdleState)
        {
            StartCoroutine(OpenChest(inventory));
        }
        else if (state.shortNameHash == OpenState)
        {
            StartCoroutine(CloseChest());
        }
    }

    private IEnumerator OpenChest(PlayerInventory inventory)
    {
        isAnimating = true;

        animator.ResetTrigger(CloseHash);
        animator.SetTrigger(OpenHash);

        if (!isLooted)
        {
            if (inventory.TryAddItem(item))
            {
                Debug.Log($"Получен предмет {item}");
                isLooted = true;
            }
        }

        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).shortNameHash == OpenState);

        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f
            && !animator.IsInTransition(0));

        isAnimating = false;
    }

    private IEnumerator CloseChest()
    {
        isAnimating = true;

        animator.ResetTrigger(OpenHash);
        animator.SetTrigger(CloseHash);

        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).shortNameHash == CloseState);

        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).shortNameHash == IdleState
            && !animator.IsInTransition(0));

        isAnimating = false;
    }

    public void Initialize(ItemData data)
    {
        item = data;
    }

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }
}