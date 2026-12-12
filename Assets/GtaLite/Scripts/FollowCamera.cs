using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public enum Mode { OnFoot, Driving }

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 footOffset = new Vector3(0f, 4f, -6f);
    [SerializeField] private Vector3 driveOffset = new Vector3(0f, 5.5f, -10f);
    [SerializeField] private float positionRate = 8f;
    [SerializeField] private float rotationRate = 10f;

    private Mode _mode = Mode.OnFoot;

    public void SetTarget(Transform newTarget) => target = newTarget;
    public void SetMode(Mode mode) => _mode = mode;

    private void LateUpdate()
    {
        if (!target) return;

        Vector3 offset = _mode == Mode.Driving ? driveOffset : footOffset;
        Quaternion yaw = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
        Vector3 desired = target.position + yaw * offset;

        float positionBlend = 1f - Mathf.Exp(-positionRate * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, positionBlend);

        Vector3 lookPoint = target.position + Vector3.up * 1.5f;
        Quaternion look = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        float rotationBlend = 1f - Mathf.Exp(-rotationRate * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationBlend);
    }
}
