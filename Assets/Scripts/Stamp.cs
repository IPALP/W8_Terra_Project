using UnityEngine;

public class Stamp : MonoBehaviour, IInteractable
{
   public bool approves = true;
   public GameObject markPrefab;
   public float moveSpeed = 12f;
   Vector3 restPosition;
   Quaternion restRotation;
   Transform holdPoint;

   void Start()
    {
        restPosition = transform.position;
        restRotation = transform.rotation;
    }
    public void Interact(Interactor interactor, RaycastHit hit)
    {
        if(interactor.HeldStamp == this) interactor.PutDownStamp();
        else interactor.PickUpStamp(this);
    }
    public void PickUp(Transform point){holdPoint = point;}
    public void PutDown() { holdPoint = null;}

    public void StampOn(Document doc, RaycastHit hit)
    {
        if(!doc.TryStamp(approves)) return;
        Vector3 pos = hit.point + hit.normal * 0.001f;
        Quaternion rot = Quaternion.LookRotation(-hit.normal);
        Instantiate(markPrefab, pos, rot, doc.transform);
    }
    void Update()
    {
        Vector3 goalPos = holdPoint != null ? holdPoint.position : restPosition;
        Quaternion goalRot = holdPoint != null ? holdPoint.rotation : restRotation;
        float t = moveSpeed * Time.deltaTime;
        transform.position = Vector3.Lerp(transform.position, goalPos, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, goalRot, t);
    }
}
