using System.Collections.Generic;
using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    private readonly Dictionary<PieceType, Sprite> pieceSprites = new Dictionary<PieceType, Sprite>();
    private enum PieceType
    {
        I,
        O,
        T,
        S,
        Z,
        J,
        L
    }

    private readonly List<PieceType> bag = new List<PieceType>();
    private readonly Dictionary<PieceType, ShapeManager> templates = new Dictionary<PieceType, ShapeManager>();

    private void Awake()
    {
        CreateTemplates();
    }

    void CreateTemplates()
    {
        templates.Clear();
        pieceSprites.Clear();

        CreateTemplate(PieceType.I, new[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(1f, 0f, 0f),
            new Vector3(2f, 0f, 0f),
            new Vector3(3f, 0f, 0f)
        }, Color.cyan);

        CreateTemplate(PieceType.O, new[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(1f, 0f, 0f),
            new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 0f)
        }, Color.yellow);

        CreateTemplate(PieceType.T, new[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(1f, 0f, 0f),
            new Vector3(2f, 0f, 0f),
            new Vector3(1f, 1f, 0f)
        }, Color.magenta);

        CreateTemplate(PieceType.S, new[]
        {
            new Vector3(1f, 0f, 0f),
            new Vector3(2f, 0f, 0f),
            new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 0f)
        }, Color.green);

        CreateTemplate(PieceType.Z, new[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(1f, 0f, 0f),
            new Vector3(1f, 1f, 0f),
            new Vector3(2f, 1f, 0f)
        }, Color.red);

        CreateTemplate(PieceType.J, new[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 0f),
            new Vector3(2f, 1f, 0f)
        }, Color.blue);

        CreateTemplate(PieceType.L, new[]
        {
            new Vector3(2f, 0f, 0f),
            new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 0f),
            new Vector3(2f, 1f, 0f)
        }, new Color(1f, 0.5f, 0f, 1f));
    }

    void CreateTemplate(PieceType type, Vector3[] offsets, Color color)
    {
        GameObject root = new GameObject(type.ToString() + "_Template");
        root.transform.SetParent(transform, false);
        root.SetActive(false);

        ShapeManager shape = root.AddComponent<ShapeManager>();
        shape.enabled = false;

        foreach (Vector3 offset in offsets)
        {
            GameObject block = new GameObject("Block");
            block.transform.SetParent(root.transform, false);
            block.transform.localPosition = offset;
            block.transform.localScale = Vector3.one * 1f;

            SpriteRenderer sr = block.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSpriteForType(type);
            sr.color = color;
            sr.sortingOrder = 30;
            sr.maskInteraction = SpriteMaskInteraction.None;
            sr.drawMode = SpriteDrawMode.Simple;
            sr.transform.localScale = Vector3.one * 0.95f;
        }

        templates[type] = shape;
    }

    Sprite LoadSpriteForType(PieceType type)
    {
        if (pieceSprites.TryGetValue(type, out Sprite sprite) && sprite != null)
        {
            return sprite;
        }

        string path = "Blocks/block_cyan";
        switch (type)
        {
            case PieceType.I:
                path = "Blocks/block_cyan";
                break;
            case PieceType.O:
                path = "Blocks/block_yellow";
                break;
            case PieceType.T:
                path = "Blocks/block_magenta";
                break;
            case PieceType.S:
                path = "Blocks/block_green";
                break;
            case PieceType.Z:
                path = "Blocks/block_red";
                break;
            case PieceType.J:
                path = "Blocks/block_blue";
                break;
            case PieceType.L:
                path = "Blocks/block_orange";
                break;
        }

        sprite = Resources.Load<Sprite>(path);
        if (sprite == null)
        {
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.SetPixels(new[] { new Color(1f, 0f, 0f, 1f), new Color(1f, 0f, 0f, 1f), new Color(1f, 0f, 0f, 1f), new Color(1f, 0f, 0f, 1f) });
            tex.Apply();
            sprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 100f);
        }

        pieceSprites[type] = sprite;
        return sprite;
    }

    void RefillBagIfNeeded()
    {
        if (bag.Count > 0) return;

        for (int i = 0; i < 7; i++)
        {
            bag.Add((PieceType)i);
        }

        for (int i = bag.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            PieceType temp = bag[i];
            bag[i] = bag[j];
            bag[j] = temp;
        }
    }

    public ShapeManager CreateItemsFNC()
    {
        if (templates.Count == 0)
        {
            print("No tetromino templates available");
            return null;
        }

        RefillBagIfNeeded();

        PieceType pieceType = bag[0];
        bag.RemoveAt(0);

        ShapeManager prefab = templates[pieceType];
        GameObject itemObj = Instantiate(prefab.gameObject, transform.position, Quaternion.identity);
        itemObj.SetActive(true);

        ShapeManager item = itemObj.GetComponent<ShapeManager>();
        if (item == null)
        {
            print("Failed to instantiate shape");
            return null;
        }

        item.transform.position = transform.position;
        item.transform.localScale = Vector3.one;
        item.enabled = true;
        item.SourcePrefab = prefab;
        return item;
    }

    public ShapeManager PeekNextPrefab()
    {
        if (templates.Count == 0) return null;

        RefillBagIfNeeded();
        PieceType nextType = bag[0];
        return templates[nextType];
    }
}
