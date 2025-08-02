using UnityEngine;

public class mesh_cycler : MonoBehaviour
{

     public Mesh[] frames;
     public float frameRate = 8f;

    private int currentFrames = 0;
    private float timer = 0f;
    private MeshFilter meshFilter;

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        if (frames.Length > 0)
            meshFilter.mesh = frames[0];

        MeshCollider meshCollider = GetComponent<MeshCollider>();
        if (meshCollider != null)
            meshCollider .sharedMesh = meshFilter.mesh;

        meshCollider.sharedMesh = meshFilter.mesh;
    }
    void Update()
    {
        if (frames.Length < 2) return;
        timer += Time.deltaTime;
        if (timer >= 1f / frameRate)
        {
            timer = 0f;
            currentFrames = (currentFrames + 1) % frames.Length;
            meshFilter.mesh = frames[currentFrames];
        }
    }
}
