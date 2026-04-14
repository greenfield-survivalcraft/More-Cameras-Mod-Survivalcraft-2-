using Engine;

namespace Game {
    public class DroneCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_droneHeight = 8f;
        private float m_droneDistance = 6f;
        private float m_droneSpeed = 2f;
        private Vector3 m_currentDronePosition;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public DroneCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            m_currentDronePosition = m_fixedPosition;
            SetupPerspectiveCamera(m_currentDronePosition, previousCamera.ViewDirection, Vector3.UnitY);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentBody.Position + new Vector3(0f, 2f, 0f);
            
            // CORREGIDO: Usar System.Math y Time.RealTime
            double angle = System.Math.Sin(Time.RealTime * 0.5f) * 0.5f;
            float xOffset = (float)System.Math.Sin(angle) * 2f;
            float zOffset = (float)System.Math.Cos(angle) * 2f;
            
            Vector3 desiredPosition = targetPoint + new Vector3(xOffset + m_droneDistance, m_droneHeight, zOffset);
            
            float factor = MathUtils.Saturate(m_droneSpeed * dt);
            m_currentDronePosition = Vector3.Lerp(m_currentDronePosition, desiredPosition, factor);
            
            Vector3 direction = targetPoint - m_currentDronePosition;
            
            SetupPerspectiveCamera(m_currentDronePosition, direction, Vector3.UnitY);
        }
    }
}