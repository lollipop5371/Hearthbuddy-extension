using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    //随从 战士 费用：9 攻击力：6 生命值：9
    //Muensterosity
    //芝士怪物
    //[x]<b>Taunt</b>. At the end ofyour turn, summon anElemental with stats__equal to this minion's.
    //<b>嘲讽</b>在你的回合结束时，召唤一个属性值等同于本随从的元素。
    class Sim_VAC_339 : SimTemplate
    {
        public override void onTurnEndsTrigger(Playfield p, Minion m, bool turnEndOfOwner)
        {
            // 只在随从所有者的回合结束时触发
            if (turnEndOfOwner == m.own)
            {
                // [修复1] 动态获取正确的随从列表（己方或敌方）
                List<Minion> targetList = m.own ? p.ownMinions : p.enemyMinions;

                // [修复2] 检查随从数量是否已达上限（炉石上限为7）
                int maxMinions = 7;
                if (targetList.Count >= maxMinions)
                {
                    return; // 场面已满，无法召唤，直接返回
                }

                // 使用相应的属性值来召唤元素随从
                // CardDB.cardIDEnum.VAC_339t 是芝士元素衍生物
                p.callKid(CardDB.Instance.getCardDataFromID(CardDB.cardIDEnum.VAC_339t), m.zonepos, m.own, false);

                // [修复3] 添加索引边界安全检查
                // callKid 通常将新随从插入到 m.zonepos 位置
                if (m.zonepos >= 0 && m.zonepos < targetList.Count)
                {
                    Minion elemental = targetList[m.zonepos];
                    // 确保获取到的确实是刚才召唤的衍生物（可选，但通过位置判断通常足够）
                    elemental.setMinionToMinion(m); // 复制攻击力和生命值
                }
            }
        }
    }
}
