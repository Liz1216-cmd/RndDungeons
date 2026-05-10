using UnityEngine;

public class MoveCamera : MonoBehaviour
{

    [Header("Bobbing")]
    public float bobSpeed = 14f;
    public float bobAmount = 0.05f;
    private float timer;

    public Rigidbody PlayerRb;

    public Transform CameraPosition;

    private void Update()
    {
        transform.position = CameraPosition.position;

        Vector3 horizontalVel = new Vector3(PlayerRb.linearVelocity.x, 0, PlayerRb.linearVelocity.z);

        if (horizontalVel.magnitude > 0.1f)
        {
            timer += Time.deltaTime * bobSpeed;
            float offset = Mathf.Sin(timer) * bobAmount;

            transform.position = new Vector3(transform.position.x,transform.position.y + offset, transform.position.z);
        }
        else
        {
            timer = 0;
            
        }
    }



}
