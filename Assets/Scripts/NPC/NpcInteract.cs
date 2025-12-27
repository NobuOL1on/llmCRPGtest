using UnityEngine;

public class NpcInteract : MonoBehaviour
{
    public string npcName = "Unknown Resident";
    public string promptText = "Press E to talk";

    [HideInInspector] public bool playerInRange = false;

    // 给 Player 调用
    public void Talk()
    {
        Debug.Log($"Talk to {npcName}");
        // 以后你在这里接对话系统/弹窗/Timeline 都行
    }

    // 先用 OnGUI 简单做提示（以后可换 TMP/UI）
    private void OnGUI()
    {
        if (!playerInRange) return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24;

        GUI.Label(new Rect(200, 70, 1400, 70),
            $"{promptText}  ({npcName})",
            style);
    }
}
