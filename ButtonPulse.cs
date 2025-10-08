using UnityEngine;

public class ButtonPulse : MonoBehaviour
{
    public float speed = 2f;
    public float scaleAmount = 0.05f;
    internal bool interactable;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float scale = Mathf.Sin(Time.time * speed) * scaleAmount + 1;
        transform.localScale = originalScale * scale;
    }
}
