using PadelSim.Simulation;
using UnityEngine;

namespace PadelSim.Gameplay
{
    /// <summary>
    /// Busca el ángulo con el que tiene que salir la pelota para picar en un lugar. Nunca cambia la velocidad:
    /// si con esa fuerza no se puede, la pelota sale igual de fuerte y termina donde la lleve la física.
    /// </summary>
    public static class ShotSolver
    {
        private const float DeltaTime = 1f / 200f;
        private const float MaxFlightTime = 5f;
        private const int SearchSteps = 14;

        // Con más inclinación que esta, la pelota ya no llega más lejos.
        private const float LongestShotAngle = 40f;

        // Más arriba sería un globo, que va a ser un golpe aparte.
        private const float MaxAngle = 55f;

        // Espacio entre el centro de la pelota y el borde de la red para considerar que pasa.
        private const float NetMargin = 0.05f;

        /// <summary>Calcula la velocidad de salida para que la pelota pique en un punto.</summary>
        /// <param name="from">Desde dónde sale la pelota.</param>
        /// <param name="target">Punto del piso al que se apunta.</param>
        /// <param name="speed">Rapidez del golpe, en m/s. El resultado siempre la respeta.</param>
        /// <param name="ball">Propiedades físicas de la pelota.</param>
        public static Vector3 Solve(Vector3 from, Vector3 target, float speed, BallParameters ball)
        {
            Vector3 toTarget = target - from;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            var shot = new Shot(from, toTarget.normalized, speed, ball);

            // Demasiado suave para llegar: sale con el ángulo que más lejos la lleva.
            if (shot.Fly(LongestShotAngle).Distance < distance)
                return shot.GetVelocity(LongestShotAngle);

            // En línea recta al destino siempre queda corta, porque la gravedad la baja antes.
            float straightAngle = Mathf.Atan2(ball.Radius - from.y, distance) * Mathf.Rad2Deg;
            float lowAngle = FindAngle(shot, distance, straightAngle, LongestShotAngle);
            if (shot.Fly(lowAngle).ClearsNet)
                return shot.GetVelocity(lowAngle);

            // El tiro bajo da en la red. Si hay uno más alto que también pica en el destino, sale por ahí.
            if (shot.Fly(MaxAngle).Distance <= distance)
            {
                float highAngle = FindAngle(shot, distance, MaxAngle, LongestShotAngle);
                if (shot.Fly(highAngle).ClearsNet)
                    return shot.GetVelocity(highAngle);
            }

            // Demasiado fuerte para ese destino: gana la fuerza.
            return shot.GetVelocity(lowAngle);
        }

        // Búsqueda binaria: prueba el ángulo del medio y se queda con la mitad donde está la solución.
        private static float FindAngle(Shot shot, float distance, float shortAngle, float longAngle)
        {
            for (int i = 0; i < SearchSteps; i++)
            {
                float middle = (shortAngle + longAngle) * 0.5f;
                if (shot.Fly(middle).Distance < distance)
                    shortAngle = middle;
                else
                    longAngle = middle;
            }

            return (shortAngle + longAngle) * 0.5f;
        }

        // Un golpe con todo definido menos el ángulo.
        private readonly struct Shot
        {
            private readonly Vector3 _from;
            private readonly Vector3 _direction;
            private readonly float _speed;
            private readonly BallParameters _ball;

            public Shot(Vector3 from, Vector3 direction, float speed, BallParameters ball)
            {
                _from = from;
                _direction = direction;
                _speed = speed;
                _ball = ball;
            }

            public Vector3 GetVelocity(float angle)
            {
                float radians = angle * Mathf.Deg2Rad;

                return (_direction * Mathf.Cos(radians) + Vector3.up * Mathf.Sin(radians)) * _speed;
            }

            // Simula el vuelo libre, sin paredes ni red, hasta que toca el piso.
            public Flight Fly(float angle)
            {
                var state = new BallState(_from, GetVelocity(angle), Vector3.zero);
                bool clearsNet = true;

                for (float time = 0f; time < MaxFlightTime && state.Position.y > _ball.Radius; time += DeltaTime)
                {
                    BallState next = BallSimulator.Step(state, _ball, DeltaTime);

                    bool crossesNet = state.Position.z * next.Position.z <= 0f && state.Position.z != next.Position.z;
                    if (crossesNet && next.Position.y < CourtDimensions.NetHeightAt(next.Position.x) + NetMargin)
                        clearsNet = false;

                    state = next;
                }

                Vector3 travelled = state.Position - _from;
                travelled.y = 0f;

                return new Flight(travelled.magnitude, clearsNet);
            }
        }

        private readonly struct Flight
        {
            public readonly float Distance;
            public readonly bool ClearsNet;

            public Flight(float distance, bool clearsNet)
            {
                Distance = distance;
                ClearsNet = clearsNet;
            }
        }
    }
}
