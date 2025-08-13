using UnityEngine;

public class DragDropHandler : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer ren;
    private Animator ani;
    private AudioManager audioManager;

    private bool dragging = false;
    private bool objectMatch = false;
    private Vector3 offset;

    private float spawnPositionX;
    private float spawnPositionY;

    private float spawnScaleX;
    private float spawnScaleY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ren = GetComponent<SpriteRenderer>();
        ani = GetComponent<Animator>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

        spawnPositionX = transform.position.x;
        spawnPositionY = transform.position.y;

        spawnScaleX = transform.localScale.x;
        spawnScaleY = transform.localScale.y;
    }

    void Update()
    {
        if (dragging)
        {
            // Move object in comparison to original offset
            transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition) + offset;
        }

        if (ani.GetCurrentAnimatorStateInfo(0).IsName("Disappear"))
        {
            Destroy(gameObject);
        }
    }

    private void OnMouseDown()
    {
        if (ani.GetCurrentAnimatorStateInfo(0).IsName("Match"))
        {
            return;
        }

        ren.sortingOrder += 1;

        // Saves difference between objects center and clicked point
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dragging = true;
        transform.localScale = new Vector2(1, 1);
        audioManager.PlaySFX(audioManager.pickUp);
    }

    private void OnMouseUp()
    {
        dragging = false;
        if (objectMatch == false)
        {
            transform.position = new Vector2(spawnPositionX, spawnPositionY);
            transform.localScale = new Vector2(spawnScaleX, spawnScaleY);
            
            ren.sortingOrder -= 1;
            audioManager.PlaySFX(audioManager.matchIncorrect);
        }
        else
        {
            ani.SetTrigger("Match");
            audioManager.PlaySFX(audioManager.matchCorrect);

            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (CheckCollision(collision))
        {
            objectMatch = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        objectMatch = false;
    }

    private bool CheckCollision(Collision2D collision)
    {
        if (collision.gameObject.transform.parent.name == "Bins")
        {
            GameObject bin = collision.gameObject;

            if
            (
                (bin.name == "Green" && transform.parent.name == "Green") ||
                (bin.name == "Yellow" && transform.parent.name == "Yellow") ||
                (bin.name == "Blue" && transform.parent.name == "Blue") ||
                (bin.name == "Brown" && transform.parent.name == "Brown")
            )
            {
                return true;
            }
        }
        
        return false;
    }
}
