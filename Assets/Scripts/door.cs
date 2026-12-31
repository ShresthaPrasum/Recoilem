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
            animator.SetTrigger("Open");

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