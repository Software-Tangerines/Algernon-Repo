using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/*
F5 Edit Mode tests added for the pause work and the DistortionTrap prefab.

These live in an Editor folder, so Unity's Test Runner lists them under Edit Mode and they are
never included in a player build.

Why the pause tests exist: when F1 pauses, ViewDirector.SetPaused(true) makes F5 pass 0 seconds to
its CameraRig and DistortionScheduler every frame. "Paused" therefore means "Tick(0) changes nothing".
If a teammate changes how pause or the per-frame tick works, these fail and say what moved.
*/
public class F5PauseTests
{
    [Test]
    public void Rotation_RampsBetweenTiltsAlongTheShorterArc()
    {
        var pipeline = new ViewEffectPipeline();
        var scheduler = new DistortionScheduler(pipeline, rampSeconds: 1f);
        scheduler.Apply(DistortionID.Rotation, 0.125f);
        scheduler.Tick(0.125f);

        scheduler.Apply(DistortionID.Rotation, 0.875f);
        scheduler.Tick(0.125f);

        Assert.That(
            pipeline.Find(DistortionID.Rotation).Current,
            Is.EqualTo(0f).Within(1e-4f));

        scheduler.Tick(0.125f);
        Assert.That(
            pipeline.Find(DistortionID.Rotation).Current,
            Is.EqualTo(0.875f).Within(1e-4f));
    }

    // While time is frozen the schedule clock and the ramps must not move at all.
    [Test]
    public void Paused_ScheduleClockAndRampsDoNotAdvance()
    {
        var pipeline = new ViewEffectPipeline();
        var scheduler = new DistortionScheduler(pipeline, rampSeconds: 1f);
        scheduler.Apply(DistortionID.Desaturation, 1f);
        scheduler.Tick(0.25f);                                   // a quarter of the way through its ramp

        float clock = scheduler.Clock;
        float current = pipeline.Find(DistortionID.Desaturation).Current;

        for (int frame = 0; frame < 120; frame++) scheduler.Tick(0f);   // 2 seconds' worth of paused frames

        Assert.AreEqual(clock, scheduler.Clock, "schedule clock moved while paused");
        Assert.AreEqual(current, pipeline.Find(DistortionID.Desaturation).Current, "ramp moved while paused");
    }

    // While time is frozen an active screen shake must hold its offset, not keep jittering.
    [Test]
    public void Paused_ShakeHoldsStill()
    {
        var rig = new CameraRig(Vector2.zero, 5f);
        rig.Shake(1f, 5f);                                       // big, long shake
        rig.Tick(1f / 60f);                                      // one live frame, so the shake is running
        Vector2 frozen = rig.ShakeOffset;

        for (int frame = 0; frame < 30; frame++)
        {
            rig.Tick(0f);                                        // paused frame
            Assert.AreEqual(frozen, rig.ShakeOffset, $"shake offset changed on paused frame {frame}");
        }
    }
}

public class DistortionTrapPrefabTests
{
    private const string PrefabPath = "Assets/prefabs/TL4_Xavier/DistortionTrap.prefab";

    // Guards the prefab itself: if someone deletes the sprite, the script, or un-ticks Is Trigger, this fails.
    [Test]
    public void Prefab_HasSpriteScriptAndTriggerCollider()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        Assert.IsNotNull(prefab, "prefab not found at " + PrefabPath);

        var renderer = prefab.GetComponent<SpriteRenderer>();
        Assert.IsNotNull(renderer, "no SpriteRenderer");
        Assert.IsNotNull(renderer.sprite, "sprite reference is missing");

        var trap = prefab.GetComponent<DistortionTrap>();
        Assert.IsNotNull(trap, "DistortionTrap script is missing");
        Assert.AreEqual(DistortionID.Mirror, trap.distortion);
        Assert.Greater(trap.seconds, 0f);

        var box = prefab.GetComponent<Collider2D>();
        Assert.IsNotNull(box, "no Collider2D");
        Assert.IsTrue(box.isTrigger, "collider must be a trigger so the mouse can walk through");
    }
}
