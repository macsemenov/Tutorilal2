using UnityEngine;

public class GardenPlot : MonoBehaviour
{
    public Plant crop;
    public bool tree;
    BoxCollider target;
    Transform fence;
    Material soil, wood, accent;
    static Mesh cube;
    float radius;

    public static GardenPlot Create(Transform parent, Vector3 position, bool orchard)
    {
        var plot = new GameObject(orchard ? "Orchard" : "Bed").AddComponent<GardenPlot>();
        plot.transform.SetParent(parent);
        plot.transform.position = position;
        plot.tree = orchard;
        plot.radius = orchard ? 1.86f : 1.53f;
        plot.target = plot.gameObject.AddComponent<BoxCollider>();
        plot.target.isTrigger = true;
        plot.target.size = new Vector3(plot.radius * 2, 1.55f, 3.2f);
        plot.target.center = Vector3.up * 0.75f;

        if (!cube)
        {
            var template = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube = template.GetComponent<MeshFilter>().sharedMesh;
            template.SetActive(false);
            Destroy(template);
        }
        Shader shader = Shader.Find(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline
            ? "Universal Render Pipeline/Lit" : "Standard");
        plot.soil = new Material(shader);
        plot.wood = new Material(shader);
        plot.accent = new Material(shader);
        plot.Block(plot.transform, new Vector3(0, -0.035f, 0),
            new Vector3(plot.radius * 2, 0.12f, 3.1f), plot.soil);
        plot.Fence(orchard ? 0 : -1);
        return plot;
    }

    public bool Hit(Ray ray) => target.Raycast(ray, out _, 100);

    public void Highlight(bool hover, bool valid)
    {
        soil.color = hover ? (valid ? new Color(.68f,.78f,.24f) : new Color(.76f,.32f,.18f))
            : new Color(.38f,.23f,.14f);
    }

    public Plant PlantSeed(GameObject prefab)
    {
        crop = Instantiate(prefab, transform.position + Vector3.up * .03f, Quaternion.identity).GetComponent<Plant>();
        // Fit imported meshes before their growth coroutine starts.
        var bounds = new Bounds(crop.transform.position, Vector3.zero);
        foreach (var mesh in crop.GetComponentsInChildren<MeshRenderer>())
            bounds.Encapsulate(mesh.bounds);
        float width = Mathf.Max(bounds.size.x, bounds.size.z, .01f);
        crop.sizeFactor = Mathf.Min((tree ? 3.5f : 2.45f) / width,
            (tree ? 3.85f : 2.2f) / Mathf.Max(.01f, bounds.size.y));
        crop.transform.localScale *= crop.sizeFactor;
        return crop;
    }

    void Block(Transform parent, Vector3 center, Vector3 size, Material material)
    {
        var part = new GameObject("Board");
        part.transform.SetParent(parent, false);
        part.transform.localPosition = center;
        part.transform.localScale = size;
        part.AddComponent<MeshFilter>().sharedMesh = cube;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    public void Fence(int kind)
    {
        if (fence) Destroy(fence.gameObject);
        fence = new GameObject("Fence").transform;
        fence.SetParent(transform, false);
        wood.color = tree ? new Color(.96f,.86f,.63f) : new Color(.64f,.35f,.15f);
        accent.color = kind == 1 ? new Color(.82f,.19f,.10f) : new Color(.36f,.18f,.08f);
        for (int i = 0; i < 4; i++)
        {
            var side = new GameObject("Side").transform;
            side.SetParent(fence, false);
            side.localRotation = Quaternion.Euler(0, 90 * i, 0);
            float w = i % 2 == 0 ? radius : 1.55f;
            float z = i % 2 == 0 ? 1.55f : radius;
            float h = kind == 1 && (i == 0 || i == 3) ? 1.35f : tree ? .63f : .36f;
            Block(side, new Vector3(-w,h/2,z), new Vector3(.14f,h,.14f), wood);
            Block(side, new Vector3(-w,h,z), new Vector3(.18f,.08f,.18f), accent);
            Block(side, new Vector3(0,tree ? .3f : .12f,z), new Vector3(w*2,.15f,.08f), wood);
            if (tree)
                for (int j = -3; j <= 3; j++)
                    Block(side, new Vector3(j*w/4,.24f,z-.07f), new Vector3(.19f,.48f,.07f), wood);
            if (kind == 2 || (kind == 1 && i == 0))
                Block(side, new Vector3(0,kind == 2 ? .27f : 1.12f,z), new Vector3(w*2,.12f,.09f), wood);
        }
    }

    void OnDestroy()
    {
        Destroy(soil);
        Destroy(wood);
        Destroy(accent);
    }
}
