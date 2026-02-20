using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    public float runSpeed = 5f;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float moveX = Keyboard.current.aKey.isPressed ? -1 :
                      Keyboard.current.dKey.isPressed ? 1 : 0;

        transform.Translate(Vector2.right * moveX * runSpeed * Time.deltaTime);

        // Send movement speed to Animator
        animator.SetFloat("speed", Mathf.Abs(moveX));
    }
}

