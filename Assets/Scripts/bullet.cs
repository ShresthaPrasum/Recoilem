using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 6.69f;

    public LayerMask hitMask;

   void Update()
    {
        float distance = speed * Time.deltaTime;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, distance, hitMask);

        if(hit.collider == null)
        {
            transform.position+= transform.right * distance;
            return;
        }

        Destroy(gameObject);
    } 
}