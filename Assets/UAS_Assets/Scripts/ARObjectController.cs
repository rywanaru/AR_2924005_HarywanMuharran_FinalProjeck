
using System.Collections;
using UnityEngine;
using TMPro;

public class ARObjectController : MonoBehaviour
{
    [Header("Target Motherboard")]
    [SerializeField]
    private Transform target;

    [Header("Rotation Settings")]
    [SerializeField]
    private float rotationSpeed = 45f;

    [Header("Scale Settings")]
    [SerializeField]
    private float scaleMultiplier = 1.1f;

    [Header("Visual Feedback")]
    [SerializeField]
    private TMP_Text feedbackText;

    [SerializeField]
    private float feedbackDuration = 1.5f;

    [Header("Audio Feedback")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip buttonSound;

    [SerializeField, Range(0f, 1f)]
    private float audioVolume = 0.7f;

    private Coroutine feedbackCoroutine;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        Debug.Log("Target Motherboard terhubung!");
    }

    private void PlayButtonSound()
    {
        if (audioSource != null && buttonSound != null)
        {
            audioSource.PlayOneShot(
                buttonSound,
                audioVolume
            );
        }
    }

    private void ShowFeedback(string message)
    {
        if (feedbackText == null)
            return;

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(
            DisplayFeedback(message)
        );
    }

    private IEnumerator DisplayFeedback(string message)
    {
        feedbackText.text = message;
        feedbackText.gameObject.SetActive(true);

        yield return new WaitForSeconds(feedbackDuration);

        feedbackText.text = "";
        feedbackCoroutine = null;
    }

    public void RotateLeft()
    {
        if (target == null) return;

        target.Rotate(Vector3.up, -rotationSpeed, Space.Self);

        PlayButtonSound();
        ShowFeedback("Motherboard diputar ke kiri!");
    }

    public void RotateRight()
    {
        if (target == null) return;

        target.Rotate(Vector3.up, rotationSpeed, Space.Self);

        PlayButtonSound();
        ShowFeedback("Motherboard diputar ke kanan!");
    }

    public void ScaleUp()
    {
        if (target == null) return;

        target.localScale *= scaleMultiplier;

        PlayButtonSound();
        ShowFeedback("Ukuran Motherboard diperbesar!");
    }

    public void ScaleDown()
    {
        if (target == null) return;

        target.localScale /= scaleMultiplier;

        PlayButtonSound();
        ShowFeedback("Ukuran Motherboard diperkecil!");
    }
}
