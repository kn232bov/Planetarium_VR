using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 0.6f;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position, volume);
        });
    }
}