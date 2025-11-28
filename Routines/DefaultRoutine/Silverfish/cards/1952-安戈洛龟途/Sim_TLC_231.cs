using System;
using System.Collections.Generic;
using System.Text;

namespace HREngine.Bots
{
    //法术 德鲁伊 费用：2
    //Story of Barnabus
    //班纳布斯的故事
    //Draw a minion.If it has 5 or more Attack, give it +5 Health and gain_5 Armor.
    //抽一张随从牌。如果其攻击力大于或等于5点，使其获得+5生命值并获得5点护甲值。
    class Sim_TLC_231 : SimTemplate
    {
        public override void onCardPlay(Playfield p, bool ownplay, Minion target, int choice)
        {
            // 1. 模拟抽牌
            // 参考 Sim_CS2_053，使用 CardDB.cardIDEnum.None 表示从牌库抽一张未知的牌
            p.drawACard(CardDB.cardIDEnum.None, ownplay);

            if (ownplay)
            {
                // 检查手牌是否为空（防止异常）
                if (p.owncards.Count > 0)
                {
                    // 2. 获取刚刚抽到的那张牌（位于手牌列表末尾）
                    Handmanager.Handcard hc = p.owncards[p.owncards.Count - 1];

                    // 3. 检查条件：该牌的攻击力 >= 5
                    // hc.card.Attack 获取卡牌基础攻击力
                    // (如果是法术牌或低攻随从，Attack通常为0或小于5，不会触发后续效果)
                    if (hc.card.Attack >= 5)
                    {
                        // 效果1：使其获得 +5 生命值 (修改手牌Buff)
                        hc.addHp += 5;

                        // 效果2：英雄获得 5 点护甲
                        p.ownHero.armor += 5;
                    }
                }
            }
        }
    }
}