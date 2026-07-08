using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private Transform tilePrefab;

    public int height = 22;
    public int width = 10;

    private Transform[,] grid;

    private void Awake()
    {
        grid = new Transform[width, height];
    }

    private void Start()
    {
        CreateEmptySquaresFNC();
    }

    void CreateEmptySquaresFNC()
    {
        CreateBoardBackground();
        foreach (Transform child in transform)
        {
            if (child.name.StartsWith("bg "))
            {
                Destroy(child.gameObject);
            }
        }

        if (tilePrefab != null)
        {
            for (int h = 0; h < height; h++)
            {
                for (int w = 0; w < width; w++)
                {
                    Transform tile = Instantiate(tilePrefab, new Vector3(w, h, 0), Quaternion.identity);
                    tile.name = "bg " + w + "," + h;
                    tile.SetParent(this.transform, false);
                }
            }
        }
        else
        {
            for (int h = 0; h < height; h++)
            {
                for (int w = 0; w < width; w++)
                {
                    GameObject tileObj = new GameObject("bg " + w + "," + h);
                    tileObj.transform.position = new Vector3(w, h, 0f);
                    tileObj.transform.SetParent(this.transform, false);

                    SpriteRenderer sr = tileObj.AddComponent<SpriteRenderer>();
                    sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
                    sr.color = new Color(0.08f, 0.10f, 0.15f, 0.35f);
                    sr.sortingOrder = -10;
                    sr.drawMode = SpriteDrawMode.Simple;
                    sr.transform.localScale = Vector3.one * 1.02f;
                }
            }
        }
    }

    void CreateBoardBackground()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "BoardBackground")
            {
                Destroy(child.gameObject);
                break;
            }
        }

        GameObject background = new GameObject("BoardBackground");
        background.transform.SetParent(transform, false);
        background.transform.localPosition = new Vector3(width / 2f - 0.5f, height / 2f - 0.5f, 0f);

        SpriteRenderer sr = background.AddComponent<SpriteRenderer>();
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.SetPixels(new[]
        {
            new Color(0.04f, 0.06f, 0.10f, 0.96f),
            new Color(0.04f, 0.06f, 0.10f, 0.96f),
            new Color(0.07f, 0.09f, 0.14f, 0.96f),
            new Color(0.07f, 0.09f, 0.14f, 0.96f)
        });
        tex.Apply();

        sr.sprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 100f);
        sr.sortingOrder = -20;
        sr.transform.localScale = new Vector3(width * 1.04f, height * 1.04f, 1f);
    }

    public bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public bool IsCellFree(int x, int y)
    {
        if (y >= height) return true;
        return grid[x, y] == null;
    }

    public bool IsValidPosition(ShapeManager shape)
    {
        foreach (Transform block in shape.GetBlocks())
        {
            Vector2Int pos = RoundVec2(block.position);

            if (!IsInsideBoard(pos.x, pos.y)) return false;
            if (!IsCellFree(pos.x, pos.y)) return false;
        }
        return true;
    }

    public void AddToGrid(ShapeManager shape)
    {
        foreach (Transform block in shape.GetBlocks())
        {
            Vector2Int pos = RoundVec2(block.position);
            if (pos.y >= 0 && pos.y < height)
            {
                grid[pos.x, pos.y] = block;
            }
        }
    }

    public int ClearFullRows()
    {
        int rowsCleared = 0;

        for (int y = 0; y < height; y++)
        {
            if (IsRowFull(y))
            {
                ClearRow(y);
                ShiftRowsDown(y);
                rowsCleared++;
                y--;
            }
        }

        return rowsCleared;
    }

    bool IsRowFull(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null) return false;
        }
        return true;
    }

    void ClearRow(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] != null)
            {
                Destroy(grid[x, y].gameObject);
                grid[x, y] = null;
            }
        }
    }

    void ShiftRowsDown(int clearedY)
    {
        for (int y = clearedY + 1; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] != null)
                {
                    grid[x, y - 1] = grid[x, y];
                    grid[x, y] = null;
                    grid[x, y - 1].position += Vector3.down;
                }
            }
        }
    }

    public void ResetBoard()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] != null)
                {
                    Destroy(grid[x, y].gameObject);
                    grid[x, y] = null;
                }
            }
        }
    }

    public bool IsGameOver()
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, height - 1] != null) return true;
        }
        return false;
    }

    public static Vector2Int RoundVec2(Vector3 v)
    {
        return new Vector2Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));
    }
}
