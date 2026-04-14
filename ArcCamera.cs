using Engine;

namespace Game {
    public class ArcCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_arcRadius = 10f;
        private float m_arcHeight = 3f;
        private float m_arcSpeed = 0.8f;
        private float m_currentAngle = 0f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public ArcCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            m_currentAngle += m_arcSpeed * dt;
            if (m_currentAngle > (float)System.Math.PI * 2f) {
                m_currentAngle -= (float)System.Math.PI * 2f;
            }
            
            float x = (float)System.Math.Sin(m_currentAngle) * m_arcRadius;
            float z = (float)System.Math.Cos(m_currentAngle) * m_arcRadius;
            float y = m_arcHeight + (float)System.Math.Sin(m_currentAngle * 2f) * 1f;
            
            Vector3 targetPoint = player.ComponentBody.Position;
            Vector3 cameraPosition = new Vector3(targetPoint.X + x, targetPoint.Y + y, targetPoint.Z + z);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}