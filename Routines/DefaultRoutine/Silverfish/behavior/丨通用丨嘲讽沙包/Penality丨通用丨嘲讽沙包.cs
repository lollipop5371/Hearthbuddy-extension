using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HREngine.Bots
{
    //每个策略的 Penality{策略名}文件里面放 三个函数：打牌评分，随从进攻评分；英雄进攻评分 以及他们需要用到的private函数
    //这三个函数用于单动作评估，如果返回值超过500，则被剪枝，不列入候选动作

    public partial class Behavior丨通用丨嘲讽沙包 : Behavior
    {
        public override int getPlayCardPenality(CardDB.Card card, Minion target, Playfield p, Handmanager.Handcard nowHandcard)
        {
            return getComboPenality(card, target, p, nowHandcard);
        }

        public override int getAttackWithMininonPenality(Minion m, Playfield p, Minion target)
        {
            if (!m.silenced && m.handcard.card.CantAttack || target.untouchable)
                return 1000;

            // 1. 检查是否可以斩杀
            if (target.isHero && p.calTotalAngr() >= p.enemyHero.Hp)
            {
                return -1000; // 斩杀 = 最高优先级
            }

            // 2. 如果目标是英雄（但不能斩杀）
            if (target.isHero)
            {
                // 【修正】：原代码为 500，会导致AI在无法斩杀时绝不打脸（即使空场）。
                // 改为 0，表示这是一个普通的可选动作，具体的收益交由场面评分(Behavior)去判断。
                return 0; 
            }

            // 3. 目标是随从（解场）
            return -10; // 解场是好文明，给予低惩罚（高优先级，AI会优先考虑解场）
        }

        //英雄攻击惩罚
        public override int getAttackWithHeroPenality(Minion target, Playfield p)
        {
            if (target.untouchable)
                return 1000;

            // 1. 检查是否可以斩杀
            if (target.isHero && p.calTotalAngr() >= p.enemyHero.Hp)
            {
                return -1000; // 斩杀 = 最高优先级
            }

            // 2. 如果目标是英雄（但不能斩杀）
            if (target.isHero)
            {
                // 【修正】：同上，允许英雄攻击脸部
                return 0;
            }

            // 3. 目标是随从（解场）
            return -10; // 解场是好文明，给予低惩罚（高优先级）
        }

        private int getSecretPenality(Playfield p)  // 牌序和防奥秘的影响
        {
            return 0;
        }
    }
}
