using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StandController : MonoBehaviour
{
    [System.Serializable]
    public class Entry { public string key; public GameObject prefab; public bool autoFit = true; }

    public Entry[] entries;
    public Transform rotateRoot, scaleRoot;
    public Slider scaleSlider;
    public float minScale = 0.3f, maxScale = 2.5f;
    public float hologramSize = 1f;
    public InfoPanel infoPanel;
    public ImmersiveController immersive;
    public GameObject buttonPrefab;
    public Transform buttonsParent;

    Transform currentHolder;
    bool busy;

    void Start()
    {
        scaleSlider.minValue = minScale;
        scaleSlider.maxValue = maxScale;
        scaleSlider.value = 1f;
        scaleSlider.onValueChanged.AddListener(v => scaleRoot.localScale = Vector3.one * v);

        // прибираємо кнопки, що могли лишитися в сцені
        foreach (Transform child in buttonsParent) Destroy(child.gameObject);

        foreach (var o in DatabaseService.Instance.GetAll())
        {
            var go = Instantiate(buttonPrefab, buttonsParent);
            go.name = "Button_" + o.Key;
            go.GetComponentInChildren<TMP_Text>().text = o.Name;
            string k = o.Key;
            go.GetComponent<Button>().onClick.AddListener(() => Show(k));
        }
    }

    public void Show(string key) { if (!busy) StartCoroutine(ShowRoutine(key)); }
    public void HideCurrent() { if (!busy && currentHolder != null) StartCoroutine(HideRoutine()); }

    IEnumerator HideRoutine()
    {
        busy = true;
        yield return StartCoroutine(currentHolder.GetComponent<ScaleAppear>().Hide());
        Destroy(currentHolder.gameObject);
        currentHolder = null;
        infoPanel.Hide();
        busy = false;
    }

    IEnumerator ShowRoutine(string key)
    {
        busy = true;
        var data = DatabaseService.Instance.Get(key);
        if (data == null) { Debug.LogWarning("Not in database: " + key); busy = false; yield break; }

        if (data.DisplayMode == "Immersive")
        {
            if (immersive != null) immersive.Enter(key);
            busy = false;
            yield break;
        }

        var entry = System.Array.Find(entries, e => e.key == key);
        if (entry == null || entry.prefab == null)
        {
            Debug.LogWarning("No prefab for " + key);
            busy = false;
            yield break;
        }

        if (currentHolder != null)
        {
            yield return StartCoroutine(currentHolder.GetComponent<ScaleAppear>().Hide(0.4f));
            Destroy(currentHolder.gameObject);
            currentHolder = null;
        }

        scaleSlider.SetValueWithoutNotify(1f);
        scaleRoot.localScale = Vector3.one;
        rotateRoot.rotation = Quaternion.identity;

        currentHolder = ModelUtil.SpawnCentered(entry.prefab, scaleRoot, rotateRoot.position,
            hologramSize * data.InitialScale, entry.autoFit, out Vector3 fit);
        var anim = currentHolder.gameObject.AddComponent<ScaleAppear>();
        infoPanel.Show(data);
        yield return StartCoroutine(anim.Play(fit, data.AppearDuration));
        busy = false;
    }
}