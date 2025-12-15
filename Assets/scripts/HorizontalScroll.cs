using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HorizontalScroll : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RectTransform content;
    public float scrollSpeed = 10f;

    private float targetPosition = 0f;
    private bool isDragging = false;

    void Update()
    {
        if (!isDragging)
        {
            // Smoothly move to the target position
            float newPosition = Mathf.Lerp(scrollRect.horizontalNormalizedPosition, targetPosition, Time.deltaTime * scrollSpeed);
            scrollRect.horizontalNormalizedPosition = newPosition;
        }
    }

    public void OnBeginDrag()
    {
        isDragging = true;
    }

    public void OnEndDrag()
    {
        isDragging = false;

        // Snap to nearest button
        float totalWidth = content.rect.width - scrollRect.GetComponent<RectTransform>().rect.width;
        float currentPosition = scrollRect.horizontalNormalizedPosition * totalWidth;
        float buttonWidth = totalWidth / (content.childCount - 1);

        targetPosition = Mathf.Round(currentPosition / buttonWidth) / (content.childCount - 1);
    }

    // Function for Button Click to Load Scene
    public void OnButtonClicked(string sceneName)
    {
        // Load the scene with the given name
        SceneManager.LoadScene(sceneName);
    }
}
