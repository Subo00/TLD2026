using UnityEngine;

public class Planet : MonoBehaviour
{
    public static Transform Center { get; private set; }
    void Awake() => Center = transform;
}