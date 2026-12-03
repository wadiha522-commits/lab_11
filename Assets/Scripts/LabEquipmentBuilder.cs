using UnityEngine;

public class LabEquipmentBuilder : MonoBehaviour
{
    private Transform props;
    private Material metal;
    private Material darkMetal;
    private Material screen;
    private Material glow;
    private Material storage;

    [ContextMenu("Build Laboratory Equipment")]
    public void BuildEquipment()
    {
        Transform old = transform.Find("Props_Generated");

        if (old != null)
            DestroyImmediate(old.gameObject);

        GameObject parent = new GameObject("Props_Generated");
        parent.transform.SetParent(transform, false);
        props = parent.transform;

        CreateMaterials();

        // ROOM A: SECURITY ROOM
        CreateDesk("Security_Desk_1", -10, 0, -2);
        CreateDesk("Security_Desk_2", -6, 0, 2);

        CreateMonitor("Security_Monitor_1", -10, 1.1f, -2);
        CreateMonitor("Security_Monitor_2", -6, 1.1f, 2);

        CreateCabinet("Security_Cabinet_1", -11.5f, 0, 3);
        CreateCabinet("Security_Cabinet_2", -5, 0, -3);

        CreateMachine("Security_Control_Panel", -8, 0, 3.5f);


        // ROOM B: MAIN LABORATORY
        CreateDesk("Lab_Table_1", 6, 0, -2);
        CreateDesk("Lab_Table_2", 10, 0, -2);
        CreateDesk("Lab_Table_3", 6, 0, 2);
        CreateDesk("Lab_Table_4", 10, 0, 2);

        CreateMachine("Experiment_Machine_1", 4, 0, 3.5f);
        CreateMachine("Experiment_Machine_2", 8, 0, 3.5f);
        CreateMachine("Experiment_Machine_3", 12, 0, 3.5f);

        CreateMonitor("Lab_Monitor_1", 6, 1.1f, -2);
        CreateMonitor("Lab_Monitor_2", 10, 1.1f, 2);


        // ROOM C: STORAGE ROOM
        CreateShelf("Storage_Shelf_1", 5, 0, 10);
        CreateShelf("Storage_Shelf_2", 11, 0, 10);
        CreateShelf("Storage_Shelf_3", 5, 0, 15);
        CreateShelf("Storage_Shelf_4", 11, 0, 15);

        CreateBarrel("Barrel_1", 7, 0, 13);
        CreateBarrel("Barrel_2", 8.5f, 0, 13);
        CreateBarrel("Barrel_3", 10, 0, 13);

        CreateBox("Storage_Box_1", 7, 0, 16);
        CreateBox("Storage_Box_2", 9, 0, 16);
        CreateBox("Storage_Box_3", 10, 0, 16);


        // DECORATIVE PIPES
        CreatePipe("Pipe_RoomA", -8, 2.65f, 4.3f, 8);
        CreatePipe("Pipe_RoomB", 8, 2.65f, 4.3f, 8);
        CreatePipe("Pipe_RoomC", 8, 2.65f, 16.3f, 8);

        Debug.Log("Laboratory equipment created successfully!");
    }

    void CreateMaterials()
    {
        metal = MakeMaterial("M_Machine", new Color(0.65f, 0.70f, 0.74f), 0.7f);
        darkMetal = MakeMaterial("M_DarkMetal", new Color(0.19f, 0.23f, 0.27f), 0.45f);
        screen = MakeMaterial("M_Screen", new Color(0.025f, 0.20f, 0.34f), 0.5f);
        glow = MakeMaterial("M_Glow", new Color(0.0f, 0.8f, 1f), 0f);
        storage = MakeMaterial("M_Storage", new Color(0.34f, 0.37f, 0.39f), 0.4f);
    }

    Material MakeMaterial(string name, Color color, float metallicValue)
    {
        Material mat = new Material(
            Shader.Find("Universal Render Pipeline/Lit") != null
            ? Shader.Find("Universal Render Pipeline/Lit")
            : Shader.Find("Standard"));

        mat.name = name;

        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", color);
        else
            mat.color = color;

        if (mat.HasProperty("_Metallic"))
            mat.SetFloat("_Metallic", metallicValue);

        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", 0.55f);

        if (name == "M_Glow")
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2f);
        }

        return mat;
    }

    GameObject CreateShape(
        string name,
        PrimitiveType type,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(props, true);
        obj.transform.position = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().sharedMaterial = material;

        return obj;
    }

    void CreateDesk(string name, float x, float y, float z)
    {
        CreateShape(name + "_Top", PrimitiveType.Cube,
            new Vector3(x, y + 0.8f, z),
            new Vector3(2.5f, 0.2f, 1.3f), metal);

        float[] xs = { -1.05f, 1.05f };
        float[] zs = { -0.5f, 0.5f };

        foreach (float dx in xs)
            foreach (float dz in zs)
            {
                CreateShape(name + "_Leg", PrimitiveType.Cube,
                    new Vector3(x + dx, y + 0.4f, z + dz),
                    new Vector3(0.15f, 0.8f, 0.15f), darkMetal);
            }
    }

    void CreateMonitor(string name, float x, float y, float z)
    {
        CreateShape(name + "_Screen", PrimitiveType.Cube,
            new Vector3(x, y, z),
            new Vector3(0.9f, 0.65f, 0.12f), screen);

        CreateShape(name + "_Stand", PrimitiveType.Cube,
            new Vector3(x, y - 0.4f, z),
            new Vector3(0.12f, 0.4f, 0.12f), darkMetal);

        CreateShape(name + "_Light", PrimitiveType.Cube,
            new Vector3(x, y, z - 0.07f),
            new Vector3(0.65f, 0.04f, 0.02f), glow);
    }

    void CreateCabinet(string name, float x, float y, float z)
    {
        CreateShape(name, PrimitiveType.Cube,
            new Vector3(x, y + 1f, z),
            new Vector3(1.2f, 2f, 0.8f), storage);

        CreateShape(name + "_Door", PrimitiveType.Cube,
            new Vector3(x, y + 1f, z - 0.42f),
            new Vector3(0.9f, 1.6f, 0.04f), metal);
    }

    void CreateMachine(string name, float x, float y, float z)
    {
        CreateShape(name + "_Body", PrimitiveType.Cube,
            new Vector3(x, y + 1f, z),
            new Vector3(1.5f, 2f, 1.2f), darkMetal);

        CreateShape(name + "_Panel", PrimitiveType.Cube,
            new Vector3(x, y + 1.35f, z - 0.62f),
            new Vector3(1f, 0.65f, 0.06f), screen);

        CreateShape(name + "_Light", PrimitiveType.Cube,
            new Vector3(x, y + 0.8f, z - 0.66f),
            new Vector3(0.65f, 0.08f, 0.04f), glow);
    }

    void CreateShelf(string name, float x, float y, float z)
    {
        for (int i = 0; i < 3; i++)
        {
            CreateShape(name + "_Level_" + i, PrimitiveType.Cube,
                new Vector3(x, y + 0.5f + i * 0.8f, z),
                new Vector3(2.2f, 0.12f, 0.8f), metal);
        }

        foreach (float dx in new float[] { -1f, 1f })
        {
            CreateShape(name + "_Support", PrimitiveType.Cube,
                new Vector3(x + dx, y + 1.3f, z),
                new Vector3(0.12f, 2.6f, 0.12f), darkMetal);
        }

        CreateBox(name + "_Stored_Box_1", x - 0.5f, y, z);
        CreateBox(name + "_Stored_Box_2", x + 0.4f, y, z);
    }

    void CreateBarrel(string name, float x, float y, float z)
    {
        CreateShape(name, PrimitiveType.Cylinder,
            new Vector3(x, y + 0.55f, z),
            new Vector3(0.65f, 0.55f, 0.65f), storage);
    }

    void CreateBox(string name, float x, float y, float z)
    {
        CreateShape(name, PrimitiveType.Cube,
            new Vector3(x, y + 0.35f, z),
            new Vector3(0.8f, 0.7f, 0.8f), storage);
    }

    void CreatePipe(string name, float x, float y, float z, float length)
    {
        GameObject pipe = CreateShape(name, PrimitiveType.Cylinder,
            new Vector3(x, y, z),
            new Vector3(0.12f, length / 2f, 0.12f), metal);

        pipe.transform.rotation = Quaternion.Euler(0, 0, 90);
    }
}