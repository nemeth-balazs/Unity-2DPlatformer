using UnityEngine;
using UnityEngine.UIElements;

public class Portal : MonoBehaviour
{
    public GameObject connectedDoor;

    public float moveSpeed = 5.0f;

    private GameObject player = null;
    private float originGravityScale = 0f;

    public bool canMovePlayer = true;
    private float portalCooldown = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!canMovePlayer) { return; }

        if (this.connectedDoor == null) { return; }

        Debug.Log("connectedDoor van");

        if (collision.tag != "Player") { return; }

        Debug.Log("collider player");

        Door door = this.gameObject.GetComponent<Door>();
        if (door == null) {  return; }

        Debug.Log("door van");

        if (!door.isOpen) { return; }

        Debug.Log("door open");

        player = collision.gameObject;

        EnableBoxCollider(false);

        originGravityScale = SetPlayerGravity(0f);

        EnablePlayerController(false);

        EnableSpriteRendere(false);

        Portal connectedPortalScript = connectedDoor.GetComponent<Portal>();
        if (connectedPortalScript != null){
            connectedPortalScript.canMovePlayer = false;
        }

        Debug.Log("player set");
    }

    private void MovePlayer() {

        if (!canMovePlayer) { return; }

        if (player == null) { return; };

        Debug.Log("MovePlayer: player van");

        if (this.connectedDoor == null) { return; }

        Debug.Log("MovePlayer: connectedDoor van");

        Transform positionPlayer = player.transform;

        Transform connectedDoor = this.connectedDoor.transform;

        float step = moveSpeed * Time.deltaTime;

        positionPlayer.position = Vector2.MoveTowards(
            positionPlayer.position,
            connectedDoor.position,
            step
        );

        if (Vector2.Distance(positionPlayer.position, connectedDoor.position) < 0.01f)
        {
            positionPlayer.position = connectedDoor.position;

            EnableBoxCollider(true);

            SetPlayerGravity(originGravityScale);

            EnablePlayerController(true);

            EnableSpriteRendere(true);

            Invoke(nameof(EnablePortal), portalCooldown);

            player = null;
        }
    }

    private float SetPlayerGravity(float gravity) {

        if (player == null) { return 0f;}

        Rigidbody2D rigidBody = player.GetComponent<Rigidbody2D>();
        if (rigidBody == null) { return 0f; }

        Debug.Log("MovePlayer: collider Collider2D és Rigidbody2D van");

        float originGravity = rigidBody.gravityScale;
        rigidBody.gravityScale = gravity;

        return originGravity;
    }

    private void EnableSpriteRendere(bool bEnable) {

        if (player == null) { return; }

        SpriteRenderer[] renderers = player.GetComponentsInChildren<SpriteRenderer>();

        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.enabled = bEnable;
        }
    }

    private void EnablePortal()
    {
        if (connectedDoor == null) { return; }

        Portal connectedPortalScript = connectedDoor.GetComponent<Portal>();

        if (connectedPortalScript != null)
        {
            connectedPortalScript.canMovePlayer = true;
        }
    }

    private void EnablePlayerController(bool bEnable) {

        if (player == null) { return; }

        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController == null) { return; }

        playerController.enabled = bEnable;
    }

    private void EnableBoxCollider(bool bEnable)
    {
        if (player == null) { return; }

        CapsuleCollider2D collider = player.GetComponent<CapsuleCollider2D>();
        if (collider == null) { return; }

        Transform groundCheck = player.transform.Find("GroundCheck");
        if (groundCheck == null) { return; }

        Transform wallSlide = player.transform.Find("WallSlide");
        if (wallSlide == null) { return; }

        Transform feet = player.transform.Find("Feet");
        if (feet == null) { return; }

        BoxCollider2D groundCheckBoxCollider = groundCheck.GetComponent<BoxCollider2D>();
        if (groundCheckBoxCollider == null) { return; }

        BoxCollider2D wallSlideBoxCollider = wallSlide.GetComponent<BoxCollider2D>();
        if (wallSlideBoxCollider == null) { return; }

        BoxCollider2D feetBoxCollider = feet.GetComponent<BoxCollider2D>();
        if (feetBoxCollider == null) { return; }

        collider.enabled = bEnable;
        groundCheckBoxCollider.enabled = bEnable;
        wallSlideBoxCollider.enabled = bEnable;
        feetBoxCollider.enabled = bEnable;
    }
}
