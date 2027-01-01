using System.Collections;
using UnityEngine;
using  UnityEngine.InputSystem;

public class oneWay : MonoBehaviour
{
    public Collider2D playerCollider;

    public LayerMask oneWayLayer;

    public float dropTime = 0.5f;

    void Update()
    {
        if(!Keyboard.current.sKey.wasPressedThisFrame)
        {
            return;
        }

         var origin = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y - 0.05f);
        var hit = Physics2D.Raycast(origin, Vector2.down, 0.35f, oneWayLayer);

        if (hit.collider){
            StartCoroutine(Drop(hit.collider));
        }

    }

    IEnumerator Drop(Collider2D platform)
    {
        Physics2D.IgnoreCollision(playerCollider,platform,true);

        yield return new WaitForSeconds(dropTime);

        Physics2D.IgnoreCollision(playerCollider,platform,false);
    }
}