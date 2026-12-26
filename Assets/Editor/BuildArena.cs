using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

public static class BuildArena
{
    const string Root = "Assets/Generated/";
    const string Settings = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    const string Font = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    [InitializeOnLoadMethod]
    static void PrepareOnFirstOpen()
    {
        EditorApplication.delayCall += FirstOpen;
    }

    static void FirstOpen()
    {
        if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode ||
            Directory.Exists(Root) || EditorBuildSettings.scenes.Length != 0) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += FirstOpen;
            return;
        }
        var current = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (current.isDirty || !string.IsNullOrEmpty(current.path)) return;
        Build();
    }

    static void OnImported(string package)
    {
        if (!File.Exists(Settings) || !File.Exists(Font)) return;
        AssetDatabase.importPackageCompleted -= OnImported;
        EditorApplication.delayCall += FirstOpen;
    }

    [MenuItem("Arena/Create playable scenes")]
    static void Build()
    {
        if (Directory.Exists(Root))
        {
            Debug.LogWarning("Assets/Generated exists. Open Start.unity or move your existing generated assets before rebuilding.");
            return;
        }
        if (!File.Exists(Settings) || !File.Exists(Font))
        {
            var info = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.textmeshpro/package.json");
            if (info == null) { Debug.LogWarning("Install TextMeshPro before building the arena."); return; }
            var archive = Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
            if (!File.Exists(archive)) { Debug.LogWarning("Import TMP Essential Resources from the TextMeshPro menu."); return; }
            AssetDatabase.importPackageCompleted -= OnImported;
            AssetDatabase.importPackageCompleted += OnImported;
            AssetDatabase.ImportPackage(archive, false);
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Directory.CreateDirectory(Root+"Resources");
        AssetDatabase.Refresh();
        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "FallingBall";
        ball.transform.localScale = Vector3.one * .68f;
        ball.GetComponent<Renderer>().sharedMaterial = Surface("Amber",new Color(1,.43f,.08f));
        ball.AddComponent<Rigidbody>().collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        ball.AddComponent<FallingBall>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(ball, Root+"Ball.prefab");
        Object.DestroyImmediate(ball);
        Disk();
        var stars = Surface("Stars",Color.white);
        var sky = new Texture2D(1024,1024,TextureFormat.RGBA32,true);
        var rng = new System.Random(17);
        for(int y=0;y<1024;y++)
        for(int x=0;x<1024;x++)
        {
            float haze = Mathf.PerlinNoise(x*.007f,y*.007f)*.085f;
            sky.SetPixel(x,y,new Color(.045f+haze,.064f+haze,.112f+1.35f*haze));
        }
        for(int i=0;i<6500;i++){
            float b = .23f+.76f*(float)rng.NextDouble();
            int x=rng.Next(1,1023), y=rng.Next(1,1023);
            sky.SetPixel(x,y,new Color(b,b,1));
            if(i%40==0)for(int j=-1;j<=1;j++){sky.SetPixel(x+j,y,Color.white);sky.SetPixel(x,y+j,Color.white);}
        }
        sky.Apply();
        AssetDatabase.CreateAsset(sky,Root+"Sky.asset");
        stars.mainTexture = sky;
        stars.mainTextureScale = new Vector2(2,2);
        EditorUtility.SetDirty(stars);
        var white=Surface("Ivory",new Color(1,.96f,.91f));
        foreach(string sceneName in new[]{"Start","Game"})
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
            camera.tag="MainCamera";
            camera.transform.position=new Vector3(0,8,-18);
            camera.transform.LookAt(new Vector3(0,2,0));
            camera.fieldOfView=48;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.05f,.07f,.13f);
            Plane("Floor",new Vector3(0,-.12f,0),new Vector3(16,.24f,12),stars);
            Plane("Back",new Vector3(0,7,6.12f),new Vector3(16,14,.24f),stars);
            foreach(int side in new[]{-1,1})Plane("Side",new Vector3(8.12f*side,7,0),new Vector3(.24f,14,12),stars);
            var player=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            player.name="Catcher";
            player.transform.position=Vector3.up*.14f;
            player.transform.localScale=new Vector3(2.4f,.12f,2.4f);
            player.GetComponent<Renderer>().sharedMaterial=white;
            Object.DestroyImmediate(player.GetComponent<Collider>());
            player.AddComponent<MeshCollider>().convex=true;
            player.AddComponent<Rigidbody>().isKinematic=true;
            player.AddComponent<Catcher>();
            new GameObject("Manager").AddComponent<GameManager>().ball=prefab;
            EditorSceneManager.SaveScene(scene,Root+sceneName+".unity");
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Root+"Start.unity",true),new EditorBuildSettingsScene(Root+"Game.unity",true)};
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Root+"Start.unity");
    }
    static void Disk()
    {
        var disk=new Texture2D(96,96);
        for(int x=0;x<96;x++)for(int y=0;y<96;y++)
            disk.SetPixel(x,y,Vector2.Distance(new Vector2(x,y),new Vector2(47.5f,47.5f))<47?Color.white:Color.clear);
        disk.Apply();
        string path=Root+"Resources/Disk.png";
        File.WriteAllBytes(path,disk.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.SaveAndReimport();
    }
    static Material Surface(string name,Color color)
    {
        var m=new Material(Shader.Find("Unlit/Texture"));
        m.shader=Shader.Find(name=="Stars"?"Unlit/Texture":"Unlit/Color");
        if(name!="Stars")m.color=color;
        AssetDatabase.CreateAsset(m,Root+name+".mat");
        return m;
    }
    static void Plane(string name,Vector3 position,Vector3 size,Material surface)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name=name;o.transform.position=position;o.transform.localScale=size;
        o.GetComponent<Renderer>().sharedMaterial=surface;
    }
}
