using Engine;

namespace Game {
    public class CutAwayCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_cutDistance = 9f;
        private float m_cutAngle = 45f;
        private float m_currentAngle = 0f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public CutAwayCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            m_currentAngle += dt * 0.5f;
            float angleRad = MathUtils.DegToRad(m_cutAngle * (float)System.Math.Sin(m_currentAngle));
            
            Vector3 targetPoint = player.ComponentBody.Position;
            Vector3 cameraPosition = targetPoint + new Vector3(
                (float)System.Math.Sin(angleRad) * m_cutDistance,
                3f,
                (float)System.Math.Cos(angleRad) * m_cutDistance);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}