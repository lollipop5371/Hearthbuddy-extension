using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    //随从 中立 费用：8 攻击力：1 生命值：12
    //Tar Tyrant
    //焦油暴君
    //[x]<b>Taunt</b>, <b>Lifesteal</b>Has +6 Attack during youropponent's turn.
    //<b>嘲讽</b>。<b>吸血</b>在你对手的回合拥有+6攻击力。
    class Sim_TLC_605 : SimTemplate
    {
        // 在你的回合结束时（即对手回合开始），获得 +6 攻击力
        public override void onTurnEndsTrigger(Playfield p, Minion triggerEffectMinion, bool turnEndOfOwner)
        {
            if (triggerEffectMinion.own == turnEndOfOwner)
            {
                p.minionGetBuffed(triggerEffectMinion, 6, 0);
            }
        }

        // 在你的回合开始时（即对手回合结束），失去 6 点攻击力（恢复原样）
        public override void onTurnStartTrigger(Playfield p, Minion triggerEffectMinion, bool turnStartOfOwner)
        {
            if (triggerEffectMinion.own == turnStartOfOwner)
            {
                p.minionGetBuffed(triggerEffectMinion, -6, 0);
            }
        }
    }
}