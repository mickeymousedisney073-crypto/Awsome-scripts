using UnityEngine;

public class DestroyOnStart : MonoBehaviour
{
    void Start()
    {
        Destroy(GameObject.Find("Cube (5)"));
    }
}