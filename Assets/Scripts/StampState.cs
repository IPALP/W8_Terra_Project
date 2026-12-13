using UnityEngine;

public enum StampState{None, Approved, Denied}
public class Document:MonoBehaviour, IInteractable
{
    public bool canBeStamped = false;
    public float moveSpeed = 12f;
    public StampState Stamped {get; private set; } = StampState.None;
    Vector3 deskPosition;
    Quaternion deskRotation;
    Transform holdPoint;

    void Start()
    {
        RememberDeskSpot();
    }
    public void RememberDeskSpot()
    {
        deskPosition = transform.position;
        deskRotation = transform.rotation;
    }
    public void Interact(Interactor interactor, RaycastHit hit)
    {
        if(interactor.HeldStamp != null)
        {
            interactor.HeldStamp.StampOn(this, hit);
        }
        else if(interactor.HeldDocument == this)
        {
            interactor.PutDownDocument();
        }
        else
        {
            interactor.PickUpDocument(this);
        }
    }
    public void PickUp(Transform point){holdPoint = point;}
    public void PutDown() {holdPoint = null;}

    public bool TryStamp(bool approve)
    {
        if(!canBeStamped || Stamped != StampState.None) return
            false;
        Stamped = approve ? StampState.Approved : StampState.Denied;
            return true;
    }
    void Update()
    {
        Vector3 goalPos = holdPoint != null ? holdPoint.position : deskPosition;
        Quaternion goalRot = holdPoint != null ? holdPoint.rotation : deskRotation;
        float t = moveSpeed * Time.deltaTime;
        transform.position = Vector3.Lerp(transform.position, goalPos, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, goalRot,t);
    }

}