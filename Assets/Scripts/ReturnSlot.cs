using UnityEngine;

public class ReturnSlot : MonoBehaviour, IInteractable
{public BoothManager booth;
public void Interact(Interactor interactor, RaycastHit hit)
    {
        booth.TryReturnDocuments();
    }
    
}
