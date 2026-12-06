using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float speed = 60f;              // degrees per second (A/D)
    [SerializeField] float verticalSpeed = 40f;      // degrees per second (W/S)
    [SerializeField] float maxTilt = 15f;            // max degrees up or down from the start angle
    [SerializeField] bool useUnscaledTime = true;

    float tilt;   // current offset from the starting angle

    void LateUpdate()
    {
        float h = 0f, v = 0f;
        if (Input.GetKey(KeyCode.D)) h += 1f;
        if (Input.GetKey(KeyCode.A)) h -= 1f;
        if (Input.GetKey(KeyCode.W)) v += 1f;
        if (Input.GetKey(KeyCode.S)) v -= 1f;
        if (h == 0f && v == 0f) return;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        // left/right: orbit around the world's vertical axis
        if (h != 0f)
            transform.RotateAround(target.position, Vector3.up, -h * speed * dt);

        // up/down: orbit around the camera's right axis, clamped
        if (v != 0f)
        {
            float newTilt = Mathf.Clamp(tilt + v * verticalSpeed * dt, -maxTilt, maxTilt);
            float delta = newTilt - tilt;
            tilt = newTilt;

            if (delta != 0f)
                transform.RotateAround(target.position, transform.right, delta);
        }
    }
}