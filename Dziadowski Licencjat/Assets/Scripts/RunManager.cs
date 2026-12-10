using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public Map.Node CurrentNode { get; private set; }
    public int CurrentFloor { get; private set; } = -1;
    public Map.Map CurrentMap { get; set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void EnterNode(Map.Node node)
    {
        CurrentNode = node;
        CurrentFloor = node.point.y;
        Debug.Log($"wejście do pokoju: {node.nodeType}");

        switch (node.nodeType)
        {
            case Map.NodeType.WalkaZwykla:
            case Map.NodeType.Elita:
            case Map.NodeType.Boss:
                SceneManager.LoadScene("Combat_Scene");
                break;

            case Map.NodeType.Wiedzma:
                SceneManager.LoadScene("Sklep_Scene");
                break;

            case Map.NodeType.Zerca:
                SceneManager.LoadScene("Zerca_Scene");
                break;

            case Map.NodeType.Event:
                SceneManager.LoadScene("Event_Scene");
                break; 
        }
    }
    public void ResetRun()
    {
        CurrentNode = null;
        CurrentFloor = -1;
        CurrentMap = null;
        Debug.Log("mapa została zresetowana.");
    }
}