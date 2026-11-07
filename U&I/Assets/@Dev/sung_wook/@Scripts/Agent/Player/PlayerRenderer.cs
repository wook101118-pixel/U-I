namespace sung_wook
{
    public class PlayerRenderer : AbstractAgentRenderer
    {
        protected override void Awake()
        {
            base.Awake();
        }

        public override void FlipX(AbstractAgent agent, CameraFollowObject cameraFollowObject = null)
        {
            base.FlipX(agent, cameraFollowObject);
        }
    }
}