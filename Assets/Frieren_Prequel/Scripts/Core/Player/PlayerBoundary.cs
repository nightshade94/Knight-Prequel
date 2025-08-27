using UnityEngine;

public class PlayerBoundary : MonoBehaviour
{
    private Camera mainCamera;
    private Vector2 playerExtents; // Kích thước một nửa của nhân vật (half-width, half-height)

    private float minX, maxX, minY, maxY;

    void Start()
    {
        mainCamera = Camera.main;

        // Lấy kích thước của nhân vật
        // Ưu tiên SpriteRenderer, nếu không có thì thử Collider2D
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            playerExtents = spriteRenderer.bounds.extents;
        }
        else
        {
            Collider2D collider2D = GetComponent<Collider2D>();
            if (collider2D != null)
            {
                playerExtents = collider2D.bounds.extents;
            }
            else
            {
                Debug.LogWarning("PlayerBoundary: Không tìm thấy SpriteRenderer hoặc Collider2D trên nhân vật. Giới hạn có thể không chính xác.");
                playerExtents = Vector2.zero; // Mặc định không có kích thước
            }
        }
    }

    void LateUpdate()
    {
        if (mainCamera == null)
        {
            Debug.LogError("PlayerBoundary: Main Camera không được tìm thấy!");
            return;
        }

        // Tính toán ranh giới của camera trong không gian thế giới
        float camOrthographicHeight = mainCamera.orthographicSize;
        float camOrthographicWidth = camOrthographicHeight * mainCamera.aspect;

        // Tọa độ các cạnh của camera
        float cameraLeftEdge = mainCamera.transform.position.x - camOrthographicWidth;
        float cameraRightEdge = mainCamera.transform.position.x + camOrthographicWidth;
        float cameraBottomEdge = mainCamera.transform.position.y - camOrthographicHeight;
        float cameraTopEdge = mainCamera.transform.position.y + camOrthographicHeight;

        // Tính toán giới hạn cho vị trí TÂM của nhân vật
        minX = cameraLeftEdge + playerExtents.x;
        maxX = cameraRightEdge - playerExtents.x;
        minY = cameraBottomEdge + playerExtents.y;
        maxY = cameraTopEdge - playerExtents.y;

        // Lấy vị trí hiện tại của nhân vật
        Vector3 currentPosition = transform.position;

        // Giới hạn vị trí của nhân vật
        currentPosition.x = Mathf.Clamp(currentPosition.x, minX, maxX);
        currentPosition.y = Mathf.Clamp(currentPosition.y, minY, maxY);

        // Cập nhật lại vị trí cho nhân vật
        transform.position = currentPosition;
    }
}