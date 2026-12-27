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

        [SerializeField] private PlayerView _player;

        private void OnGUI()
        {
            if (_player == null)
                return;

            GUI.Label(new Rect(20f, 80f, 500f, 25f), "Golpe: mantené Cuadrado o Enter para cargar y soltá para pegar.");

            // La barra verde es la fuerza; la roja, lo que se pasó de carga.
            DrawBar(110f, _player.Strength, Color.green);
            DrawBar(130f, _player.Overcharge, Color.red);

            GUI.Label(new Rect(20f, 150f, 500f, 25f), Describe(_player.LastResult));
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

        private static string Describe(SwingResult result)
        {
            switch (result)
            {
                case SwingResult.Hit: return "¡Golpe!";
                case SwingResult.TooEarly: return "Al aire: la pelota todavía no había llegado.";
                case SwingResult.TooLate: return "Tarde: la pelota ya había pasado.";
                default: return string.Empty;
            }
        }
    }
}
