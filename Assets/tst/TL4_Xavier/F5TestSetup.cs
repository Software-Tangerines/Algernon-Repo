using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/*
F5 test scene helper (TestMVP scene only, NOT part of the game).

Does what F1 will do once Breana wires F5 in, so every F5 feature can be seen in the MVP:
  Awake: puts a ViewDirector on the player's camera and gives it a demo schedule.
  Start: frames the maze (union of all TilemapRenderers) so the fog grid and minimap exist.
The demo schedule runs automatically.
*/
public class F5TestSetup : MonoBehaviour
{
    [Tooltip("Used only if no TilemapRenderer is found in the scene.")]
    public Bounds fallbackMazeBounds = new Bounds(new Vector3(4.5f, 4.5f, 0f), new Vector3(10f, 10f, 0f));

    [Tooltip("Run the demo schedule (fog at 0 s, then desaturate, rotate, mirror, then back to normal).")]
    public bool playDemoSchedule = true;

    private ViewDirector vd;

    void Awake()
    {
        var cam = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        if (cam == null) { Debug.LogError("[F5 test] No camera in the scene."); enabled = false; return; }

        vd = cam.GetComponent<ViewDirector>();
        if (vd == null) vd = cam.gameObject.AddComponent<ViewDirector>();   // its Awake runs right here

        // Test scene only: keep the camera's own zoom (same as the MVP) instead of zooming out to the whole maze.
        vd.fixedZoom = cam.orthographicSize;

        if (playDemoSchedule)
        {
            var demo = new LevelSchedule();
            demo.entries.Add(new ScheduleEntry { startTime = 0f,  id = DistortionID.Fog,          intensity = 1f });
            demo.entries.Add(new ScheduleEntry { startTime = 3f,  id = DistortionID.Desaturation, intensity = 0.7f });
            demo.entries.Add(new ScheduleEntry { startTime = 6f,  id = DistortionID.Rotation,     intensity = 0.125f });
            demo.entries.Add(new ScheduleEntry { startTime = 9f,  id = DistortionID.Mirror,       intensity = 1f });
            demo.entries.Add(new ScheduleEntry { startTime = 14f, id = DistortionID.Desaturation, intensity = 0f });
            demo.entries.Add(new ScheduleEntry { startTime = 14f, id = DistortionID.Rotation,     intensity = 0f });
            demo.entries.Add(new ScheduleEntry { startTime = 14f, id = DistortionID.Mirror,       intensity = 0f });
            vd.levelSchedules = new List<LevelSchedule> { demo };
            vd.LoadSchedule(0);
        }
    }

    void Start()
    {
        if (vd == null) return;
        vd.FrameMaze(MazeBounds());
    }

    private Bounds MazeBounds()
    {
        var tilemaps = FindObjectsByType<TilemapRenderer>();
        if (tilemaps.Length == 0)
        {
            Debug.LogWarning("[F5 test] No TilemapRenderer found; using fallbackMazeBounds.");
            return fallbackMazeBounds;
        }
        Bounds b = tilemaps[0].bounds;
        for (int i = 1; i < tilemaps.Length; i++) b.Encapsulate(tilemaps[i].bounds);
        Debug.Log($"[F5 test] Framing maze bounds {b}");
        return b;
    }

}
