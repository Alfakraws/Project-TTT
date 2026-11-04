using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 defaultOffset;
    [SerializeField] private Vector3 tabletOffset;
    [SerializeField] private float smoothSpeed = 0.125f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target != null)
        {
            if (TradingSystem.Instance != null && TradingSystem.Instance.isTabletVisible)
            {
                transform.position = Vector3.Lerp(transform.position, target.position + tabletOffset, smoothSpeed);
            }
            else
            {
                transform.position = Vector3.Lerp(transform.position, target.position + defaultOffset, smoothSpeed);
            }
        }
    }
}
