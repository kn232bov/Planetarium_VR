using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkyController : MonoBehaviour
{
    [System.Serializable]
    public class SkyEntry { public string name; public Material skybox; }

    public SkyEntry[] skies;
    [Tooltip("Вимикаються повністю: стіни, стеля, експонати")]
    public GameObject[] hideInSky;
    [Tooltip("Ховається лише картинка, колайдер лишається (наприклад, підлога)")]
    public Renderer[] hideVisualOnly;
    public ScreenFader fader;
    public GameObject buttonPrefab;
    public Transform buttonsParent;
    public Transform xrOrigin;

    Material roomSkybox;
    Vector3 startPos;
    Quaternion startRot;
    bool inSky, busy;

    void Start()
    {
        roomSkybox = RenderSettings.skybox;
        if (xrOrigin != null) { startPos = xrOrigin.position; startRot = xrOrigin.rotation; }

        foreach (Transform child in buttonsParent) Destroy(child.gameObject);
        for (int i = 0; i < skies.Length; i++)
        {
            int index = i;
            var go = Instantiate(buttonPrefab, buttonsParent);
            go.name = "Sky_" + skies[i].name;
            go.GetComponentInChildren<TMP_Text>().text = skies[i].name;
            go.GetComponent<Button>().onClick.AddListener(() => ShowSky(index));
        }
    }

    void Update()
    {
        // захист: якщо гравець зійшов з підлоги й падає, повертаємо на старт
        if (xrOrigin != null && xrOrigin.position.y < -3f) Respawn();
    }

    void Respawn()
    {
        var cc = xrOrigin.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        xrOrigin.SetPositionAndRotation(startPos, startRot);
        if (cc != null) cc.enabled = true;
    }

    public void ShowSky(int index)
    {
        if (busy || index < 0 || index >= skies.Length) return;
        StartCoroutine(SkyRoutine(skies[index].skybox));
    }

    public void BackToRoom()
    {
        if (busy || !inSky) return;
        StartCoroutine(RoomRoutine());
    }

    IEnumerator SkyRoutine(Material sky)
    {
        busy = true;
        yield return StartCoroutine(FadeTo(1f, 0.3f));
        if (!inSky) { SetRoomVisible(false); inSky = true; }
        RenderSettings.skybox = sky;
        DynamicGI.UpdateEnvironment();
        yield return StartCoroutine(FadeTo(0f, 0.5f));
        busy = false;
    }

    IEnumerator RoomRoutine()
    {
        busy = true;
        yield return StartCoroutine(FadeTo(1f, 0.3f));
        SetRoomVisible(true);
        inSky = false;
        RenderSettings.skybox = roomSkybox;
        DynamicGI.UpdateEnvironment();
        yield return StartCoroutine(FadeTo(0f, 0.5f));
        busy = false;
    }

    void SetRoomVisible(bool visible)
    {
        foreach (var go in hideInSky) if (go != null) go.SetActive(visible);
        foreach (var r in hideVisualOnly) if (r != null) r.enabled = visible;
    }

    IEnumerator FadeTo(float to, float duration)
    {
        if (fader != null) yield return StartCoroutine(fader.Fade(to, duration));
    }
}