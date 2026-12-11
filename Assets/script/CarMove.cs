using UnityEngine;

public class CarMove : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 8f;
    public float turnSpeed = 5f;
    private int index = 0;

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform target = waypoints[index];
        Vector3 dir = target.position - transform.position;
        dir.y = 0;

        // Quay mặt về hướng điểm tiếp theo
        if (dir != Vector3.zero)
        {
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        // Di chuyển
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Tới nơi thì sang điểm kế tiếp (lặp vòng)
        if (Vector3.Distance(transform.position, target.position) < 0.5f)
        {
            index = (index + 1) % waypoints.Length;
        }
    }
}