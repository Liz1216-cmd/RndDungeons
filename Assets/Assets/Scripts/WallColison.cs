using UnityEngine;

public class WallColison : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 0.01f);

        foreach (Collider collider in colliders)
        {
            if (collider.tag == "Walls")
            {
                Destroy(gameObject);
                return;
            }
        }

        GetComponent<Collider>().enabled = true;
    }

    
}
