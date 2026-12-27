using System.Collections.Generic;
using PadelSim.Gameplay;
using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Muestra la carga y el resultado del último golpe. Es una interfaz mínima de prueba.
    /// </summary>
    public class SwingHud : MonoBehaviour
    {
        private const float BarWidth = 200f;
        private const float BarHeight = 16f;

        // Por debajo de esto la falla casi no se nota, así que no la menciona.
        private const float VisibleError = 0.1f;

        [SerializeField] private PlayerView _player;

        private void OnGUI()
        {
            if (_player == null)
                return;

            GUI.Label(new Rect(20f, 80f, 500f, 25f), "Golpe: mantené Cuadrado o Enter para cargar y soltá para pegar.");

            // La barra verde es la fuerza; la roja, lo que se pasó de carga.
            DrawBar(110f, _player.Strength, Color.green);
            DrawBar(130f, _player.Overcharge, Color.red);

            GUI.Label(new Rect(20f, 150f, 500f, 25f), Describe(_player.LastResult, _player.LastErrors));
        }

        private static void DrawBar(float y, float fill, Color color)
        {
            Color previousColor = GUI.color;

            GUI.color = new Color(0f, 0f, 0f, 0.5f);
            GUI.DrawTexture(new Rect(20f, y, BarWidth, BarHeight), Texture2D.whiteTexture);
            GUI.color = color;
            GUI.DrawTexture(new Rect(20f, y, BarWidth * fill, BarHeight), Texture2D.whiteTexture);

            GUI.color = previousColor;
        }

        private static string Describe(SwingResult result, ContactErrors errors)
        {
            switch (result)
            {
                case SwingResult.Hit: return DescribeHit(errors);
                case SwingResult.TooEarly: return "Al aire: la pelota todavía no había llegado.";
                case SwingResult.TooLate: return "Tarde: la pelota ya había pasado.";
                default: return string.Empty;
            }
        }

        private static string DescribeHit(ContactErrors errors)
        {
            var causes = new List<string>();
            if (errors.Overcharge > VisibleError)
                causes.Add("sobrecargado");
            if (errors.Stretch > VisibleError)
                causes.Add("estirado");
            if (errors.Jam > VisibleError)
                causes.Add("muy encima");
            if (errors.Late > VisibleError)
                causes.Add("tarde");
            if (errors.Running > VisibleError)
                causes.Add("corriendo");

            return causes.Count == 0 ? "¡Perfecto!" : $"Golpe: {string.Join(", ", causes)}";
        }
    }
}
