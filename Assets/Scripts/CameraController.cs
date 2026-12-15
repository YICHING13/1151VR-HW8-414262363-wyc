using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    private float offsetY;

    void Start()
    {
        offsetY = transform.position.y - player.position.y;
    }

    void LateUpdate()
    {
        Vector3 pos = transform.position;

        pos.y = Mathf.Max(
            pos.y, player.position.y + offsetY);

        transform.position = pos;
    }
}
