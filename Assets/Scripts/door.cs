using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public Animator animator;
    public string nextSceneName;
    public bool snapToDoorCenter = true;
    public float timeToLoad = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {         
            if(other.TryGetComponent(out Animator playerAnimator))
            {
                playerAnimator.SetBool("Idle", true);
            }
            
            animator.SetBool("Open", true);

            if (other.TryGetComponent(out PlayerMove move))
            {
                move.enabled = false;
            }

            if (other.TryGetComponent(out PlayerGun gun))
            {
                gun.enabled = false;
            }

            if (other.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }

            if(other.TryGetComponent(out LineRenderer lineRenderer))
            {
                lineRenderer.enabled = false;
            }

            if(other.TryGetComponent(out AimLine aimLine))
            {
                aimLine.enabled = false;
            }

            other.transform.SetParent(transform);

            
            other.transform.localPosition = new Vector3(0f, -0.147f, 0);
            

            Invoke(nameof(LoadNextScene), timeToLoad);
        }
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}