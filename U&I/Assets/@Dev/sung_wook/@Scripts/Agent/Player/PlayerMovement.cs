using UnityEngine;

namespace sung_wook
{
    public class PlayerMovement : AbstractAgentMovement
    {
        public override float GravitySign => 1f;

        public override void RestoreGravity()
        {
            Rigid2D.gravityScale = Physics2D.gravity.y > 0f ? -originalGravityScale : originalGravityScale;
        }
    }
}
