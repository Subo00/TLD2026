using UnityEngine;

public class SpreadOrb : MonoBehaviour
{
    [SerializeField] float duration = 1f;
    [SerializeField] float arcHeight = 0.5f; // tune to your globe's size

    Node source, target;
    Transform globe;
    float t;

    public void Launch(Node from, Node to)
    {
        source = from;
        target = to;
        globe = Planet.Center;
        transform.position = from.childObject.transform.position;
    }

    void Update()
    {
        t += Time.deltaTime / duration;

        // recalculated every frame, so it still works if the globe rotates
        Vector3 a = source.childObject.transform.position - globe.position;
        Vector3 b = target.childObject.transform.position - globe.position;
        Vector3 p = Vector3.Slerp(a, b, t);
        p += p.normalized * (Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) * arcHeight);
        transform.position = globe.position + p;

        if (t >= 1f)
        {
            target.AddAffected(1f);
            Destroy(gameObject);
        }
    }
}