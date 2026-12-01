using System.Collections;
using JetBrains.Annotations;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.UI;

public class FlyingObjectControllerScript : MonoBehaviour
{
    [HideInInspector]
    public float speed = 1f;
    public float fadeDuration = 1.5f;
    public float waveAmplitude = 25f;
    public float waveFrequency = 1f;
    private GameObjectsScript gameObjectsScript;
    private ScreenBoundariesScript screenBoundariesScript;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private bool isFadingout = false;
    private bool isExploding = false;
    private Image image;
    private Color originalColor;
    private WinScript winScript;


    void Start()
    {
        winScript = Object.FindFirstObjectByType<WinScript>();

        canvasGroup = GetComponent<CanvasGroup>();
        if(canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        rectTransform = GetComponent<RectTransform>();

        image = GetComponent<Image>();
        if (image == null)
            originalColor = image.color;

        gameObjectsScript = Object.FindFirstObjectByType<GameObjectsScript>();
        screenBoundariesScript = Object.FindFirstObjectByType<ScreenBoundariesScript>();
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    private void Update()
    {
        float waveOffset = Mathf.Sin(Time.time * waveFrequency) * waveAmplitude;
        rectTransform.anchoredPosition += new Vector2(-speed * Time.deltaTime, waveOffset * Time.deltaTime);

        if (speed > 0 && transform.position.x < (screenBoundariesScript.minX + 80) && !isFadingout)
        {
            StartCoroutine(FadeOutAndDestroy());
            isFadingout = true;
        }

        if (speed < 0 && transform.position.x > (screenBoundariesScript.maxX - 80) && !isFadingout)
        {
            StartCoroutine(FadeOutAndDestroy());
            isFadingout = true;
        }

        if (CompareTag("Bomb") && !isExploding && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition, Camera.main))
        {
            Debug.Log("Cursor collided with bomb");
            TriggerExplosion();
        }

        if (GameObjectsScript.isDragging && !isFadingout && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition, Camera.main))
        {
            Debug.Log("The cursor collided while dragging an object");
            if (GameObjectsScript.lastDragged != null)
            {
                GameObject car = GameObjectsScript.lastDragged;

                StartCoroutine(ShrinkAndDestroy(car, 0.5f));
                GameObjectsScript.lastDragged = null;
                GameObjectsScript.isDragging = false;

                if (winScript != null)
                    winScript.LoseHeart(car);   // takes a heart
            }

            if (CompareTag("Bomb"))
                StartAndDestroy(Color.red);

            else
                StartAndDestroy(Color.cyan);
        }
    }

    IEnumerator ShrinkAndDestroy(GameObject obj, float duration)
    {
        Vector3 originalScale = obj.transform.localScale;
        Quaternion originalRotation = obj.transform.rotation;
        float time = 0f;

        while(time < duration)
        {
            time += Time.deltaTime;
            obj.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, time / duration);
            float angle = Mathf.Lerp(0f, 360f, time / duration);
            obj.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }
        Destroy(obj);
    }


    public void TriggerExplosion()
    {
        isExploding = true;

        if(gameObjectsScript.carSoundSource != null && gameObjectsScript.sounds != null)
        {
            gameObjectsScript.carSoundSource.PlayOneShot(gameObjectsScript.sounds[14], 5f);
        }

        if(TryGetComponent<Animator>(out Animator animator))
        {
            animator.SetBool("explode", true);
        }

        if(image != null)
        {
            image.color = Color.red;
            StartCoroutine(RecoverColor(0.4f));
        }

        StartCoroutine(Vibrate());
        StartCoroutine(WaitBeforeExplode());
    }

    IEnumerator RecoverColor(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (image != null)
            image.color = originalColor;
    }

    IEnumerator Vibrate()
    {
        Vector2 originalPos = rectTransform.anchoredPosition;
        float duration = 0.4f;
        float elapsed = 0f;
        float intensity = 5f;

        while(elapsed < duration)
        {
            rectTransform.anchoredPosition = originalPos + Random.insideUnitCircle * intensity;
            elapsed += Time.deltaTime;
            yield return null;
        }
        rectTransform.anchoredPosition = originalPos;
    }

    IEnumerator WaitBeforeExplode()
    {
        float radius = 0f; // f - float
        if(TryGetComponent<CircleCollider2D>(out CircleCollider2D circle))
        {
            radius = circle.radius * transform.localScale.x;
        }

        ExplodeAndDestroyNearbyObjects(radius);

        // eksplode tos, kuri ielido radiusaa spradziena laikaa
        yield return new WaitForSeconds(.5f);
        ExplodeAndDestroyNearbyObjects(radius);
        Destroy(gameObject);
    }

    void ExplodeAndDestroyNearbyObjects(float radius)
    {
        Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D item in hit)
        {
            if(item != null && item.gameObject != gameObject)
            {
                FlyingObjectControllerScript flyingObject = item.GetComponent<FlyingObjectControllerScript>();
                if(flyingObject != null && !flyingObject.isExploding)
                {
                    flyingObject.StartAndDestroy(Color.cyan);
                }
            }
        }
    }

    public void StartAndDestroy(Color color)
    {
        if (!isFadingout)
        {
            StartCoroutine(FadeOutAndDestroy());
            isFadingout = true;

            if(image != null)
            {
                image.color = color;
                StartCoroutine(RecoverColor(.5f));
            }

            StartCoroutine(Vibrate());
            if(gameObjectsScript.carSoundSource != null && gameObjectsScript.sounds != null)
            {
                gameObjectsScript.carSoundSource.PlayOneShot(gameObjectsScript.sounds[13]);
            }
        }
    }

    IEnumerator FadeOutAndDestroy()
    {
        float time = 0f;
        float startAlpha = canvasGroup.alpha;

        while(time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, time / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        Destroy(gameObject);
    }
}
