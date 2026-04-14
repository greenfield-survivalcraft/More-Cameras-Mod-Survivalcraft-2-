using Engine;

namespace Game {
    public class BirdseyeCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_birdHeight = 25f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public BirdseyeCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentBody.Position;
            Vector3 cameraPosition = new Vector3(targetPoint.X, targetPoint.Y + m_birdHeight, targetPoint.Z);
            Vector3 direction = -Vector3.UnitY;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitZ);
        }
    }
}