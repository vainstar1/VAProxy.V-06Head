using BepInEx;
using UnityEngine;
using UnityEngine.SceneManagement;

[BepInPlugin("DroneBodAttach", "Attach Drone Bod", "1.0.0")]
public class DroneBodAttach : BaseUnityPlugin
{
    void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "BirdCage") return;
        DisableSenCorrupt();
        AttachBod();
    }

    void DisableSenCorrupt()
    {
        var senCorrupt = GameObject.Find("S-105.1/ROOT/Hips/Spine/Spine1/Corrupt");
        if (senCorrupt == null) return;
        var r = senCorrupt.GetComponent<Renderer>();
        if (r != null) r.enabled = false;
        var eyeActive = senCorrupt.transform.Find("EyeActive");
        if (eyeActive != null) eyeActive.gameObject.SetActive(false);
    }

    void AttachBod()
    {
        var bodOriginal = GameObject.Find("V-06/Drone/Bod");
        if (bodOriginal == null) return;
        var senSpine1 = GameObject.Find("S-105.1/ROOT/Hips/Spine/Spine1");
        if (senSpine1 == null) return;

        var existing = senSpine1.transform.Find("Bod(Clone)");
        if (existing != null) Destroy(existing.gameObject);

        var bodClone = Instantiate(bodOriginal);
        bodClone.name = "Bod(Clone)";
        bodClone.transform.SetParent(senSpine1.transform, false);
        bodClone.transform.localPosition = new Vector3(-0.0036f, 0.5267f, -0.0264f);
        bodClone.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
        bodClone.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);

        foreach (Transform child in bodOriginal.transform)
            child.gameObject.SetActive(false);

        var mr = bodOriginal.GetComponent<MeshRenderer>();
        if (mr != null) Destroy(mr);
    }
}
