using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider pointsBar;
    [SerializeField] private TMP_Text pointsText;

    [Header("Follow Target")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 screenOffset = new Vector3(0f, 70f, 0f);

    private RectTransform rectTransform;
    private Camera mainCamera;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        mainCamera = Camera.main;

        pointsBar.minValue = 0f;
        pointsBar.maxValue = 60f;
        pointsBar.value = 60f;
    }

    private void LateUpdate()
    {
        if (player == null || mainCamera == null)
            return;

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(player.position);

        rectTransform.position =
            screenPosition + screenOffset;
    }

    public void SetPoints(float points, float maxPoints)
    {
        pointsBar.maxValue = maxPoints;

        pointsBar.value =
            Mathf.Clamp(points, 0f, maxPoints);

        pointsText.text =
            Mathf.CeilToInt(points).ToString();
    }
}