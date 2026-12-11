using UnityEngine;

// Builds the whole 3-room level automatically when you press Play.
public static class LevelBuilder
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (GameObject.Find("PuzzleGame") == null) Build();
    }

    public static void Build()
    {
        Material floorM = Mat(new Color(0.35f, 0.36f, 0.4f));
        Material wallM = Mat(new Color(0.55f, 0.6f, 0.7f));
        Material pillarM = Mat(new Color(0.45f, 0.45f, 0.5f));
        Material doorM = Mat(new Color(0.55f, 0.3f, 0.15f));
        Material boxM = Mat(new Color(0.8f, 0.55f, 0.25f));
        Material plateM = Mat(new Color(0.95f, 0.78f, 0.15f));
        Material obsM = Mat(new Color(0.9f, 0.15f, 0.15f));
        Material keyM = Mat(new Color(1f, 0.85f, 0.1f));
        Material goalM = Mat(new Color(0.15f, 0.85f, 0.35f));
        Material playerM = Mat(new Color(0.2f, 0.45f, 1f));

        Transform root = new GameObject("PuzzleGame").transform;

        // Floor & outer walls (3 rooms in a row along +X)
        Prim(PrimitiveType.Cube, "Floor", new Vector3(12, -0.25f, 0), new Vector3(38, 0.5f, 14), floorM, root);
        Prim(PrimitiveType.Cube, "Wall_North", new Vector3(12, 1.5f, 6), new Vector3(38, 3, 1), wallM, root);
        Prim(PrimitiveType.Cube, "Wall_South", new Vector3(12, 1.5f, -6), new Vector3(38, 3, 1), wallM, root);
        Prim(PrimitiveType.Cube, "Wall_West", new Vector3(-6, 1.5f, 0), new Vector3(1, 3, 13), wallM, root);
        Prim(PrimitiveType.Cube, "Wall_East", new Vector3(30, 1.5f, 0), new Vector3(1, 3, 13), wallM, root);

        // Divider walls with a door gap
        foreach (float x in new float[] { 6f, 18f })
        {
            Prim(PrimitiveType.Cube, "Divider_N", new Vector3(x, 1.5f, 3.5f), new Vector3(1, 3, 4), wallM, root);
            Prim(PrimitiveType.Cube, "Divider_S", new Vector3(x, 1.5f, -3.5f), new Vector3(1, 3, 4), wallM, root);
        }

        // Doors
        SlidingDoor door1 = AddDoor(Prim(PrimitiveType.Cube, "Door_Room1", new Vector3(6, 1.5f, 0), new Vector3(1, 3, 3), doorM, root));
        SlidingDoor door2 = AddDoor(Prim(PrimitiveType.Cube, "Door_Room2", new Vector3(18, 1.5f, 0), new Vector3(1, 3, 3), doorM, root));

        // ROOM 1: push the box onto the plate
        Prim(PrimitiveType.Cube, "Pillar", new Vector3(1, 1.5f, 0), new Vector3(1.5f, 3, 1.5f), pillarM, root);

        GameObject boxGo = Prim(PrimitiveType.Cube, "PushBox", new Vector3(-2, 0.6f, 0), new Vector3(1.2f, 1.2f, 1.2f), boxM, root);
        Rigidbody brb = boxGo.AddComponent<Rigidbody>();
        brb.mass = 1f;
        PhysicsCompat.SetDamping(brb, 4f);
        brb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        PushBox pushBox = boxGo.AddComponent<PushBox>();

        GameObject plateGo = Prim(PrimitiveType.Cube, "PressurePlate", new Vector3(3.5f, 0.05f, 0), new Vector3(2, 0.1f, 2), plateM, root);
        BoxCollider pc = plateGo.GetComponent<BoxCollider>();
        pc.isTrigger = true;
        pc.size = new Vector3(0.4f, 10f, 0.4f);
        PressurePlate plate = plateGo.AddComponent<PressurePlate>();
        plate.door = door1;

        // ROOM 2: 3 moving obstacles, then the key
        float[] cols = { 9.5f, 12f, 14.5f };
        float[] offs = { 0f, 4.5f, 9f };
        for (int i = 0; i < 3; i++)
        {
            GameObject o = Prim(PrimitiveType.Cube, "Obstacle_" + (i + 1), new Vector3(cols[i], 0.75f, 0), new Vector3(1.4f, 1.5f, 1.4f), obsM, root);
            o.GetComponent<BoxCollider>().isTrigger = true;
            Rigidbody orb = o.AddComponent<Rigidbody>();
            orb.isKinematic = true;
            MovingObstacle mo = o.AddComponent<MovingObstacle>();
            mo.offset = offs[i];
            mo.speed = 3.5f;
            mo.range = 4.5f;
        }

        GameObject keyGo = Prim(PrimitiveType.Sphere, "Key", new Vector3(16.6f, 1f, -3.5f), new Vector3(0.6f, 0.6f, 0.6f), keyM, root);
        keyGo.GetComponent<SphereCollider>().isTrigger = true;
        KeyPickup key = keyGo.AddComponent<KeyPickup>();

        // ROOM 3: small maze + goal
        Prim(PrimitiveType.Cube, "Maze_A", new Vector3(22, 1.5f, -2), new Vector3(1, 3, 7), wallM, root);
        Prim(PrimitiveType.Cube, "Maze_B", new Vector3(25.5f, 1.5f, 2), new Vector3(1, 3, 7), wallM, root);

        GameObject goal = Prim(PrimitiveType.Cube, "Goal", new Vector3(27.8f, 0.1f, 0), new Vector3(2, 0.2f, 2), goalM, root);
        BoxCollider gc = goal.GetComponent<BoxCollider>();
        gc.isTrigger = true;
        gc.size = new Vector3(0.6f, 10f, 0.6f);
        goal.AddComponent<GoalTrigger>();

        // Player
        GameObject playerGo = Prim(PrimitiveType.Capsule, "Player", new Vector3(-4, 1f, 0), Vector3.one, playerM, root);
        Rigidbody prb = playerGo.AddComponent<Rigidbody>();
        prb.constraints = RigidbodyConstraints.FreezeRotation;
        prb.interpolation = RigidbodyInterpolation.Interpolate;
        PlayerController pcon = playerGo.AddComponent<PlayerController>();

        // Game manager
        GameObject gmGo = new GameObject("GameManager");
        gmGo.transform.SetParent(root, false);
        GameManager gm = gmGo.AddComponent<GameManager>();
        gm.player = pcon;
        gm.box = pushBox;
        gm.plate = plate;
        gm.door1 = door1;
        gm.door2 = door2;
        gm.key = key;
        gm.room2Spawn = new Vector3(7.7f, 1f, 0f);

        // Camera & light
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cg = new GameObject("Main Camera");
            cg.tag = "MainCamera";
            cam = cg.AddComponent<Camera>();
            cg.AddComponent<AudioListener>();
        }
        CameraFollow cf = cam.GetComponent<CameraFollow>();
        if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.target = playerGo.transform;
        cam.transform.position = playerGo.transform.position + cf.offset;
        cam.transform.LookAt(playerGo.transform.position);

        if (Object.FindObjectsOfType<Light>().Length == 0)
        {
            GameObject lg = new GameObject("Directional Light");
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Directional;
            lg.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
    }

    static SlidingDoor AddDoor(GameObject go)
    {
        Rigidbody rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        return go.AddComponent<SlidingDoor>();
    }

    static GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 scale, Material m, Transform parent)
    {
        GameObject g = GameObject.CreatePrimitive(t);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    static Material Mat(Color c)
    {
        Shader s = null;
        if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
            s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Sprites/Default");
        Material m = new Material(s);
        m.color = c;
        return m;
    }
}
