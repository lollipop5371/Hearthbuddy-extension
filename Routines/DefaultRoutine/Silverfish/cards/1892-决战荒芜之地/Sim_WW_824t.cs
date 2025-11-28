using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    class Sim_WW_824t : SimTemplate //* 纯净龙巢 Purified Dragon Nest
    {
        //At the start of your turn, <b>Discover</b> a Dragon.It costs (4) less.
        //在你的回合开始时，<b>发现</b>一张龙牌，其法力值消耗减少（4）点。

        public override void onTurnStartTrigger(Playfield p, Minion triggerEffectMinion, bool turnStartOfOwner)
        {
            // 只有在拥有者的回合开始时触发
            if (triggerEffectMinion.own == turnStartOfOwner)
            {
                // 参考 Sim_UNG_072 的写法，模拟“发现”一张牌
                // 这里使用 unknown 代表发现的那张龙牌（因为在模拟阶段具体是哪张龙是不确定的）
                p.drawACard(CardDB.cardName.unknown, true, true);
            }
        }
    }
}
