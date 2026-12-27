using PadelSim.Gameplay;
using UnityEngine;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Marca en el piso el lugar al que apuntó el jugador en su último golpe.
    /// </summary>
    public class AimMarker : MonoBehaviour
    {
        // Apenas sobre el piso, para que no se superponga con las líneas.
        private const float Height = 0.01f;

        [SerializeField] private PlayerView _player;
        [SerializeField] private Renderer _renderer;

        private void LateUpdate()
        {
            if (_player == null || _renderer == null)
                return;

            _renderer.enabled = _player.LastResult == SwingResult.Hit;
            transform.position = _player.LastTarget + Vector3.up * Height;
        }
    }
}
