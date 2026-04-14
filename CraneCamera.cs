using Engine;

namespace Game {
    public class CraneCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_craneHeight = 15f;
        private float m_craneRadius = 12f;
        private float m_craneSpeed = 0.3f;
        private float m_currentAngle = 0f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public CraneCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            m_currentAngle += m_craneSpeed * dt;
            if (m_currentAngle > (float)System.Math.PI * 2f) {
                m_currentAngle -= (float)System.Math.PI * 2f;
            }
            
            float x = (float)System.Math.Sin(m_currentAngle) * m_craneRadius;
            float z = (float)System.Math.Cos(m_currentAngle) * m_craneRadius;
            
            Vector3 targetPoint = player.ComponentBody.Position;
            Vector3 cameraPosition = new Vector3(targetPoint.X + x, targetPoint.Y + m_craneHeight, targetPoint.Z + z);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}