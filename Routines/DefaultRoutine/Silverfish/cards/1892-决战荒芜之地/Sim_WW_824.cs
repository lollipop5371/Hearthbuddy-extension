using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    //随从 德鲁伊 费用：8 攻击力：8 生命值：8
    //Rheastrasza
    //瑞亚丝塔萨
    //[x]<b>Battlecry:</b> If your deck startedwith no duplicates, summonthe Purified Dragon Nest.
    //<b>战吼：</b>如果你的套牌里没有相同的牌，则召唤纯净龙巢。
    class Sim_WW_824 : SimTemplate
    {
        public override void getBattlecryEffect(Playfield p, Minion own, Minion target, int choice)
        {
            // 参考 Sim_LOE_011 (雷诺) 的判断逻辑
            // own.own: 确保是己方打出的
            // p.prozis.noDuplicates: 检查当前套牌是否满足宇宙条件（无重复）
            if (own.own && p.prozis.noDuplicates)
            {
                // 满足条件，召唤 WW_824t (纯净龙巢)
                // own.zonepos 表示召唤在当前随从的同侧位置
                p.callKid(CardDB.Instance.getCardDataFromID(CardDB.cardIDEnum.WW_824t), own.zonepos, own.own);
            }
        }
    }
}