using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    // [孤胆游侠雷诺] Reno, Lone Ranger
    // 战吼：如果你的套牌里没有相同的牌，将所有敌方随从移出对战。
    class Sim_WW_0700 : SimTemplate
    {
        public override void onCardPlay(Playfield p, bool ownplay, Minion target, int choice)
        {
            // 1. 处理护甲 (+5 Armor)
            // 英雄牌打出即获得护甲，不需要宇宙条件
            if (ownplay)
            {
                p.ownHero.armor += 5;
            }
            else
            {
                p.enemyHero.armor += 5;
            }

            // 2. 处理清场 (Poof! 效果：移除所有敌方随从)
            // 战吼条件：如果你的套牌里没有相同的牌 (p.prozis.noDuplicates)

            if (ownplay) // 如果是我方打出
            {
                // === 新增判断：检查宇宙条件 ===
                if (p.prozis.noDuplicates)
                {
                    // 使用 ToArray() 复制副本进行遍历，防止在遍历过程中因集合修改导致报错
                    foreach (Minion m in p.enemyMinions.ToArray())
                    {
                        p.minionGetSilenced(m);
                        p.minionGetDestroyed(m);
                    }
                    // 强制清空列表，确保无残留
                    p.enemyMinions.Clear();

                    // 重置敌方嘲讽计数
                    p.anzEnemyTaunt = 0;
                }
            }
            else // 如果是对手打出
            {
                // 敌方打出通常默认假设满足条件（因为Bot难以读取敌方剩余卡组）
                foreach (Minion m in p.ownMinions.ToArray())
                {
                    p.minionGetSilenced(m);
                    p.minionGetDestroyed(m);
                }
                // 强制清空列表
                p.ownMinions.Clear();

                // 重置我方嘲讽计数
                p.anzOwnTaunt = 0;
            }
        }
    }
}