using System.Collections;
using UnityEngine;

public class SlideOpen : MonoBehaviour
{
    public Vector3 offset = new Vector3(0f, 4f, 0f);
    public float seconds = 1.5f;

    public void Open() => StartCoroutine(Slide());

    IEnumerator Slide()
    {
        var from = transform.localPosition;
        var to = from + offset;
        for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
        {
            transform.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.localPosition = to;
    }
}
