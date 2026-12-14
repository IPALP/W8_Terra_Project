using UnityEngine;
using System;
public class Entrant : MonoBehaviour
{
    public float speed = 2f;
    Vector3 target;
    Action onArrived;
    bool moving;

    public void WalkTo(Vector3 position, Action arrived)
    {
        target = position;
        target.y = transform.position.y;
        onArrived = arrived;
        moving = true;
    }

    void Update()
    {
        if(!moving) return;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Vector3 direction = target - transform.position;
        if(direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);
        if(Vector3.Distance(transform.position, target) < 0.01f)
        {
            moving = false;
            onArrived?.Invoke();
        }
    }
}
