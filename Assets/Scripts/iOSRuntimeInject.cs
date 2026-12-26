using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class iOSRuntimeInject : MonoBehaviour
{
    public static Vector2 VirtualStick = Vector2.zero;
    public static bool JumpHeld, BoostHeld, StompPressed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (FindObjectOfType<iOSRuntimeInject>() != null) return;
        var go = new GameObject("iOS_Bumper_Bridge");
        DontDestroyOnLoad(go);
        go.AddComponent<iOSRuntimeInject>();
    }

    void Start()
    {
        string modPath = Path.Combine(Application.persistentDataPath, "Mods");
        if (!Directory.Exists(modPath)) Directory.CreateDirectory(modPath);

        foreach (string bundleFile in Directory.GetFiles(modPath, "*.bundle"))
            AssetBundle.LoadFromFile(bundleFile);

        if (FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
            DontDestroyOnLoad(es);
        }

        BuildTouchControls();
    }

    void BuildTouchControls()
    {
        if (Input.GetJoystickNames().Length > 0) return;

        var canvasGO = new GameObject("iOSTouchCanvas");
        canvasGO.transform.SetParent(transform);
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        CreatePad(canvasGO.transform, "Up",    new Vector2(220, 320), () => VirtualStick.y = 1f,  () => VirtualStick.y = 0f);
        CreatePad(canvasGO.transform, "Down",  new Vector2(220, 120), () => VirtualStick.y = -1f, () => VirtualStick.y = 0f);
        CreatePad(canvasGO.transform, "Left",  new Vector2(120, 220), () => VirtualStick.x = -1f, () => VirtualStick.x = 0f);
        CreatePad(canvasGO.transform, "Right", new Vector2(320, 220), () => VirtualStick.x = 1f,  () => VirtualStick.x = 0f);

        CreateAction(canvasGO.transform, "JUMP",  new Vector2(-180, 160), new Color(0.2f, 0.8f, 0.2f, 0.45f), v => JumpHeld = v);
        CreateAction(canvasGO.transform, "BOOST", new Vector2(-340, 220), new Color(0.2f, 0.6f, 1f, 0.45f),   v => BoostHeld = v);
        CreateAction(canvasGO.transform, "STOMP", new Vector2(-180, 320), new Color(1f, 0.3f, 0.3f, 0.45f),   v => StompPressed = v);
    }

    void CreatePad(Transform parent, string name, Vector2 pos, System.Action onDown, System.Action onUp)
    {
        var go = CreateBaseButton(parent, name, pos, new Vector2(0, 0), new Vector2(95, 95), new Color(1, 1, 1, 0.25f));
        var trigger = go.AddComponent<EventTrigger>();
        AddTrigger(trigger, EventTriggerType.PointerDown, _ => onDown());
        AddTrigger(trigger, EventTriggerType.PointerUp,   _ => onUp());
    }

    void CreateAction(Transform parent, string label, Vector2 pos, Color col, System.Action<bool> setter)
    {
        var go = CreateBaseButton(parent, label, pos, new Vector2(1, 0), new Vector2(130, 130), col);
        var trigger = go.AddComponent<EventTrigger>();
        AddTrigger(trigger, EventTriggerType.PointerDown, _ => setter(true));
        AddTrigger(trigger, EventTriggerType.PointerUp,   _ => setter(false));
    }

    GameObject CreateBaseButton(Transform parent, string name, Vector2 pos, Vector2 anchor, Vector2 size, Color col)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = pos;
        go.AddComponent<Image>().color = col;
        return go;
    }

    void AddTrigger(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> call)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(call);
        trigger.triggers.Add(entry);
    }
}
