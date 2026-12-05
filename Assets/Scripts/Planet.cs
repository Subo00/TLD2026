using UnityEngine;

public class Planet : MonoBehaviour
{
    public static Planet Instance;
    void Awake() => Instance = this;
}