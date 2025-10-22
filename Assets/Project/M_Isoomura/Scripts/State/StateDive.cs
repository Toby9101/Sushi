public partial class PlayerManager
{
    public class StateDive :PlayerStateBase
    {
        public override void OnUpDate(PlayerManager owner)
        {
            owner.Dive();
        }
    }
}
