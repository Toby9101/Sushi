public abstract class PlayerStateBase
{
    //ステータス開始時
    public virtual void OnEnter(PlayerManager owner,PlayerStateBase playerState) { }

    //ステータス中の判定
    public virtual void OnUpDate(PlayerManager owner) { }

    //ステータス終了判定
    public virtual void OnExit(PlayerManager owner,PlayerStateBase nextState) { }
}
