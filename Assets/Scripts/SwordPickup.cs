using System.Collections;
using UnityEngine;

public class SwordPickup : MonoBehaviour
{
    public GameObject[] enableOnPickup, disableOnPickup;
    public Rigidbody[] drift;
    public Transform checkpoint;
    public float shakeSeconds = 2.5f, shakeDistance = 0.35f, shakeAngle = 4f, floatSeconds = 4f;

    void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponent<FirstPersonController>();
        if (player == null) return;
        player.canFlip = true;
        if (checkpoint != null) player.SetCheckpoint(checkpoint);
        foreach (var g in enableOnPickup) g.SetActive(true);
        foreach (var g in disableOnPickup) g.SetActive(false);
        player.StartCoroutine(Shake(player.cam));
        player.StartCoroutine(ZeroGravity(player));
        gameObject.SetActive(false);
    }

    IEnumerator ZeroGravity(FirstPersonController player)
    {
        Physics.gravity = Vector3.zero;
        foreach (var rb in drift)
        {
            rb.linearVelocity = Random.insideUnitSphere * 0.5f;
            rb.angularVelocity = Random.insideUnitSphere;
        }
        yield return new WaitForSeconds(floatSeconds);
        player.ResetGravity();
    }

    IEnumerator Shake(Transform cam)
    {
        var rest = cam.localPosition;
        for (float t = 0f; t < shakeSeconds; t += Time.deltaTime)
        {
            var k = Mathf.Pow(1f - t / shakeSeconds, 2f);
            cam.localPosition = rest + Random.insideUnitSphere * shakeDistance * k;
            cam.localRotation *= Quaternion.Euler(Random.insideUnitSphere * shakeAngle * k);
            yield return null;
        }
        cam.localPosition = rest;
    }
}
