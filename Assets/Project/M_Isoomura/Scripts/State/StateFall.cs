public partial class PlayerManager
{
    public class StateFall : PlayerStateBase
    {
        public override void OnUpDate(PlayerManager owner)
        {
            owner.Fall();
        }
    }
}