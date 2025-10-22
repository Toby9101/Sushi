public partial class PlayerManager
{
    public class StateDash :PlayerStateBase
    {
        public override void OnUpDate(PlayerManager owner)
        {
            owner.Dash();
        }
    }
}
