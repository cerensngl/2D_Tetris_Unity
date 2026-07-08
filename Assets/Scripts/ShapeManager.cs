using UnityEngine;

public class ShapeManager : MonoBehaviour
{
    [SerializeField] private bool canRotate = true;
    [SerializeField] private float fallInterval = 0.8f;

    [Header("Optional sound effects (leave empty to skip)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lockSound;
    [SerializeField] private AudioClip rotateSound;
    [SerializeField] private AudioClip hardDropSound;

    private BoardManager board;
    private GameManager gameManager;
    private Transform[] blocks;
    private float fallTimer;
    private bool isLocked = false;

    private ShapeManager ghost;

    // The prefab this instance was spawned from — needed so Hold can re-create the same piece type later
    public ShapeManager SourcePrefab { get; set; }

    // Called by GameManager right after this piece is spawned
    public void Init(BoardManager boardRef, GameManager gmRef, float overrideFallInterval = -1f)
    {
        board = boardRef;
        gameManager = gmRef;

        if (overrideFallInterval > 0f)
        {
            fallInterval = overrideFallInterval;
        }

        CacheBlocks();
        ForceBlockVisibility();
        SetupGhost();
    }

    void CacheBlocks()
    {
        int count = transform.childCount;
        blocks = new Transform[count];
        for (int i = 0; i < count; i++)
        {
            blocks[i] = transform.GetChild(i);
        }
    }

    void ForceBlockVisibility()
    {
        foreach (Transform block in blocks)
        {
            if (block == null) continue;
            block.gameObject.SetActive(true);
            SpriteRenderer sr = block.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.enabled = true;
                sr.sortingOrder = 20;
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
            }
        }
    }

    // Every block (child transform) that makes up this tetromino
    public Transform[] GetBlocks()
    {
        if (blocks == null) CacheBlocks();
        return blocks;
    }

    private void Update()
    {
        if (isLocked || board == null) return;
        if (Time.timeScale == 0f) return; // paused

        HandleInput();
        HandleAutoFall();
        UpdateGhostPosition();
    }

    void HandleInput()
    {
        if (GetButtonDown("Left")) LeftMoveFNC();
        if (GetButtonDown("Right")) RightMoveFNC();
        if (GetButtonDown("Down")) DownMoveFNC();
        if (GetButtonDown("Rotate")) RightRotateFNC();
        if (GetButtonDown("Drop")) HardDropFNC();
        if (GetButtonDown("Hold")) gameManager.RequestHold(this);
    }

    bool GetButtonDown(string action)
    {
        switch (action)
        {
            case "Left":
                return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
            case "Right":
                return Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
            case "Down":
                return Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
            case "Rotate":
                return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
            case "Drop":
                return Input.GetKeyDown(KeyCode.Space);
            case "Hold":
                return Input.GetKeyDown(KeyCode.C);
            default:
                return false;
        }
    }

    void HandleAutoFall()
    {
        fallTimer += Time.deltaTime;
        if (fallTimer >= fallInterval)
        {
            fallTimer = 0f;
            if (!TryMove(Vector3.down))
            {
                LockShape();
            }
        }
    }

    // Attempts to move in a direction; reverts and returns false if the new position is invalid
    bool TryMove(Vector3 direction)
    {
        transform.position += direction;

        if (board.IsValidPosition(this))
        {
            return true;
        }

        transform.position -= direction;
        return false;
    }

    // --- Public methods, kept so you can still hook these up to UI buttons for touch controls ---

    public void LeftMoveFNC()
    {
        TryMove(Vector3.left);
    }

    public void RightMoveFNC()
    {
        TryMove(Vector3.right);
    }

    public void DownMoveFNC()
    {
        if (!TryMove(Vector3.down))
        {
            LockShape();
        }
    }

    public void UpMoveFNC()
    {
        TryMove(Vector3.up);
    }

    public void RightRotateFNC()
    {
        if (!canRotate) return;

        transform.Rotate(0, 0, -90);
        if (!board.IsValidPosition(this))
        {
            transform.Rotate(0, 0, 90); // revert if rotation isn't legal
        }
        else
        {
            PlaySound(rotateSound);
        }
    }

    public void LeftRotateFNC()
    {
        if (!canRotate) return;

        transform.Rotate(0, 0, 90);
        if (!board.IsValidPosition(this))
        {
            transform.Rotate(0, 0, -90);
        }
        else
        {
            PlaySound(rotateSound);
        }
    }

    public void HardDropFNC()
    {
        // Snap straight to the ghost's landing spot instead of stepping down one cell at a time
        if (ghost != null)
        {
            transform.position = ghost.transform.position;
        }
        else
        {
            while (TryMove(Vector3.down)) { }
        }

        PlaySound(hardDropSound);
        LockShape();
    }

    void LockShape()
    {
        if (isLocked) return;
        isLocked = true;

        DestroyGhost();

        board.AddToGrid(this);
        int rowsCleared = board.ClearFullRows();

        PlaySound(lockSound);
        gameManager.OnShapeLocked(rowsCleared);
    }

    // --- Ghost (shadow) piece: a translucent preview of where the piece will land ---

    void SetupGhost()
    {
        GameObject ghostObj = Instantiate(gameObject, transform.position, transform.rotation);
        ghost = ghostObj.GetComponent<ShapeManager>();
        if (ghost == null) return;

        ghost.enabled = false; // don't let the ghost run its own Update/input
        ghost.board = board;
        ghost.gameManager = gameManager;

        foreach (Transform child in ghostObj.transform)
        {
            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 0.25f;
                sr.color = c;
            }
        }
    }

    void UpdateGhostPosition()
    {
        if (ghost == null) return;

        ghost.transform.position = transform.position;
        ghost.transform.rotation = transform.rotation;

        while (board.IsValidPosition(ghost))
        {
            ghost.transform.position += Vector3.down;
        }
        ghost.transform.position -= Vector3.down;
    }

    public void DestroyGhost()
    {
        if (ghost != null)
        {
            Destroy(ghost.gameObject);
            ghost = null;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (gameManager != null)
        {
            gameManager.PlaySoundEffect(clip);
            return;
        }

        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
