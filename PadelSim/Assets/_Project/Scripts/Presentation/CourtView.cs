using PadelSim.Simulation;
using UnityEngine;
using UnityEngine.Rendering;

namespace PadelSim.Presentation
{
    /// <summary>
    /// Dibuja la cancha al iniciar, con las mismas superficies que usa la simulación.
    /// </summary>
    public class CourtView : MonoBehaviour
    {
        private const float PanelThickness = 0.012f;
        private const float LineThickness = 0.002f;

        [SerializeField] private Material _floorMaterial;
        [SerializeField] private Material _glassMaterial;
        [SerializeField] private Material _lineMaterial;

        private void Awake()
        {
            foreach (CourtPanel panel in CourtLayout.Panels)
                CreatePanel(panel);

            CreateLines();
        }

        private void CreatePanel(CourtPanel panel)
        {
            bool isGlass = panel.Surface == SurfaceParameters.Glass;

            // Se dibuja del lado de afuera, para que la cara interior coincida con la superficie de choque.
            Vector3 position = panel.Center - panel.Normal * (PanelThickness / 2f);
            var rotation = Quaternion.LookRotation(panel.Normal, panel.HeightAxis);
            var size = new Vector3(panel.Width, panel.Height, PanelThickness);

            CreateBox(isGlass ? "Glass" : "Floor", position, rotation, size, isGlass ? _glassMaterial : _floorMaterial);
        }

        private void CreateLines()
        {
            float serviceZ = CourtDimensions.ServiceLineDistanceFromNet;
            float centerLineLength = 2f * (serviceZ + CourtDimensions.CenterLineOvershoot);

            CreateLine(new Vector3(0f, 0f, serviceZ), CourtDimensions.Width, CourtDimensions.LineWidth);
            CreateLine(new Vector3(0f, 0f, -serviceZ), CourtDimensions.Width, CourtDimensions.LineWidth);
            CreateLine(Vector3.zero, CourtDimensions.LineWidth, centerLineLength);
        }

        private void CreateLine(Vector3 position, float sizeX, float sizeZ)
        {
            CreateBox("Line", position, Quaternion.identity, new Vector3(sizeX, LineThickness, sizeZ), _lineMaterial);
        }

        private void CreateBox(string boxName, Vector3 position, Quaternion rotation, Vector3 size, Material material)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = boxName;
            box.transform.SetParent(transform);
            box.transform.SetPositionAndRotation(position, rotation);
            box.transform.localScale = size;

            // Los choques los calcula nuestra simulación, no la física de Unity.
            Destroy(box.GetComponent<Collider>());

            var boxRenderer = box.GetComponent<MeshRenderer>();
            boxRenderer.shadowCastingMode = ShadowCastingMode.Off;
            if (material != null)
                boxRenderer.sharedMaterial = material;
        }
    }
}
