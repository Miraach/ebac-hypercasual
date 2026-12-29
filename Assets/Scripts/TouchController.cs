using UnityEngine;
using UnityEngine.InputSystem;

public class TouchController : MonoBehaviour {

    public Vector2 pastPosition;
    public float velocity = 1f;

    void Start()
    {
        
    }

    void Update()
    {
        if (Mouse.current.leftButton.isPressed) {

            Move(Mouse.current.position.ReadValue().x - pastPosition.x);
        }

        pastPosition = Mouse.current.position.ReadValue();
    }

    public void Move(float speed) {

        transform.position += Vector3.right * Time.deltaTime * speed * velocity;
    }
}
