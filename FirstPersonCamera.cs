using Engine;

namespace Game {
    public class FirstPersonCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public FirstPersonCamera(GameWidget gameWidget) : base(gameWidget) { }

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
            Quaternion eyeRotation = player.ComponentCreatureModel.EyeRotation;
            Vector3 direction = Vector3.Transform(Vector3.UnitZ, eyeRotation);
            
            SetupPerspectiveCamera(targetPoint, direction, Vector3.UnitY);
        }
    }
}