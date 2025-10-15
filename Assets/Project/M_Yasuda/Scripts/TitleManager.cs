using UnityEngine;

public class TitleManager : MonoBehaviour
{
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void GameStart()
    {
        rb.useGravity = true;
    }
}
