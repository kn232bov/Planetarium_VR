using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class RotateByRay : MonoBehaviour
{
    public Transform target;       // RotateRoot
    public float gain = -1.5f;
    public float friction = 2f;
    public float autoSpinSpeed = 15f;
    public bool autoSpin;

    XRSimpleInteractable interactable;
    Transform hand;
    Quaternion lastRot;
    Vector3 axis = Vector3.up;
    float speed;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(a =>
        {
            hand = a.interactorObject.transform;
            lastRot = hand.rotation;
            speed = 0f;
        });
        interactable.selectExited.AddListener(a => hand = null);
    }

    public void ToggleAutoSpin() { autoSpin = !autoSpin; }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        if (hand != null)
        {
            Quaternion cur = hand.rotation;
            Quaternion delta = cur * Quaternion.Inverse(lastRot);
            lastRot = cur;
            delta.ToAngleAxis(out float ang, out Vector3 ax);
            if (ang > 180f) ang -= 360f;
            ang *= gain;
            if (!float.IsNaN(ax.x) && Mathf.Abs(ang) > 0.001f)
            {
                target.rotation = Quaternion.AngleAxis(ang, ax) * target.rotation;
                axis = ax;
                speed = Mathf.Lerp(speed, ang / dt, 0.3f);
            }
        }
        else if (Mathf.Abs(speed) > 0.5f)
        {
            target.rotation = Quaternion.AngleAxis(speed * dt, axis) * target.rotation;
            speed = Mathf.Lerp(speed, 0f, friction * dt);
        }
        else if (autoSpin)
        {
            target.Rotate(Vector3.up, autoSpinSpeed * dt, Space.World);
        }
    }
}