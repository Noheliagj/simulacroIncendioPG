using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public static class ConfigurarBloque1
{
    const string RutaEscena = "Assets/Scenes/Escenario.unity";
    const string RutaPrefabExtintor = "Assets/Prefabs/Extintor.prefab";
    const string RutaPrefabFuego = "Assets/Prefabs/Fuego.prefab";
    const string RutaInputActions = "Assets/InputSystem_Actions.inputactions";
    const string RutaFuenteTMP = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    [MenuItem("Herramientas/Configurar Bloque 1")]
    public static void Ejecutar()
    {
        var scene = EditorSceneManager.OpenScene(RutaEscena, OpenSceneMode.Single);

        Material matExtintor = ObtenerOCrearMaterial("Assets/Materiales/Mat_Extintor.mat", new Color(0.82f, 0.08f, 0.08f));
        Material matMetal = ObtenerOCrearMaterial("Assets/Materiales/Mat_ExtintorMetal.mat", new Color(0.2f, 0.2f, 0.22f));
        Material matEspuma = ObtenerOCrearMaterialParticula("Assets/Materiales/Mat_Espuma.mat", new Color(0.95f, 0.97f, 1f, 0.85f));

        GameObject prefabExtintor = CrearOPrefabExtintor(matExtintor, matMetal);

        GameObject jugador = GameObject.Find("Jugador");
        GameObject camaraObj = GameObject.Find("Main Camera");
        GameObject hudObj = GameObject.Find("HUD");
        GameObject emergenciaObj = GameObject.Find("Emergencia");
        GestorEmergencia gestor = Object.FindFirstObjectByType<GestorEmergencia>();

        if (jugador == null || camaraObj == null || hudObj == null || gestor == null)
        {
            Debug.LogError("Faltan objetos base en la escena (Jugador, Main Camera, HUD o GestorEmergencia).");
            return;
        }

        TMP_FontAsset fuenteTMP = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(RutaFuenteTMP);
        InputActionAsset inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(RutaInputActions);
        InputActionReference refCrouch = ObtenerInputActionReference(inputAsset, "Player/Crouch");
        InputActionReference refInteract = ObtenerInputActionReference(inputAsset, "Player/Interact");
        InputActionReference refAttack = ObtenerInputActionReference(inputAsset, "Player/Attack");

        // 1. HUD: IndicadorAgachado, MensajeInteraccion, PanelExtintor
        GameObject indicadorAgachado = CrearOActualizarIndicadorAgachado(hudObj.transform, fuenteTMP);
        (GameObject contenedorInteraccion, TMP_Text textoInteraccion) = CrearOActualizarMensajeInteraccion(hudObj.transform, fuenteTMP);
        (GameObject panelExtintor, Slider barraCarga, TMP_Text textoPorcentaje) = CrearOActualizarPanelExtintor(hudObj.transform, fuenteTMP);

        // 2. Jugador: ControladorPrimeraPersona (agacharse)
        ControladorPrimeraPersona controladorPP = jugador.GetComponent<ControladorPrimeraPersona>();
        if (controladorPP != null)
        {
            SerializedObject soPP = new SerializedObject(controladorPP);
            soPP.FindProperty("accionAgacharse").objectReferenceValue = refCrouch;
            soPP.FindProperty("indicadorAgachado").objectReferenceValue = indicadorAgachado;
            soPP.ApplyModifiedPropertiesWithoutUndo();
        }

        // 3. Jugador: InteractorJugador
        InteractorJugador interactor = jugador.GetComponent<InteractorJugador>();
        if (interactor == null)
        {
            interactor = jugador.AddComponent<InteractorJugador>();
        }
        SerializedObject soInteractor = new SerializedObject(interactor);
        soInteractor.FindProperty("camara").objectReferenceValue = camaraObj.transform;
        soInteractor.FindProperty("distanciaInteraccion").floatValue = 3.5f;
        soInteractor.FindProperty("accionInteractuar").objectReferenceValue = refInteract;
        soInteractor.FindProperty("contenedorMensaje").objectReferenceValue = contenedorInteraccion;
        soInteractor.FindProperty("textoMensaje").objectReferenceValue = textoInteraccion;
        soInteractor.ApplyModifiedPropertiesWithoutUndo();

        // 4. Jugador / Main Camera: ExtintorEnMano + ControladorExtintor
        (GameObject modeloMano, ParticleSystem particulasEspuma) = CrearOActualizarExtintorEnMano(camaraObj.transform, matExtintor, matMetal, matEspuma);
        ControladorExtintor controladorExt = jugador.GetComponent<ControladorExtintor>();
        if (controladorExt == null)
        {
            controladorExt = jugador.AddComponent<ControladorExtintor>();
        }
        SerializedObject soExt = new SerializedObject(controladorExt);
        soExt.FindProperty("camara").objectReferenceValue = camaraObj.transform;
        soExt.FindProperty("controladorJugador").objectReferenceValue = controladorPP;
        soExt.FindProperty("modeloExtintorMano").objectReferenceValue = modeloMano;
        soExt.FindProperty("particulasEspuma").objectReferenceValue = particulasEspuma;
        soExt.FindProperty("accionDisparar").objectReferenceValue = refAttack;
        soExt.FindProperty("panelExtintor").objectReferenceValue = panelExtintor;
        soExt.FindProperty("barraCarga").objectReferenceValue = barraCarga;
        soExt.FindProperty("textoPorcentaje").objectReferenceValue = textoPorcentaje;
        soExt.ApplyModifiedPropertiesWithoutUndo();

        // 5. Colocar 2 extintores visibles en pasillos del Piso 1
        ColocarExtintorEnEscena(prefabExtintor, "Extintor_Pasillo_1", new Vector3(2.0f, 0.0f, 4.5f), Quaternion.Euler(0f, 35f, 0f));
        ColocarExtintorEnEscena(prefabExtintor, "Extintor_Pasillo_2", new Vector3(10.5f, 0.0f, 1.5f), Quaternion.Euler(0f, -45f, 0f));

        // 6. Colocar 2 focos pequeños de prueba en Piso 1 y registrarlos en GestorEmergencia
        Transform padreEmergencia = emergenciaObj != null ? emergenciaObj.transform : null;
        GameObject prefabFuego = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabFuego);
        if (prefabFuego != null)
        {
            Fuego fp1 = ColocarFuegoPequeno(prefabFuego, padreEmergencia, "Fuego_Pequeno_1", new Vector3(5.5f, 0f, 4.2f));
            Fuego fp2 = ColocarFuegoPequeno(prefabFuego, padreEmergencia, "Fuego_Pequeno_2", new Vector3(11.5f, 0f, 4.5f));
            RegistrarEventoEmergencia(gestor, fp1.Encender);
            RegistrarEventoEmergencia(gestor, fp2.Encender);
        }

        // 7. Zona de humo de prueba en Piso 1 para validar reducción de daño del 75% al agacharse
        ZonaHumo zonaHumo = ColocarZonaHumo(padreEmergencia, "ZonaHumo_Pasillo1", new Vector3(9f, 1.25f, 3f), new Vector3(4f, 2.5f, 4f));
        RegistrarEventoEmergencia(gestor, zonaHumo.Activar);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Bloque 1 configurado correctamente en Escenario.unity.");
    }

    static Material ObtenerOCrearMaterial(string ruta, Color color)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.color = color;
        AssetDatabase.CreateAsset(mat, ruta);
        return mat;
    }

    static Material ObtenerOCrearMaterialParticula(string ruta, Color color)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
            ?? Shader.Find("Particles/Standard Unlit")
            ?? Shader.Find("Universal Render Pipeline/Unlit");
        mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.color = color;
        AssetDatabase.CreateAsset(mat, ruta);
        return mat;
    }

    static GameObject CrearOPrefabExtintor(Material matRojo, Material matMetal)
    {
        GameObject existente = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabExtintor);
        if (existente != null) return existente;

        GameObject raiz = new GameObject("Extintor");
        ConstruirGeometriaExtintor(raiz.transform, matRojo, matMetal);

        BoxCollider col = raiz.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 0.35f, 0f);
        col.size = new Vector3(0.32f, 0.72f, 0.32f);

        raiz.AddComponent<ExtintorPickup>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(raiz, RutaPrefabExtintor);
        Object.DestroyImmediate(raiz);
        return prefab;
    }

    static void ConstruirGeometriaExtintor(Transform padre, Material matRojo, Material matMetal)
    {
        GameObject cuerpo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cuerpo.name = "Cuerpo";
        cuerpo.transform.SetParent(padre, false);
        cuerpo.transform.localPosition = new Vector3(0f, 0.28f, 0f);
        cuerpo.transform.localScale = new Vector3(0.18f, 0.28f, 0.18f);
        cuerpo.GetComponent<Renderer>().sharedMaterial = matRojo;
        Object.DestroyImmediate(cuerpo.GetComponent<Collider>());

        GameObject cuello = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cuello.name = "Valvula";
        cuello.transform.SetParent(padre, false);
        cuello.transform.localPosition = new Vector3(0f, 0.60f, 0f);
        cuello.transform.localScale = new Vector3(0.06f, 0.06f, 0.06f);
        cuello.GetComponent<Renderer>().sharedMaterial = matMetal;
        Object.DestroyImmediate(cuello.GetComponent<Collider>());

        GameObject boquilla = GameObject.CreatePrimitive(PrimitiveType.Cube);
        boquilla.name = "Boquilla";
        boquilla.transform.SetParent(padre, false);
        boquilla.transform.localPosition = new Vector3(0f, 0.58f, 0.10f);
        boquilla.transform.localScale = new Vector3(0.04f, 0.04f, 0.18f);
        boquilla.GetComponent<Renderer>().sharedMaterial = matMetal;
        Object.DestroyImmediate(boquilla.GetComponent<Collider>());
    }

    static InputActionReference ObtenerInputActionReference(InputActionAsset asset, string rutaAccion)
    {
        if (asset == null) return null;
        InputAction action = asset.FindAction(rutaAccion);
        if (action == null) return null;

        Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(RutaInputActions);
        foreach (Object obj in subAssets)
        {
            if (obj is InputActionReference iar && iar.action != null && iar.action.id == action.id)
            {
                return iar;
            }
        }
        return null;
    }

    static GameObject CrearOActualizarIndicadorAgachado(Transform hud, TMP_FontAsset fuente)
    {
        Transform existente = hud.Find("IndicadorAgachado");
        if (existente != null) return existente.gameObject;

        GameObject go = new GameObject("IndicadorAgachado", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(hud, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = new Vector2(30f, -90f);
        rt.sizeDelta = new Vector2(240f, 36f);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = "AGACHADO (C / Ctrl)";
        tmp.fontSize = 22f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(1f, 0.85f, 0.2f, 1f);
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.raycastTarget = false;
        if (fuente != null) tmp.font = fuente;

        go.SetActive(false);
        return go;
    }

    static (GameObject, TMP_Text) CrearOActualizarMensajeInteraccion(Transform hud, TMP_FontAsset fuente)
    {
        Transform existente = hud.Find("MensajeInteraccion");
        if (existente != null)
        {
            return (existente.gameObject, existente.GetComponentInChildren<TMP_Text>(true));
        }

        GameObject go = new GameObject("MensajeInteraccion", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(hud, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -60f);
        rt.sizeDelta = new Vector2(520f, 48f);

        Image bg = go.GetComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.65f);
        bg.raycastTarget = false;

        GameObject txtGo = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGo.transform.SetParent(go.transform, false);
        RectTransform txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
        tmp.text = "Presiona [E] para interactuar";
        tmp.fontSize = 24f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        if (fuente != null) tmp.font = fuente;

        go.SetActive(false);
        return (go, tmp);
    }

    static (GameObject, Slider, TMP_Text) CrearOActualizarPanelExtintor(Transform hud, TMP_FontAsset fuente)
    {
        Transform existente = hud.Find("PanelExtintor");
        if (existente != null)
        {
            return (
                existente.gameObject,
                existente.GetComponentInChildren<Slider>(true),
                existente.Find("Porcentaje")?.GetComponent<TMP_Text>()
            );
        }

        GameObject panel = new GameObject("PanelExtintor", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(hud, false);
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = new Vector2(1f, 0f);
        prt.anchorMax = new Vector2(1f, 0f);
        prt.pivot = new Vector2(1f, 0f);
        prt.anchoredPosition = new Vector2(-30f, 30f);
        prt.sizeDelta = new Vector2(280f, 70f);
        Image pbg = panel.GetComponent<Image>();
        pbg.color = new Color(0f, 0f, 0f, 0.55f);
        pbg.raycastTarget = false;

        GameObject tituloGo = new GameObject("Titulo", typeof(RectTransform), typeof(TextMeshProUGUI));
        tituloGo.transform.SetParent(panel.transform, false);
        RectTransform trt = tituloGo.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0f, 1f);
        trt.anchorMax = new Vector2(0.65f, 1f);
        trt.pivot = new Vector2(0f, 1f);
        trt.anchoredPosition = new Vector2(12f, -6f);
        trt.sizeDelta = new Vector2(0f, 26f);
        TextMeshProUGUI ttmp = tituloGo.GetComponent<TextMeshProUGUI>();
        ttmp.text = "EXTINTOR";
        ttmp.fontSize = 18f;
        ttmp.fontStyle = FontStyles.Bold;
        ttmp.color = Color.white;
        ttmp.raycastTarget = false;
        if (fuente != null) ttmp.font = fuente;

        GameObject pctGo = new GameObject("Porcentaje", typeof(RectTransform), typeof(TextMeshProUGUI));
        pctGo.transform.SetParent(panel.transform, false);
        RectTransform pctRt = pctGo.GetComponent<RectTransform>();
        pctRt.anchorMin = new Vector2(0.65f, 1f);
        pctRt.anchorMax = new Vector2(1f, 1f);
        pctRt.pivot = new Vector2(1f, 1f);
        pctRt.anchoredPosition = new Vector2(-12f, -6f);
        pctRt.sizeDelta = new Vector2(0f, 26f);
        TextMeshProUGUI pctTmp = pctGo.GetComponent<TextMeshProUGUI>();
        pctTmp.text = "100%";
        pctTmp.fontSize = 18f;
        pctTmp.fontStyle = FontStyles.Bold;
        pctTmp.alignment = TextAlignmentOptions.MidlineRight;
        pctTmp.color = Color.white;
        pctTmp.raycastTarget = false;
        if (fuente != null) pctTmp.font = fuente;

        GameObject sliderGo = new GameObject("BarraCarga", typeof(RectTransform), typeof(Slider));
        sliderGo.transform.SetParent(panel.transform, false);
        RectTransform srt = sliderGo.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0f, 0f);
        srt.anchorMax = new Vector2(1f, 0f);
        srt.pivot = new Vector2(0.5f, 0f);
        srt.anchoredPosition = new Vector2(0f, 12f);
        srt.sizeDelta = new Vector2(-24f, 18f);

        GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(sliderGo.transform, false);
        RectTransform bgrt = bgGo.GetComponent<RectTransform>();
        bgrt.anchorMin = Vector2.zero;
        bgrt.anchorMax = Vector2.one;
        bgrt.offsetMin = Vector2.zero;
        bgrt.offsetMax = Vector2.zero;
        bgGo.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fart = fillArea.GetComponent<RectTransform>();
        fart.anchorMin = Vector2.zero;
        fart.anchorMax = Vector2.one;
        fart.offsetMin = Vector2.zero;
        fart.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform frt = fill.GetComponent<RectTransform>();
        frt.anchorMin = Vector2.zero;
        frt.anchorMax = Vector2.one;
        frt.offsetMin = Vector2.zero;
        frt.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = new Color(0.25f, 0.8f, 1f, 1f);

        Slider slider = sliderGo.GetComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.fillRect = frt;
        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.value = 100f;

        panel.SetActive(false);
        return (panel, slider, pctTmp);
    }

    static (GameObject, ParticleSystem) CrearOActualizarExtintorEnMano(Transform camara, Material matRojo, Material matMetal, Material matEspuma)
    {
        Transform existente = camara.Find("ExtintorEnMano");
        if (existente != null)
        {
            return (existente.gameObject, existente.GetComponentInChildren<ParticleSystem>(true));
        }

        GameObject mano = new GameObject("ExtintorEnMano");
        mano.transform.SetParent(camara, false);
        mano.transform.localPosition = new Vector3(0.32f, -0.35f, 0.55f);
        mano.transform.localRotation = Quaternion.Euler(0f, -8f, 0f);
        mano.transform.localScale = Vector3.one * 0.65f;
        ConstruirGeometriaExtintor(mano.transform, matRojo, matMetal);

        GameObject psGo = new GameObject("EspumaParticulas");
        psGo.transform.SetParent(mano.transform, false);
        psGo.transform.localPosition = new Vector3(0f, 0.58f, 0.22f);
        psGo.transform.localRotation = Quaternion.identity;

        ParticleSystem ps = psGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.playOnAwake = false;
        main.startLifetime = 0.45f;
        main.startSpeed = 9f;
        main.startSize = 0.22f;
        main.startColor = new Color(0.95f, 0.98f, 1f, 0.85f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 80f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 10f;
        shape.radius = 0.04f;

        var psRenderer = psGo.GetComponent<ParticleSystemRenderer>();
        psRenderer.sharedMaterial = matEspuma;

        mano.SetActive(false);
        return (mano, ps);
    }

    static void ColocarExtintorEnEscena(GameObject prefab, string nombre, Vector3 pos, Quaternion rot)
    {
        if (GameObject.Find(nombre) != null) return;
        GameObject instancia = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instancia.name = nombre;
        instancia.transform.position = pos;
        instancia.transform.rotation = rot;
    }

    static Fuego ColocarFuegoPequeno(GameObject prefabFuego, Transform padre, string nombre, Vector3 pos)
    {
        GameObject existente = GameObject.Find(nombre);
        if (existente != null) return existente.GetComponent<Fuego>();

        GameObject instancia = (GameObject)PrefabUtility.InstantiatePrefab(prefabFuego, padre);
        instancia.name = nombre;
        instancia.transform.position = pos;
        instancia.transform.localScale = Vector3.one * 0.6f;

        Fuego fuego = instancia.GetComponent<Fuego>();
        SerializedObject so = new SerializedObject(fuego);
        so.FindProperty("esFuegoPequeno").boolValue = true;
        so.FindProperty("segundosParaApagar").floatValue = 1.5f;
        so.ApplyModifiedPropertiesWithoutUndo();
        return fuego;
    }

    static ZonaHumo ColocarZonaHumo(Transform padre, string nombre, Vector3 pos, Vector3 tamano)
    {
        GameObject existente = GameObject.Find(nombre);
        if (existente != null) return existente.GetComponent<ZonaHumo>();

        GameObject go = new GameObject(nombre);
        if (padre != null) go.transform.SetParent(padre, false);
        go.transform.position = pos;

        BoxCollider col = go.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = tamano;

        return go.AddComponent<ZonaHumo>();
    }

    static void RegistrarEventoEmergencia(GestorEmergencia gestor, UnityEngine.Events.UnityAction accion)
    {
        SerializedObject so = new SerializedObject(gestor);
        SerializedProperty calls = so.FindProperty("alIniciarEmergencia.m_PersistentCalls.m_Calls");
        Object targetObj = accion.Target as Object;
        string methodName = accion.Method.Name;

        for (int i = 0; i < calls.arraySize; i++)
        {
            var call = calls.GetArrayElementAtIndex(i);
            if (call.FindPropertyRelative("m_Target").objectReferenceValue == targetObj
                && call.FindPropertyRelative("m_MethodName").stringValue == methodName)
            {
                return;
            }
        }

        // Usa UnityEventTools via SerializedObject
        var field = typeof(GestorEmergencia).GetField("alIniciarEmergencia", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var unityEvent = field.GetValue(gestor) as UnityEngine.Events.UnityEvent;
        UnityEventTools.AddPersistentListener(unityEvent, accion);
        EditorUtility.SetDirty(gestor);
    }
}
