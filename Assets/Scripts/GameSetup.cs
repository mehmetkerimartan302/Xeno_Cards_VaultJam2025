using UnityEngine;

public class GameSetup : MonoBehaviour
{
    [Header("Auto Setup")]
    public bool autoSetup = true;
    
    void Awake()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            ApplyWebPerformanceSettings();

        if (autoSetup)
            SetupGame();
    }

    void SetupGame()
    {
        if (SpaceEnvironment.Instance == null && FindAnyObjectByType<SpaceEnvironment>() == null)
        {
            GameObject spaceObj = new GameObject("SpaceEnvironment");
            spaceObj.AddComponent<SpaceEnvironment>();
        }
        
        if (BoardManager.Instance == null && FindAnyObjectByType<BoardManager>() == null)
        {
             GameObject boardObj = new GameObject("BoardManager_AUTO_CREATED");
             boardObj.transform.position = new Vector3(0, -0.478f, 0);
             boardObj.AddComponent<BoardManager>();
        }
        
        if (DeckManager.Instance == null && FindAnyObjectByType<DeckManager>() == null)
        {
            GameObject deckObj = new GameObject("DeckManager");
            deckObj.AddComponent<DeckManager>();
        }
        
        if (GameManager.Instance == null && FindAnyObjectByType<GameManager>() == null)
        {
            GameObject gameObj = new GameObject("GameManager");
            gameObj.AddComponent<GameManager>();
        }
        
        if (CombatManager.Instance == null && FindAnyObjectByType<CombatManager>() == null)
        {
            GameObject combatObj = new GameObject("CombatManager");
            combatObj.AddComponent<CombatManager>();
        }
        
        if (EnemyAI.Instance == null && FindAnyObjectByType<EnemyAI>() == null)
        {
            GameObject enemyObj = new GameObject("EnemyAI");
            enemyObj.AddComponent<EnemyAI>();
        }
        
        if (CellVisualManager.Instance == null && FindAnyObjectByType<CellVisualManager>() == null)
        {
            GameObject visualObj = new GameObject("CellVisualManager");
            visualObj.AddComponent<CellVisualManager>();
        }
        
        if (FindAnyObjectByType<CockpitLighting>() == null)
        {
            GameObject lightingObj = new GameObject("CockpitLighting");
            lightingObj.AddComponent<CockpitLighting>();
        }

        if (FindAnyObjectByType<AutoUISetup>() == null)
        {
            GameObject uiObj = new GameObject("AutoUISetup");
            uiObj.AddComponent<AutoUISetup>();
        }
        
        SetupCamera();
    }

    // Browsers run on a single thread with WebGL, so drop the costly extras the desktop build can afford:
    // MSAA, shadows and HDR. The page caps the canvas pixel ratio separately (see the WebGL build script).
    static void ApplyWebPerformanceSettings()
    {
        var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if (urp != null)
        {
            urp.msaaSampleCount = 1;
            urp.shadowDistance = 0f;
            urp.supportsHDR = false;
        }
        QualitySettings.shadows = ShadowQuality.Disable;
        Application.targetFrameRate = 60;
        
        foreach (var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
            light.shadows = LightShadows.None;
        
        new GameObject("WebQualityGovernor").AddComponent<WebQualityGovernor>();
    }

    void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 1.6f, -6.5f);
            cam.transform.rotation = Quaternion.Euler(12, 0, 0);
            cam.fieldOfView = 70;
            
            if (cam.GetComponent<CameraRig>() == null)
                cam.gameObject.AddComponent<CameraRig>();
        }
    }
}

