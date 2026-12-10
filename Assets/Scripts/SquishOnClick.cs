using UnityEngine;
using UnityEngine.EventSystems;

public class SquishOnClick : MonoBehaviour, IPointerDownHandler
{
    private Transform target;            // leave empty to use this object
    [SerializeField, Range(0f, 0.5f)] float squishAmount = 0.12f;   // 0.12 = shrinks to 88%
    [SerializeField] float recoverTime = 0.12f;   // seconds to return to normal
    [SerializeField] bool keepVolume = true;      // stretches a little sideways while squished

    Vector3 baseScale;
    float squish;          // 0 = normal, 1 = fully squished
    float velocity;

    void Awake()
    {
        if (target == null) target = transform;
        baseScale = target.localScale;
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (Time.deltaTime == 0f) return;
        squish = 1f;       // snap to squished, recovery happens in Update
        velocity = 0f;
    }

    void Update()
    {
        if (squish <= 0.0001f)
        {
            if (squish != 0f) { squish = 0f; target.localScale = baseScale; }
            return;
        }

        squish = Mathf.SmoothDamp(squish, 0f, ref velocity, recoverTime, Mathf.Infinity, Time.unscaledDeltaTime);

        float s = squishAmount * squish;
        Vector3 scale = baseScale * (1f - s);
        if (keepVolume)
        {
            scale.x = baseScale.x * (1f + s * 0.5f);
            scale.z = baseScale.z * (1f + s * 0.5f);
            scale.y = baseScale.y * (1f - s);
        }
        target.localScale = scale;
    }
}