using Map;
using UnityEngine;
using TMPro;

public class CombatRoomSetup : MonoBehaviour
{
    public TMP_Text combatTypeText;

    void Start()
    {
        switch (RunManager.Instance.CurrentNode.nodeType)
        {
            case Map.NodeType.WalkaZwykla:
                combatTypeText.text = "Typ combatu: Walka zwykla";
                break;

            case Map.NodeType.Elita:
                combatTypeText.text = "Typ combatu: Elita";
                break;

            case Map.NodeType.Boss:
                combatTypeText.text = "Typ combatu: Boss";
                break;
        }
    }
}
