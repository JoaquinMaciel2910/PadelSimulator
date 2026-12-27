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
        private const float NetBandHeight = 0.05f;
        private const int NetSegmentCount = 20;

        [SerializeField] private Material _floorMaterial;
        [SerializeField] private Material _glassMaterial;
        [SerializeField] private Material _lineMaterial;
        [SerializeField] private Material _netMaterial;
        [SerializeField] private Material _fenceMaterial;

        private void Awake()
        {
            foreach (CourtPanel panel in CourtLayout.Panels)
            {
                if (panel is CourtNet)
                    CreateNet();
                else
                    CreatePanel(panel);
            }

            CreateLines();
        }

        private void CreatePanel(CourtPanel panel)
        {
            // Se dibuja del lado de afuera, para que la cara interior coincida con la superficie de choque.
            Vector3 position = panel.Center - panel.Normal * (PanelThickness / 2f);
            var rotation = Quaternion.LookRotation(panel.Normal, panel.HeightAxis);
            var size = new Vector3(panel.Width, panel.Height, PanelThickness);

            if (panel is CourtFence)
                CreateBox("Fence", position, rotation, size, _fenceMaterial);
            else if (panel.Surface == SurfaceParameters.Glass)
                CreateBox("Glass", position, rotation, size, _glassMaterial);
            else
                CreateBox("Floor", position, rotation, size, _floorMaterial);
        }

        // La red se arma con tramos angostos, cada uno con su altura, y una banda blanca arriba.
        private void CreateNet()
        {
            const float segmentWidth = CourtDimensions.Width / NetSegmentCount;

            for (int i = 0; i < NetSegmentCount; i++)
            {
                float x = -CourtDimensions.HalfWidth + (i + 0.5f) * segmentWidth;
                float meshHeight = CourtDimensions.NetHeightAt(x) - NetBandHeight;

                CreateBox(
                    "Net", new Vector3(x, meshHeight / 2f, 0f), Quaternion.identity,
                    new Vector3(segmentWidth, meshHeight, PanelThickness), _netMaterial);
                CreateBox(
                    "Net Band", new Vector3(x, meshHeight + NetBandHeight / 2f, 0f), Quaternion.identity,
                    new Vector3(segmentWidth, NetBandHeight, PanelThickness), _lineMaterial);
            }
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
