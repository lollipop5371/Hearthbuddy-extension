using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    //随从 中立 费用：6 攻击力：6 生命值：7
    //Factory Assemblybot
    //工厂装配机
    //At the end of your turn, summon a 1/1 Bot with <b>Mini</b> that attacks a random enemy.
    //在你的回合结束时，召唤一个1/1并具有<b>微型</b>的机器人，并使其攻击一个随机敌人。
    class Sim_TOY_601 : SimTemplate
    {
        private static Random rng = new Random();

        public override void onTurnEndsTrigger(Playfield p, Minion m, bool turnEndOfOwner)
        {
            // 仅在随从所有者的回合结束时触发
            if (turnEndOfOwner == m.own)
            {
                // 1. 动态区分所有者和敌人 (修复硬编码 p.ownMinions 的问题)
                List<Minion> ownerMinions = m.own ? p.ownMinions : p.enemyMinions;
                List<Minion> enemyMinions = m.own ? p.enemyMinions : p.ownMinions;
                Minion enemyHero = m.own ? p.enemyHero : p.ownHero;

                // 检查场上是否有空位
                if (ownerMinions.Count < 7)
                {
                    // 召唤 1/1 的微型机器人 (TOY_601t)
                    p.callKid(CardDB.Instance.getCardDataFromID(CardDB.cardIDEnum.TOY_601t), ownerMinions.Count, m.own);

                    // 2. 安全检查：确保召唤成功且列表不为空 (防止 ArgumentOutOfRangeException)
                    if (ownerMinions.Count > 0)
                    {
                        // 获取刚刚召唤的随从（它位于列表的最后一位）
                        Minion bot = ownerMinions[ownerMinions.Count - 1];

                        // 3. 实现真正的“随机攻击”逻辑
                        // 构建所有合法目标的列表：敌方所有随从 + 敌方英雄
                        List<Minion> possibleTargets = new List<Minion>(enemyMinions);
                        possibleTargets.Add(enemyHero);

                        if (possibleTargets.Count > 0)
                        {
                            int randomIndex = rng.Next(0, possibleTargets.Count);
                            Minion target = possibleTargets[randomIndex];

                            // 执行攻击
                            p.minionAttacksMinion(bot, target);
                        }
                    }
                }
            }
        }
    }
}
