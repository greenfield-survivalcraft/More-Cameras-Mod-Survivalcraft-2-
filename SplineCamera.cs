using Engine;

namespace Game {
    public class SplineCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private Vector3[] m_splinePoints;
        private int m_currentPoint = 0;
        private float m_splineProgress = 0f;
        private float m_splineSpeed = 0.3f;

        public SplineCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            
            m_splinePoints = new Vector3[4];
            SetupSplinePoints();
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }
        
        private void SetupSplinePoints() {
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 center = player.ComponentBody.Position;
            m_splinePoints[0] = center + new Vector3(8f, 3f, 0f);
            m_splinePoints[1] = center + new Vector3(0f, 5f, 8f);
            m_splinePoints[2] = center + new Vector3(-8f, 3f, 0f);
            m_splinePoints[3] = center + new Vector3(0f, 2f, -8f);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            m_splineProgress += m_splineSpeed * dt;
            if (m_splineProgress >= 1f) {
                m_splineProgress -= 1f;
                m_currentPoint = (m_currentPoint + 1) % 4;
                SetupSplinePoints();
            }
            
            int p0 = m_currentPoint;
            int p1 = (m_currentPoint + 1) % 4;
            int p2 = (m_currentPoint + 2) % 4;
            int p3 = (m_currentPoint + 3) % 4;
            
            Vector3 cameraPosition = Vector3.CatmullRom(
                m_splinePoints[p0], m_splinePoints[p1], 
                m_splinePoints[p2], m_splinePoints[p3], m_splineProgress);
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}