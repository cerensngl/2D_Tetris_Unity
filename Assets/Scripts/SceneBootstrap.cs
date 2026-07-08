using UnityEngine;
using UnityEngine.UI;

public class SceneBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (FindObjectOfType<GameManager>() != null) return;

        GameObject root = new GameObject("TetrisRoot");

        BoardManager board = root.AddComponent<BoardManager>();
        SpawnerManager spawner = root.AddComponent<SpawnerManager>();
        GameManager gameManager = root.AddComponent<GameManager>();

        gameManager.board = board;
        gameManager.spawner = spawner;

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            camObj.transform.position = new Vector3(0f, 0f, -10f);
        }

        if (cam != null)
        {
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.05f, 0.08f, 1f);
        }
    }
}
