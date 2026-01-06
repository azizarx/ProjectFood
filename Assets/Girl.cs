using UnityEngine;

public class Girl : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody2D rb;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Vector2 movement = new Vector2(Input.GetAxis("Horizontal"), 0);

        rb.linearVelocityX = movement.x * speed;
        if (movement.x != 0)
        {
            animator.SetBool("Walking", true);
            animator.SetFloat("Direction", movement.x);
        }
        else
        {
            animator.SetBool("Walking", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollectIngredient(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryCollectIngredient(collision.gameObject);
    }

    private void TryCollectIngredient(GameObject obj)
    {
        Ingredient ingredient = obj.GetComponent<Ingredient>();
        if (ingredient != null && LevelManager.Instance != null)
        {
            // Always collect - LevelManager will handle if it's wrong
            LevelManager.Instance.CollectIngredient(ingredient.ingredientName);
            Destroy(obj);
        }
    }
}
