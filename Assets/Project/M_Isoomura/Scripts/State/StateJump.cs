public partial class PlayerManager
{
    public class StateJump :PlayerStateBase
    {
        public override void OnUpDate(PlayerManager owner)
        {
            owner.Jump();
        }
    }
}
