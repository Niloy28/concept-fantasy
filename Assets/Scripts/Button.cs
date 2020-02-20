using UnityEngine;
using UnityEngine.Events;

public class Button : MonoBehaviour
{
    [SerializeField] private UnityEvent buttonPressEvent;

    protected Animator animator;

    protected void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void SetButtonSelected(bool isSelected)
    {
        animator.SetBool("isSelected", isSelected);
    }

    public void ButtonPressRoutine()
    {
        buttonPressEvent.Invoke();
    }
}
