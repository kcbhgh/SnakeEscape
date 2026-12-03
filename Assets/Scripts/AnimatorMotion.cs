using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatorMotion : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        bool isMoving = Keyboard.current.wKey.isPressed ||
                        Keyboard.current.aKey.isPressed ||
                        Keyboard.current.sKey.isPressed ||
                        Keyboard.current.dKey.isPressed ||
                        Keyboard.current.upArrowKey.isPressed ||
                        Keyboard.current.downArrowKey.isPressed ||
                        Keyboard.current.leftArrowKey.isPressed ||
                        Keyboard.current.rightArrowKey.isPressed;

        animator.SetBool("IsMoving", isMoving);
    }
}
