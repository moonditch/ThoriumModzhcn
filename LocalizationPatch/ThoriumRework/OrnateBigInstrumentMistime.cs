using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumModzhcn.LocalizationPatch.ThoriumRework
{
    /// <summary>
    /// ThoriumRework「华贵套装（Ornate Armor）」的「大型乐器不会再错拍」效果的补全修正。
    /// <para/>
    /// 上游把这个效果做在 <c>ModPlayer.CanUseItem</c> 里：只有当前拍子窗口
    /// （<c>ThoriumPlayer.bardTimer</c> / <c>bardTimerRight</c>）开着时才允许<b>开始</b>演奏。
    /// 但真正判定「命中 / 失误」的是 <c>BigInstrumentItemBase.BardShoot</c>，它会在这个音符
    /// 真正发射时（<c>Player.ItemCheck_Shoot</c> 里）<b>重新读一次</b>这两个布尔值。
    /// 门控与判定只要不在同一帧，被放行的音符就会被判成失误：伤害 ×0.25、播
    /// <c>SoundID.Item16</c> 的失误音、连击层数 -3、<c>bardBigInstrumentMissTimer</c> 置 10，
    /// 也就是玩家听到的「明明踩在拍子上还是错拍」。
    /// <para/>
    /// 错位的来源是 <c>Player.itemTime</c> 的残留。<c>ItemCheck_OwnerOnlyCode</c> 只在
    /// <c>itemAnimation &gt; 0 &amp;&amp; ItemTimeIsZero</c> 时才调用 <c>ItemCheck_Shoot</c>，
    /// 而「按下鼠标」那一刻只检查 <c>itemAnimation == 0</c>。大型乐器原本 useTime 等于
    /// useAnimation，两个计数器同帧归零、正常不会错位；但攻速一高（<c>PlayingSpeedMultiplier</c>、
    /// 各种 <c>GetAttackSpeed(BardDamage)</c> 加成把 useTime 压小，或者动画时长与 useTime 的
    /// 取整结果差 1 帧），上一发留下的 itemTime 就会跨进下一次演奏：
    /// <b>门控在窗口内放行，发射却被推迟到好几帧之后</b>，那时拍子已经走到窗口外，
    /// 于是「明明踩在拍子上，还是响失误音」。攻速越高被推迟的帧数越多，失误越频繁。
    /// <para/>
    /// 本补丁补两处，缺一不可：
    /// <list type="number">
    /// <item><see cref="PreItemCheck"/>：演奏开始时清掉上一发残留的 <c>itemTime</c>，
    /// 让「按下」与「发射」回到同一帧，从根源上消除错位；</item>
    /// <item><see cref="ModifyShootStats"/>：大型乐器真正发射前（该钩子早于
    /// <c>BigInstrumentItemBase.BardShoot</c>）把当前拍子判定强制置为命中，作为兜底，
    /// 保证穿着华贵套装时任何路径打出去的音符都不会被判失误。</item>
    /// </list>
    /// 只在「装了 ThoriumRework」+「穿着华贵套装（<c>setOrnate</c>）」+「手持大型乐器」时生效，
    /// 没有开关，也不去碰设置界面。注意：若在 ThoriumRework 自己的配置里关掉了
    /// <c>ItemReworksConfig.OrnateArmor</c>，套装效果本身不存在，本补丁自然也不会介入。
    /// </summary>
    public class OrnateBigInstrumentMistime : ModPlayer
    {
        /// <summary>
        /// 「不错拍」是 ThoriumRework 给华贵套装加的效果；没装 ThoriumRework 时
        /// 瑟银本体的大型乐器本来就该按拍子判定，不能动，因此整个 ModPlayer 不注册。
        /// </summary>
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ModLoader.HasMod("ThoriumRework");
        }

        /// <summary>是否应当介入：套装与手持物品两者都成立。</summary>
        private bool ShouldPatch(Item item)
        {
            if (item == null || item.IsAir || item.ModItem is not BigInstrumentItemBase)
                return false;

            return Player.GetThoriumPlayer().setOrnate;
        }

        public override bool PreItemCheck()
        {
            // 只有本地玩家会真正推进 itemTime、真正发射弹幕
            if (Main.myPlayer != Player.whoAmI)
                return true;

            if (!ShouldPatch(Player.HeldItem))
                return true;

            // 动画已经结束、itemTime 却还留着：这一发不会在本帧发出，而是被拖到 itemTime
            // 归零的那一帧 —— 那时 ThoriumRework 的 CanUseItem 门控早就不会再检查了。
            // 清掉它，让「按下」当场发射，门控与命中判定就读到同一帧的拍子。
            if (Player.itemAnimation == 0 && Player.itemTime > 0)
            {
                Player.itemTime = 0;
                Player.itemTimeMax = 0;
            }

            return true;
        }

        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (Main.myPlayer != Player.whoAmI)
                return;

            if (!ShouldPatch(item))
                return;

            // 兜底：BardShoot 的命中判定是
            //   (bardTimerRight && altFunctionUse == 2) || (bardTimer && altFunctionUse != 2)
            // 这里只点开与玩家当前选择（左键 / 右键）对应的那一侧窗口，
            // 结论与 BardShoot 的判定分支保持一致，同时不改变另一侧的判定结果。
            ThoriumPlayer bard = Player.GetThoriumPlayer();
            if (Player.altFunctionUse == 2)
                bard.bardTimerRight = true;
            else
                bard.bardTimer = true;
        }
    }
}
