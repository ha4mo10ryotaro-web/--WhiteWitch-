using UnityEngine;

//私はパリィを受け付けます
public interface IEnemyParryReceiver 
{
    //将来、エフェクト発生位置やPlayerの方向などを渡せる
    void ReceiveParry(
        PlayerParryResult parryResult);
}
