using UnityEngine;

public partial class PlayerManager
{
    public class StateNormal : PlayerStateBase
    {
        public override void OnUpDate(PlayerManager owner)
        {
            owner.Normal();
        }   
    }
}
