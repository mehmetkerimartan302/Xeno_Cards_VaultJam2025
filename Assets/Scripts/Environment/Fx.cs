using UnityEngine;

// One-shot particle effects built in code (sparks, glow puffs, shockwave rings), shared by combat and the laser.
public static class Fx
{
    public static ParticleSystem Create(string name, Vector3 position, Texture2D texture)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.playOnAwake = false;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.rateOverTime = 0f;

        var renderer = obj.GetComponent<ParticleSystemRenderer>();
        renderer.material = GameStyle.CreateParticleMaterial(texture);
        // Card sprites are transparent too; a high sorting order keeps effects on top of them.
        renderer.sortingOrder = 50;
        return ps;
    }

    static ParticleSystem.MinMaxCurve ShrinkOut()
    {
        return new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
    }

    static Gradient FadeGradient()
    {
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                         new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        return gradient;
    }

    public static void Sparks(Vector3 position, int count, float speedMin, float speedMax, float sizeMin, float sizeMax,
        Color colorA, Color colorB, float gravity, float lifeMin, float lifeMax, bool streaks, float spawnRadius = 0.1f)
    {
        ParticleSystem burst = Create("Sparks", position, GameStyle.SoftDotTexture);

        var main = burst.main;
        main.duration = lifeMax;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
        main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
        main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
        main.gravityModifier = gravity;
        main.maxParticles = Mathf.Max(count, 1000);

        burst.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

        var shape = burst.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = spawnRadius;

        var size = burst.sizeOverLifetime;
        size.enabled = true;
        size.size = ShrinkOut();

        var drag = burst.limitVelocityOverLifetime;
        drag.enabled = true;
        drag.drag = 3f;

        if (streaks)
        {
            // Stretch each spark along its velocity so it reads as a streak of light.
            var renderer = burst.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.06f;
            renderer.lengthScale = 1.5f;
        }

        burst.Play();
    }

    public static void Glow(Vector3 position, Color color, float size, float lifetime = 0.3f)
    {
        ParticleSystem glow = Create("Glow", position, GameStyle.SoftDotTexture);
        var main = glow.main;
        main.duration = lifetime;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startSize = size;
        main.startColor = new Color(color.r, color.g, color.b, 0.75f);
        glow.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 2) });

        var fade = glow.colorOverLifetime;
        fade.enabled = true;
        fade.color = FadeGradient();
        glow.Play();
    }

    public static void Ring(Vector3 position, Color color, float size, float lifetime = 0.35f)
    {
        ParticleSystem ring = Create("Shockwave", position, GameStyle.RingTexture);
        var main = ring.main;
        main.duration = lifetime;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startSize = size;
        main.startColor = color;
        ring.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });

        var grow = ring.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.15f, 1f, 1f));

        var fade = ring.colorOverLifetime;
        fade.enabled = true;
        fade.color = FadeGradient();
        ring.Play();
    }
}
