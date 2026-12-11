using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    public PlayerController player;
    public PushBox box;
    public PressurePlate plate;
    public SlidingDoor door1;
    public SlidingDoor door2;
    public KeyPickup key;
    public Vector3 room2Spawn = new Vector3(7.7f, 1f, 0f);

    Vector3 startPos;
    float timer;
    bool started, won, hasKey;
    int outs;
    GUIStyle label, centered;

    void Awake() { I = this; }

    void Start()
    {
        if (player != null) startPos = player.transform.position;
    }

    void Update()
    {
        if (InputHelper.RestartPressed()) { RestartGame(); return; }
        if (!started && player != null && player.IsMoving()) started = true;
        if (started && !won) timer += Time.deltaTime;
    }

    int Room
    {
        get
        {
            float x = player.transform.position.x;
            return x < 6f ? 1 : (x < 18f ? 2 : 3);
        }
    }

    public void GotKey()
    {
        hasKey = true;
        if (door2 != null) door2.Open();
    }

    public void PlayerOut()
    {
        if (won) return;
        outs++;
        // Level restarts: back to the start of Room 2 with the key and door reset.
        player.Teleport(room2Spawn);
        hasKey = false;
        if (key != null) key.ResetKey();
        if (door2 != null) door2.Close();
    }

    public void Win() { won = true; }

    public void RestartGame()
    {
        timer = 0f; outs = 0; started = false; won = false; hasKey = false;
        player.Teleport(startPos);
        if (box != null) box.ResetBox();
        if (plate != null) plate.ResetState();
        if (door1 != null) door1.Close();
        if (door2 != null) door2.Close();
        if (key != null) key.ResetKey();
    }

    void OnGUI()
    {
        int fs = Mathf.Max(14, Screen.height / 30);
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label);
            label.fontStyle = FontStyle.Bold;
            label.normal.textColor = Color.white;
            centered = new GUIStyle(label);
            centered.alignment = TextAnchor.MiddleCenter;
        }
        label.fontSize = fs;
        centered.fontSize = fs * 3;

        string keyText = hasKey ? "Yes" : "No";
        string line1 = "Room " + Room + "/3     Time: " + timer.ToString("0.0") + "s";
        string line2 = "Out: " + outs + "     Key: " + keyText;

        GUI.Box(new Rect(10, 10, fs * 16f, fs * 3.2f), GUIContent.none);
        GUI.Label(new Rect(20, 14, fs * 16f, fs * 1.5f), line1, label);
        GUI.Label(new Rect(20, 14 + fs * 1.5f, fs * 16f, fs * 1.5f), line2, label);
        GUI.Label(new Rect(10, Screen.height - fs * 1.8f, Screen.width, fs * 1.6f),
                  "WASD / Arrow Keys = Move     R = Restart", label);

        if (won)
        {
            GUI.Box(new Rect(0, 0, Screen.width, Screen.height), GUIContent.none);
            GUI.Label(new Rect(0, Screen.height * 0.3f, Screen.width, fs * 4f), "YOU WIN!", centered);
            label.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, Screen.height * 0.3f + fs * 4f, Screen.width, fs * 2f),
                      "Time: " + timer.ToString("0.0") + "s   |   Out: " + outs + "   |   Press R to play again", label);
            label.alignment = TextAnchor.UpperLeft;
        }
    }
}
