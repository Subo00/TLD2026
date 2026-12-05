using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    [SerializeField] Transform target;          // the object to orbit around
    [SerializeField] float speed = 60f;         // degrees per second
    [SerializeField] bool useUnscaledTime = true;   // keeps working when timeScale = 0

    void LateUpdate()
    {
        float input = 0f;
        if (Input.GetKey(KeyCode.D)) input += 1f;
        if (Input.GetKey(KeyCode.A)) input -= 1f;
        if (input == 0f) return;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        // rotate the camera's position around the target's vertical axis
        transform.RotateAround(target.position, Vector3.up, -input * speed * dt);
    }
}