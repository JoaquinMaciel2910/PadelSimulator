using System.Collections.Generic;
using UnityEngine;

namespace PadelSim.Simulation
{
    /// <summary>
    /// Avanza la pelota dentro de la cancha: combina el vuelo con los rebotes contra los paneles.
    /// Usa colisión continua, así que la pelota no atraviesa paneles aunque vaya muy rápido.
    /// </summary>
    public static class CourtSimulator
    {
        // En una esquina la pelota puede tocar hasta tres superficies en un mismo paso.
        private const int MaxBouncesPerStep = 4;

        /// <param name="state">Estado al comienzo del paso.</param>
        /// <param name="ball">Propiedades físicas de la pelota.</param>
        /// <param name="panels">Superficies de la cancha, incluido el piso.</param>
        /// <param name="deltaTime">Duración del paso, en segundos.</param>
        public static BallState Step(
            BallState state, BallParameters ball, IReadOnlyList<CourtPanel> panels, float deltaTime)
        {
            float remainingTime = deltaTime;

            for (int i = 0; i < MaxBouncesPerStep; i++)
            {
                BallState next = BallSimulator.Step(state, ball, remainingTime);
                if (!TryGetFirstContact(state.Position, next.Position, ball, panels, out PanelContact contact))
                    return next;

                // Vuela hasta el choque, rebota y sigue con el tiempo que le queda.
                float timeToContact = contact.Fraction * remainingTime;
                state = Bounce(BallSimulator.Step(state, ball, timeToContact), ball, contact);
                remainingTime -= timeToContact;
            }

            return StepResting(state, ball, panels, remainingTime);
        }

        // Con varios choques posibles, vale el que ocurre antes.
        private static bool TryGetFirstContact(
            Vector3 from, Vector3 to, BallParameters ball, IReadOnlyList<CourtPanel> panels, out PanelContact first)
        {
            first = default;
            bool hasContact = false;

            for (int i = 0; i < panels.Count; i++)
            {
                if (!panels[i].TryGetContact(from, to, ball.Radius, out PanelContact contact))
                    continue;

                if (!hasContact || contact.Fraction < first.Fraction)
                {
                    first = contact;
                    hasContact = true;
                }
            }

            return hasContact;
        }

        // Una pelota apoyada o rodando choca sin parar y nunca consumiría el paso.
        // En ese caso avanza de una vez y se la vuelve a apoyar en cada panel que haya cruzado.
        private static BallState StepResting(
            BallState state, BallParameters ball, IReadOnlyList<CourtPanel> panels, float deltaTime)
        {
            BallState next = BallSimulator.Step(state, ball, deltaTime);

            for (int i = 0; i < panels.Count; i++)
            {
                if (panels[i].TryGetContact(state.Position, next.Position, ball.Radius, out PanelContact contact))
                    next = Bounce(next, ball, contact);
            }

            return next;
        }

        private static BallState Bounce(BallState state, BallParameters ball, PanelContact contact)
        {
            SurfaceParameters surface = contact.Panel.Surface;
            Vector3 bounceNormal = contact.Panel.GetBounceNormal(state.Position, contact.Normal);
            BallState bounced = BallBounce.Bounce(state, ball, bounceNormal, surface);

            // En un golpe rasante contra una superficie irregular, la pelota puede seguir yendo hacia el panel.
            if (Vector3.Dot(bounced.Velocity, contact.Normal) < 0f)
                bounced = BallBounce.Bounce(bounced, ball, contact.Normal, surface);

            Vector3 position = contact.Panel.PlaceOnSurface(state.Position, contact.Normal, ball.Radius);

            return new BallState(position, bounced.Velocity, bounced.AngularVelocity);
        }
    }
}
