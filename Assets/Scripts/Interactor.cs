using UnityEngine;

public class Interactor : MonoBehaviour
{
    public float reach = 3f;
    public Transform documentHoldPoint;
    public Transform stampHoldPoint;

    public Document HeldDocument
    {
        get; private set;
    }
    public Stamp HeldStamp
    {
        get; private set;
    }
    Camera cam;
    void Awake()
    {
        cam = GetComponent<Camera>();
    }
    void Update()
    {
        if(Input.GetMouseButtonDown(1))
        {
            if(HeldStamp != null) PutDownStamp();
            else PutDownDocument();
            return;
        }

        if(!Input.GetMouseButtonDown(0)) return;
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if(Physics.Raycast(ray, out RaycastHit hit, reach))
        {
            IInteractable target = hit.collider.GetComponentInParent<IInteractable>();
            if(target != null) target.Interact(this, hit);
        }
    }
    public void PickUpDocument(Document doc)
    {
        PutDownDocument();
        HeldDocument = doc;
        doc.PickUp(documentHoldPoint);
    }

    public void PutDownDocument()
    {
        if(HeldDocument == null) return;
        HeldDocument.PutDown();
        HeldDocument = null;
    }
    public void PickUpStamp(Stamp stamp)
    {
        PutDownStamp();
        HeldStamp = stamp;
        stamp.PickUp(stampHoldPoint);
    }

    public void PutDownStamp()
    {
        if(HeldStamp == null) return;
        HeldStamp.PutDown();
        HeldStamp = null;
    }
}
