using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 15f;

    private Rigidbody2D rb;
    private Animator anim;
    private bool grounded;
    private float move;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");

        if (anim != null)
        {
            anim.speed = move != 0 ? 0.2f : 0f;
        }

        if (move != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(move);
            transform.localScale = scale;
        }

        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.AddForce(Vector2.up * jumpForce,
                ForceMode2D.Impulse);
            grounded = false;
        }

        // 掉出畫面，重新開始
        if (transform.position.y <
            Camera.main.transform.position.y - 7f)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            move * moveSpeed, rb.linearVelocity.y);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
                grounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        grounded = false;
    }

    // 碰到終點旗，進入過關畫面
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Goal")
        {
            SceneManager.LoadScene("ClearScene");
        }
    }
}
