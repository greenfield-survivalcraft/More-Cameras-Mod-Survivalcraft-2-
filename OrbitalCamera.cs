using Engine;

namespace Game {
    public class OrbitalCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_orbitRadius = 8f;
        private float m_orbitSpeed = 0.5f;
        private float m_currentAngle = 0f;
        private float m_heightOffset = 2f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public OrbitalCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            m_currentAngle += m_orbitSpeed * dt;
            if (m_currentAngle > (float)System.Math.PI * 2f) {
                m_currentAngle -= (float)System.Math.PI * 2f;
            }
            
            // CORREGIDO: Usar System.Math en lugar de MathF
            float x = (float)System.Math.Sin(m_currentAngle) * m_orbitRadius;
            float z = (float)System.Math.Cos(m_currentAngle) * m_orbitRadius;
            
            Vector3 targetPoint = player.ComponentBody.Position + new Vector3(0f, m_heightOffset, 0f);
            Vector3 cameraPosition = targetPoint + new Vector3(x, 0f, z);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}