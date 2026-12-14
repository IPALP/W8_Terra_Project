using UnityEngine;
using System.Collections.Generic;
public class BoothManager : MonoBehaviour
{
    [Header("Prefabs")]
    public Entrant entrantPrefab;
    public Document passportPrefab;

    [Header("Points in the scene")]
    public Transform spawnPoint;
    public Transform windowPoint;
    public Transform approvedExit;
    public Transform deniedExit;
    public Transform passportDeskSpot;

    public Interactor interactor;
    System.DateTime today = new System.DateTime(1987, 11, 23);

    Entrant currentEntrant;
    EntrantData currentData;
    Document currentPassport;
    readonly List<Document> currentDocs = new List<Document>();

    void Start()
    {
        NextEntrant();
    }
    void NextEntrant()
    {
        currentData = EntrantGenerator.Generate(today);
        currentEntrant = Instantiate(entrantPrefab, spawnPoint.position, spawnPoint.rotation);
        currentEntrant.WalkTo(windowPoint.position, OnEntrantArrived);
    }
    void OnEntrantArrived()
    {
        currentPassport = SpawnDocument(passportPrefab, passportDeskSpot);
        currentPassport.GetComponent<PassportView>().Fill(currentData);
    }
    Document SpawnDocument(Document prefab, Transform spot)
    {
        Document doc = Instantiate(prefab, spot.position, spot.rotation);
        currentDocs.Add(doc);
        return doc;
    }
    public void TryReturnDocuments()
    {
        if(currentPassport == null || currentPassport.Stamped == StampState.None) return;
            bool approved = currentPassport.Stamped == StampState.Approved;
            interactor.PutDownDocument();
            foreach(Document d in currentDocs) Destroy(d.gameObject);
            currentDocs.Clear();
            currentPassport = null;

            Entrant leaving = currentEntrant;
            Transform exit= approved ? approvedExit : deniedExit;
            leaving.WalkTo(exit.position, () => Destroy(leaving.gameObject));
            Invoke(nameof(NextEntrant), 1.5f);
    }
}