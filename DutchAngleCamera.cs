using Engine;

namespace Game {
    public class DutchAngleCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_dutchAngle = 0.3f;
        private float m_dutchSpeed = 0.5f;
        private float m_currentAngle = 0f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public DutchAngleCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 direction = targetPoint - m_fixedPosition;
            
            m_currentAngle += m_dutchSpeed * dt;
            float roll = (float)System.Math.Sin(m_currentAngle) * m_dutchAngle;
            
            Quaternion rollRotation = Quaternion.CreateFromAxisAngle(direction, roll);
            Vector3 upVector = Vector3.Transform(Vector3.UnitY, rollRotation);
            
            SetupPerspectiveCamera(m_fixedPosition, direction, upVector);
        }
    }
}