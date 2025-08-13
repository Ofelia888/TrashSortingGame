using UnityEngine;

public class BirdFlyManager : MonoBehaviour
{
    private Animator ani;

    private Vector2 spawnPosition;
    private System.Random random = new System.Random();
    private int flyChance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ani = GetComponent<Animator>();

        spawnPosition = new Vector2(transform.position.x, transform.position.y);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector2(transform.position.x - 1f * Time.deltaTime, transform.position.y);

        if (transform.position.x < -15)
        {
            transform.position = spawnPosition;
        }

        

        flyChance = random.Next(0, 2);
        if (flyChance == 1)
        {
            ani.SetBool("FlapTime", true);
        }
        else
        {
            ani.SetBool("FlapTime", false);
        }
    }
}
