using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    //随从 中立 费用：1 攻击力：1 生命值：1
    //Factory Assemblybot
    //工厂装配机
    //<b>Mini</b>At the end of your turn, summon a 6/7 Bot that attacks a random enemy.
    //<b>微型</b>在你的回合结束时，召唤一个6/7的机器人并使其攻击一个随机敌人。
    class Sim_TOY_601t : SimTemplate
    {
        private static Random rng = new Random();

        public override void onTurnEndsTrigger(Playfield p, Minion m, bool turnEndOfOwner)
        {
            // 仅在随从所有者的回合结束时触发效果
            if (turnEndOfOwner == m.own)
            {
                // 1. 确定所有者是己方还是敌方
                List<Minion> ownerMinions = m.own ? p.ownMinions : p.enemyMinions;

                // 2. 确定攻击目标的列表（对手的随从和英雄）
                List<Minion> enemyMinions = m.own ? p.enemyMinions : p.ownMinions;
                Minion enemyHero = m.own ? p.enemyHero : p.ownHero;

                if (ownerMinions.Count < 7) // 确保场上有空位
                {
                    // 召唤一个 6/7 的机器人
                    // 注意：callKid 会根据 m.own 自动放入正确的列表
                    p.callKid(CardDB.Instance.getCardDataFromID(CardDB.cardIDEnum.TOY_601t2), ownerMinions.Count, m.own);

                    // 安全检查：确保召唤成功且列表不为空
                    if (ownerMinions.Count > 0)
                    {
                        // 获取刚刚召唤的机器人（位于列表末尾）
                        Minion bot = ownerMinions[ownerMinions.Count - 1];

                        // 准备攻击目标列表
                        List<Minion> possibleTargets = new List<Minion>(enemyMinions);
                        possibleTargets.Add(enemyHero);

                        // 随机攻击
                        if (possibleTargets.Count > 0)
                        {
                            int randomIndex = rng.Next(0, possibleTargets.Count);
                            Minion target = possibleTargets[randomIndex];
                            // 让机器人攻击目标
                            p.minionAttacksMinion(bot, target);
                        }
                    }
                }
            }
        }
    }
}
