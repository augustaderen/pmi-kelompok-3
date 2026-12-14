using System.Collections;
using UnityEngine;

namespace TangkapBuah
{
public class BasketController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float edgePadding = 0.85f;

    [Header("Feedback")]
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private float bounceScale = 1.15f;
    [SerializeField] private float bounceDuration = 0.12f;

    private Vector3 originalScale;
    private Coroutine bounceCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        float moveInput = Input.GetAxisRaw("Horizontal");
        Vector3 pos = transform.position;

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            pos.x += moveInput * moveSpeed * Time.deltaTime;
        }
        else if (Input.GetMouseButton(0) && Camera.main != null)
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            pos.x = Mathf.MoveTowards(pos.x, mouseWorld.x, moveSpeed * 1.5f * Time.deltaTime);
        }

        if (Camera.main != null)
        {
            float minX = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x + edgePadding;
            float maxX = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x - edgePadding;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
        }

        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        if (other.CompareTag("BuahSegar"))
        {
            GameManager.Instance.AddScore(10);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCatch();
            TriggerBounce();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("BuahBusuk"))
        {
            GameManager.Instance.LoseLife();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayRotten();
            if (cameraShake != null) cameraShake.Shake();
            Destroy(other.gameObject);
        }
    }

    private void TriggerBounce()
    {
        if (bounceCoroutine != null)
        {
            StopCoroutine(bounceCoroutine);
            transform.localScale = originalScale;
        }
        bounceCoroutine = StartCoroutine(BounceRoutine());
    }

    private IEnumerator BounceRoutine()
    {
        transform.localScale = originalScale * bounceScale;
        yield return new WaitForSeconds(bounceDuration);
        transform.localScale = originalScale;
        bounceCoroutine = null;
    }
}


}

