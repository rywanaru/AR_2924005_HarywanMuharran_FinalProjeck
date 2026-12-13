
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MotherboardImageTracker : MonoBehaviour
{
    [Header("AR Tracking Settings")]
    [SerializeField]
    private ARTrackedImageManager trackedImageManager;

    [Header("Motherboard Prefab")]
    [SerializeField]
    private GameObject motherboardPrefab;

    [Header("Object Controller")]
    [SerializeField]
    private ARObjectController objectController;

    // Menyimpan objek berdasarkan ID marker
    private Dictionary<TrackableId, GameObject> spawnedObjects =
        new Dictionary<TrackableId, GameObject>();

    private void Awake()
    {
        if (trackedImageManager == null)
        {
            trackedImageManager =
                GetComponent<ARTrackedImageManager>();
        }

        if (objectController == null)
        {
            objectController =
                GetComponent<ARObjectController>();
        }
    }

    private void OnEnable()
    {
        if (trackedImageManager == null)
        {
            Debug.LogError(
                "ARTrackedImageManager belum terpasang!"
            );
            return;
        }

        trackedImageManager.trackedImagesChanged += OnImageChanged;
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackedImagesChanged -= OnImageChanged;
        }
    }

    private void OnImageChanged(
        ARTrackedImagesChangedEventArgs args)
    {
        foreach (var image in args.added)
        {
            CreateMotherboard(image);
        }

        foreach (var image in args.updated)
        {
            UpdateMotherboard(image);
        }

        foreach (var image in args.removed)
        {
            RemoveMotherboard(image);
        }
    }

    private void CreateMotherboard(ARTrackedImage image)
    {
        if (motherboardPrefab == null)
        {
            Debug.LogError(
                "Motherboard Prefab belum diisi!"
            );
            return;
        }

        // Cegah objek duplikat
        if (!spawnedObjects.ContainsKey(image.trackableId))
        {
            GameObject newObject = Instantiate(
                motherboardPrefab,
                image.transform
            );

            newObject.transform.localPosition = Vector3.zero;
            newObject.transform.localRotation = Quaternion.identity;

            spawnedObjects.Add(
                image.trackableId,
                newObject
            );

            // Hubungkan objek dengan ARObjectController
            if (objectController != null)
            {
                objectController.SetTarget(newObject.transform);
            }

            Debug.Log("Motherboard berhasil dibuat!");
        }

        UpdateMotherboard(image);
    }

    private void UpdateMotherboard(ARTrackedImage image)
    {
        if (!spawnedObjects.TryGetValue(
            image.trackableId,
            out GameObject motherboard))
        {
            CreateMotherboard(image);
            return;
        }

        bool isTracked =
            image.trackingState == TrackingState.Tracking;

        motherboard.SetActive(isTracked);
    }

    private void RemoveMotherboard(ARTrackedImage image)
    {
        if (spawnedObjects.TryGetValue(
            image.trackableId,
            out GameObject motherboard))
        {
            Destroy(motherboard);

            spawnedObjects.Remove(image.trackableId);

            Debug.Log("Motherboard berhasil dihapus!");
        }
    }
}
