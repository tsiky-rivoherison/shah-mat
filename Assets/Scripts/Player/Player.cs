using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Player : MonoBehaviour
{
    public float defaultMoveSpeed = 3f;
    private float moveSpeed;
    private Rigidbody2D rb;
    private Vector2 moveDirection;

    private SwitchPlayer switchPlayer;
    private PlayerHealth playerHealth;
    private bool isTeleporting = false;
    private float teleportCooldown = 0.2f;

    public Tilemap waterTilemap;
    public Transform spawnPoint;

    private Player() {}
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D manquant sur l'objet Player !");
        }

        switchPlayer = GetComponent<SwitchPlayer>();
        if (switchPlayer == null)
        {
            Debug.LogError("SwitchPlayer script is missing on the object Player!");
        }

        playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth script is missing on the object Player!");
        }
    }

    void Update()
    {
        if (!isTeleporting)
        {
            ProcessInputs();
        }

        if (IsWater(rb.position))
        {
            Debug.Log("Player in water!");
            if (!playerHealth.Sinking())
            {
                MoveToSpawnPoint();
            }
        }
    }

    void FixedUpdate()
    {
        Move();
    }

    void ProcessInputs()
    {
        moveDirection = Vector2.zero;
        int activePiece = switchPlayer.GetCurrentPieceIndex();

        switch (activePiece)
        {
            case 0: // Pawn
                moveSpeed = 3f;
                ProcessPawnInputs();
                break;
            case 1: // Bishop
                moveSpeed = 12f;
                ProcessBishopInputs();
                break;
            case 2: // Knight
                moveSpeed = 4f;
                ProcessKnightInputs();
                break;
            case 3: // Rook
                moveSpeed = 4f;
                ProcessRookInputs();
                break;
            case 4: // Queen
                moveSpeed = 9f;
                ProcessQueenInputs();
                break;
            default:
                moveSpeed = defaultMoveSpeed;
                ProcessPawnInputs();
                break;
        }
    }

    void ProcessPawnInputs()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Restrict to cardinal directions
        if (Mathf.Abs(moveX) > Mathf.Abs(moveY))
        {
            moveDirection = new Vector2(moveX, 0).normalized;
        }
        else
        {
            moveDirection = new Vector2(0, moveY).normalized;
        }
    }

    void ProcessBishopInputs()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Restrict to diagonal movements
        if (Mathf.Abs(moveX) == Mathf.Abs(moveY))
        {
            moveDirection = new Vector2(moveX, moveY).normalized;
        }
    }

    void ProcessKnightInputs()
    {
        // Teleportation logic
        if (Input.GetKeyDown(KeyCode.Z))
        {
            StartCoroutine(Teleport(Vector2.up));
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            StartCoroutine(Teleport(Vector2.down));
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            StartCoroutine(Teleport(Vector2.left));
            // Rotate the knight to face left
            transform.rotation = Quaternion.Euler(0, 0, 0); // Default is facing left
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            StartCoroutine(Teleport(Vector2.right));
            // Rotate the knight to face right
            transform.rotation = Quaternion.Euler(0, 180, 0); // Y axis rotation for mirror effect
        }
    }

    void ProcessRookInputs()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Restrict to cardinal directions
        if (Mathf.Abs(moveX) > Mathf.Abs(moveY))
        {
            moveDirection = new Vector2(moveX, 0).normalized;
        }
        else
        {
            moveDirection = new Vector2(0, moveY).normalized;
        }
    }

    void ProcessQueenInputs()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveDirection = new Vector2(moveX, moveY).normalized;
    }

    bool IsWater(Vector2 position)
    {
        Vector3Int cellPosition = waterTilemap.WorldToCell(position);
        TileBase tile = waterTilemap.GetTile(cellPosition);
        return tile != null;
    }

    IEnumerator Teleport(Vector2 direction)
    {
        Vector2 targetPosition = rb.position + direction * moveSpeed;

        if (!IsWater(targetPosition))
        {
            isTeleporting = true;
            rb.position = targetPosition;
            yield return new WaitForSeconds(teleportCooldown);
            isTeleporting = false;
        }
        else
        {
            Debug.Log("Cannot teleport to water!");
        }
    }

    void Move()
    {
        Vector2 targetPosition = rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime;

        if (!IsWater(targetPosition))
        {
            rb.velocity = moveDirection * moveSpeed;
        }
        else
        {
            rb.velocity = Vector2.zero;
            Debug.Log("Cannot move to water!");
        }
    }

    void MoveToSpawnPoint()
    {
        if (spawnPoint != null)
        {
            rb.position = spawnPoint.position;
        }
        else
        {
            Debug.LogError("Spawn point not set!");
        }
    }

    void FindWaterTilemap()
    {
        GameObject waterObject = GameObject.FindGameObjectWithTag("Water");
        if (waterObject != null)
        {
            waterTilemap = waterObject.GetComponent<Tilemap>();
            if (waterTilemap == null)
            {
                Debug.LogError("Tilemap component missing on the object with tag 'Water'");
            }
        }
        else
        {
            Debug.LogError("No GameObject found with tag 'Water'");
        }
    }

    void FindSpawnPoint()
    {
        GameObject spawnObject = GameObject.Find("Spawn");
        if (spawnObject != null)
        {
            spawnPoint = spawnObject.transform;
        }
        else
        {
            Debug.LogError("No GameObject found with the name 'Spawn'");
        }
    }
    public SwitchPlayer GetSwitchPlayer() { return switchPlayer; }
    public PlayerHealth GetPlayerHealth() { return playerHealth; }
}
