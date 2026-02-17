using UnityEngine;

public class DuckMovement : MonoBehaviour
{
    bool isMoving = true;
    const float velocity = -0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(isMoving)
            transform.Translate(0, 0, -00000.1f);
        float x = Input.GetAxisRaw("Horizontal");
        transform.Translate(x*velocity, 0, 0);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Obstacle"))
            isMoving = false;
    }
    private void OnCollisionExit(Collision collision)
    {
        isMoving = true;
    }
}
