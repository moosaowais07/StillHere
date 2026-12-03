using UnityEngine;

namespace GrayFields
{
    internal static class EnemyParticles
    {
        public static ParticleSystem CreateTrail(Transform enemy, Material material, bool storm)
        {
            ParticleSystem particles = Create(enemy.position, material, storm, false);
            particles.transform.SetParent(enemy, true);
            var emission = particles.emission;
            emission.rateOverTime = storm ? 22f : 12f;
            particles.Play();
            return particles;
        }

        public static void PlayBurst(Vector3 position, Material material, bool storm, bool defeated)
        {
            ParticleSystem particles = Create(position, material, storm, true);
            var emission = particles.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)(defeated ? 28 : 8)) });
            particles.Play();
        }

        private static ParticleSystem Create(Vector3 position, Material material, bool storm, bool burst)
        {
            GameObject effect = new GameObject(burst ? "Enemy Particle Burst" : "Enemy Particle Trail");
            effect.SetActive(false);
            effect.transform.position = position;
            ParticleSystem particles = effect.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = !burst;
            main.duration = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 64;
            main.stopAction = burst ? ParticleSystemStopAction.Destroy : ParticleSystemStopAction.None;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, storm ? 0.65f : 0.95f);
            main.startSize = storm
                ? new ParticleSystem.MinMaxCurve(0.10f, 0.25f)
                : new ParticleSystem.MinMaxCurve(0.27f, 0.60f);
            main.startSpeed = burst
                ? new ParticleSystem.MinMaxCurve(0.7f, 2.7f)
                : new ParticleSystem.MinMaxCurve(0.15f, 0.55f);
            main.gravityModifier = storm ? 0.24f : -0.04f;
            main.startColor = storm
                ? new Color(0.59f, 0.81f, 1f, burst ? 0.95f : 0.72f)
                : new Color(0.77f, 0.85f, 0.93f, burst ? 0.83f : 0.48f);

            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = storm ? 0.65f : 0.35f;

            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var emission = particles.emission;
            emission.rateOverTime = 0f;
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = -1;
            effect.SetActive(true);
            return particles;
        }
    }
}
