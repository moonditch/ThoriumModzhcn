#pragma warning disable CA2255
using ThoriumModzhcn.Systems;
using System.Collections.Generic;
using Terraria.ModLoader;
using System.Runtime.CompilerServices;
namespace ThoriumModzhcn.ZHhjson.ZHCODETranslator
{
	public class ThoriumModTranslator
	{
		private class ThoriumMod{}
		[ExtendsFromMod("ThoriumMod"), JITWhenModsEnabled("ThoriumMod")]
		private class TranslatorLoad : ForceLocalizeSystem<ThoriumMod, TranslatorLoad>{}
		[ModuleInitializer]
		public static void LoadTranslator()
		{
			if(LoadModAssembly.LoadModContext.TryGetValue("ThoriumMod", out _))
			{
				//物品需求
				#region ThoriumMod.ThoriumPlayer
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.ThoriumPlayer", "PostUpdateEquips", new ()
				{
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.PostUpdateEquips.142"," life heal streak"},
				});
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.ThoriumPlayer", "AddCoinTooltip", new ()
				{
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.167"," gold, "},
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.168"," gold, and "},
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.169"," silver, and "},
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.170"," silver "},
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.171"," copper"},
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.172","0 coins"},
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.176","MoneyAmount"},
					{"ThoriumMod.ThoriumMod.ThoriumPlayer.AddCoinTooltip.177","Money generated: "},
				});
				#endregion ThoriumMod.ThoriumPlayer

				#region ThoriumMod.UI.TrackerUI
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.UI.TrackerUI", "OnInitialize", new ()
				{
					{"ThoriumMod.ThoriumMod.UI.TrackerUI.OnInitialize.473","Close"},
					{"ThoriumMod.ThoriumMod.UI.TrackerUI.OnInitialize.475","Previous"},
					{"ThoriumMod.ThoriumMod.UI.TrackerUI.OnInitialize.477","Next"},
				});
				#endregion ThoriumMod.UI.TrackerUI

				#region ThoriumMod.UI.ResourceBars.InformationalIcons
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.UI.ResourceBars.InformationalIcons", "DrawSelf", new ()
				{
					{"ThoriumMod.ThoriumMod.UI.ResourceBars.InformationalIcons.DrawSelf.536"," sec"},
				});
				#endregion ThoriumMod.UI.ResourceBars.InformationalIcons


				#region ThoriumMod.Items.ThoriumItem
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThoriumItem", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2933","-Reality Breaker-"},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2935","-Transformation-"},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2937","-Thrower Class-"},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2939","-Healer Class-"},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2941","Grants "},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2942"," soul essence on direct hit"},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2943"," & "},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2944"," life"},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2945"," by "},
					{"ThoriumMod.ThoriumMod.Items.ThoriumItem.ModifyTooltips.2949"," equal to your bonus healing"},
				});
				#endregion ThoriumMod.Items.ThoriumItem


				#region ThoriumMod.Items.ZRemoved.StonePurple
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ZRemoved.StonePurple", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ZRemoved.StonePurple.ModifyTooltips.2988","1% of targets health as true damage"},
				});
				#endregion ThoriumMod.Items.ZRemoved.StonePurple


				#region ThoriumMod.Items.TransformItems.SoulLink
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.TransformItems.SoulLink", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.TransformItems.SoulLink.ModifyTooltips.3004","-Early Testing-"},
					{"ThoriumMod.ThoriumMod.Items.TransformItems.SoulLink.ModifyTooltips.3031","Allows you to use unique abilities while transformed"},
				});
				#endregion ThoriumMod.Items.TransformItems.SoulLink



				#region ThoriumMod.Items.HealerItems.BloomingWand
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.BloomingWand", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.BloomingWand.ModifyTooltips.3153","Heals ("},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.BloomingWand.ModifyTooltips.3154",") ally life over 5 seconds"},
				});
				#endregion ThoriumMod.Items.HealerItems.BloomingWand


				#region ThoriumMod.Items.HealerItems.DarkHeart
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.DarkHeart", "SetDefaults", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.DarkHeart.SetDefaults.3157","40 basic damage"},
				});
				#endregion ThoriumMod.Items.HealerItems.DarkHeart


				#region ThoriumMod.Items.HealerItems.GraniteIonStaff
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.GraniteIonStaff", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.GraniteIonStaff.ModifyTooltips.3163","Shields ally life by "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.GraniteIonStaff.ModifyTooltips.3164"," up to 50"},
				});
				#endregion ThoriumMod.Items.HealerItems.GraniteIonStaff

				#region ThoriumMod.Items.HealerItems.LargePopcorn
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.LargePopcorn", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.LargePopcorn.ModifyTooltips.3168","Heals ally and player life by 1"},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.LargePopcorn.ModifyTooltips.3169","Throws out [c/5aff5a:"},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.LargePopcorn.ModifyTooltips.3170","] eatable popcorn kernels"},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.LargePopcorn.ModifyTooltips.3171","Up to [c/5aff5a:"},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.LargePopcorn.ModifyTooltips.3172","] kernels may be out at once"},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.LargePopcorn.ModifyTooltips.3173","Popcorn does not apply on heal effects, but briefly grants life recovery"},
				});
				#endregion ThoriumMod.Items.HealerItems.LargePopcorn


				#region ThoriumMod.Items.HealerItems.NecroticStaff
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.NecroticStaff", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.NecroticStaff.ModifyTooltips.3184","Uses 2.5% of your maximum life"},
				});
				#endregion ThoriumMod.Items.HealerItems.NecroticStaff


				#region ThoriumMod.Items.HealerItems.Recuperate
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.Recuperate", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.Recuperate.ModifyTooltips.3194","Channel the tome, turning "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.Recuperate.ModifyTooltips.3195"," mana into "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.Recuperate.ModifyTooltips.3196"," life every second"},
				});
				#endregion ThoriumMod.Items.HealerItems.Recuperate


				#region ThoriumMod.Items.HealerItems.Renew
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.Renew", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.Renew.ModifyTooltips.3199","Instantly recovers "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.Renew.ModifyTooltips.3200"," life"},
				});
				#endregion ThoriumMod.Items.HealerItems.Renew


				#region ThoriumMod.Items.HealerItems.RodofAesculapius
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.RodofAesculapius", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.RodofAesculapius.ModifyTooltips.3203","Heals ally life by "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.RodofAesculapius.ModifyTooltips.3204"," every second"},
				});
				#endregion ThoriumMod.Items.HealerItems.RodofAesculapius


				#region ThoriumMod.Items.HealerItems.SnackLantern
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.SnackLantern", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.SnackLantern.ModifyTooltips.3215","After popping, all nearby allies are healed by [c/5aff5a:"},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.SnackLantern.ModifyTooltips.3216","] life"},
				});
				#endregion ThoriumMod.Items.HealerItems.SnackLantern


				#region ThoriumMod.Items.HealerItems.TwilightStaff
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.TwilightStaff", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.TwilightStaff.ModifyTooltips.3218","Uses "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.TwilightStaff.ModifyTooltips.3219"," mana & "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.TwilightStaff.ModifyTooltips.3220"," life"},
				});
				#endregion ThoriumMod.Items.HealerItems.TwilightStaff


				#region ThoriumMod.Items.HealerItems.WarForger
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.HealerItems.WarForger", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.HealerItems.WarForger.ModifyTooltips.3225","Shields ally and player life by "},
					{"ThoriumMod.ThoriumMod.Items.HealerItems.WarForger.ModifyTooltips.3226"," up to 25"},
				});
				#endregion ThoriumMod.Items.HealerItems.WarForger


				#region ThoriumMod.Items.Donate.DarkGate
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Donate.DarkGate", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Donate.DarkGate.ModifyTooltips.3269","The gateways can only be used by players every "},
					{"ThoriumMod.ThoriumMod.Items.Donate.DarkGate.ModifyTooltips.3270"," second(s)"},
				});
				#endregion ThoriumMod.Items.Donate.DarkGate


				#region ThoriumMod.Items.Donate.DreamMegaphone
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Donate.DreamMegaphone", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Donate.DreamMegaphone.ModifyTooltips.3277","Increases the damage of all nearby allies by 20% for [c/5aff5a:"},
					{"ThoriumMod.ThoriumMod.Items.Donate.DreamMegaphone.ModifyTooltips.3278","] seconds"},
				});
				#endregion ThoriumMod.Items.Donate.DreamMegaphone


				#region ThoriumMod.Items.Donate.HolyHammer
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Donate.HolyHammer", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Donate.HolyHammer.ModifyTooltips.3300","Right click to heal all nearby allies equal to your bonus healing"},
					{"ThoriumMod.ThoriumMod.Items.Donate.HolyHammer.ModifyTooltips.3301","Right click to heal all nearby allies by "},
					{"ThoriumMod.ThoriumMod.Items.Donate.HolyHammer.ModifyTooltips.3303","Right click to heal all nearby allies by 4 life (Max)"},
				});
				#endregion ThoriumMod.Items.Donate.HolyHammer


				#region ThoriumMod.Items.Donate.LadyLight
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Donate.LadyLight", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Donate.LadyLight.ModifyTooltips.3308","5% critical strike chance"},
				});
				#endregion ThoriumMod.Items.Donate.LadyLight


				#region ThoriumMod.Items.Donate.SmitingHammer
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Donate.SmitingHammer", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Donate.SmitingHammer.ModifyTooltips.3391","Right click to heal all nearby allies equal to the weapon's holy charges at twice the mana cost"},
					{"ThoriumMod.ThoriumMod.Items.Donate.SmitingHammer.ModifyTooltips.3392","Right click to heal all nearby allies by "},
					{"ThoriumMod.ThoriumMod.Items.Donate.SmitingHammer.ModifyTooltips.3394","Right click to heal all nearby allies by 20 life (Max) at twice the mana cost"},
				});
				#endregion ThoriumMod.Items.Donate.SmitingHammer


				#region ThoriumMod.Items.BossFallenBeholder.VoidPlanter
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.BossFallenBeholder.VoidPlanter", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.BossFallenBeholder.VoidPlanter.ModifyTooltips.3504","Heals player life equal to ("},
					{"ThoriumMod.ThoriumMod.Items.BossFallenBeholder.VoidPlanter.ModifyTooltips.3505","%) of the last damage they took"},
					{"ThoriumMod.ThoriumMod.Items.BossFallenBeholder.VoidPlanter.ModifyTooltips.3506","Heals player life equal to (50%) of the last damage they took (Max)"},
				});
				#endregion ThoriumMod.Items.BossFallenBeholder.VoidPlanter


				#region ThoriumMod.Items.BardItems.TerrariumAutoharp
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.BardItems.TerrariumAutoharp", "BardModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.BardItems.TerrariumAutoharp.BardModifyTooltips.3568","Variety I"},
					{"ThoriumMod.ThoriumMod.Items.BardItems.TerrariumAutoharp.BardModifyTooltips.3569","Playing empowers players with bonus:"},
				});
				#endregion ThoriumMod.Items.BardItems.TerrariumAutoharp


				#region ThoriumMod.Items.ThrownItems.BoneGrip
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThrownItems.BoneGrip", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.BoneGrip.ModifyTooltips.3583","Duplicated Items: [c/"},
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.BoneGrip.ModifyTooltips.3585"," item]"},
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.BoneGrip.ModifyTooltips.3586"," item]"},
				});
				#endregion ThoriumMod.Items.ThrownItems.BoneGrip


				#region ThoriumMod.Items.ThrownItems.MagnetoGrip
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThrownItems.MagnetoGrip", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.MagnetoGrip.ModifyTooltips.3593","Duplicated Items: [c/"},
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.MagnetoGrip.ModifyTooltips.3595"," item]"},
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.MagnetoGrip.ModifyTooltips.3596"," items]"},
				});
				#endregion ThoriumMod.Items.ThrownItems.MagnetoGrip


				#region ThoriumMod.Items.ThrownItems.PaddedGrip
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThrownItems.PaddedGrip", "ModifyTooltips", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.PaddedGrip.ModifyTooltips.3599","Duplicated Items: [c/"},
				});
				#endregion ThoriumMod.Items.ThrownItems.PaddedGrip

				//套装效果需求
				#region ThoriumMod.Items.Sandstone.SandStoneHelmet
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Sandstone.SandStoneHelmet", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Sandstone.SandStoneHelmet.UpdateArmorSet.3073","Desert winds have granted you a sandy double jump"},
				});
				#endregion ThoriumMod.Items.Sandstone.SandStoneHelmet


				#region ThoriumMod.Items.Misc.HallowedGuise
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Misc.HallowedGuise", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Misc.HallowedGuise.UpdateArmorSet.3116","Become immune after striking an enemy,\nand increases your maximum technique points by 2"},
				});
				#endregion ThoriumMod.Items.Misc.HallowedGuise


				#region ThoriumMod.Items.Bronze.BronzeHelmet
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.Bronze.BronzeHelmet", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.Bronze.BronzeHelmet.UpdateArmorSet.3476","Throwing damage has a 20% chance to unleash a piercing lightning strike"},
				});
				#endregion ThoriumMod.Items.Bronze.BronzeHelmet


				#region ThoriumMod.Items.BossThePrimordials.Aqua.TideTurnersGaze
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.BossThePrimordials.Aqua.TideTurnersGaze", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.BossThePrimordials.Aqua.TideTurnersGaze.UpdateArmorSet.3487","Throwing damage has a 20% chance to unleash aquatic homing daggers all around you"},
				});
				#endregion ThoriumMod.Items.BossThePrimordials.Aqua.TideTurnersGaze


				#region ThoriumMod.Items.BossLich.LichCowl
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.BossLich.LichCowl", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.BossLich.LichCowl.UpdateArmorSet.3495","Killing an enemy will release a soul fragment\nTouching a soul fragment greatly increases your movement and throwing speed briefly"},
				});
				#endregion ThoriumMod.Items.BossLich.LichCowl


				#region ThoriumMod.Items.ArcaneArmor.FlightMask
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ArcaneArmor.FlightMask", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ArcaneArmor.FlightMask.UpdateArmorSet.3576","You can now briefly fly"},
				});
				#endregion ThoriumMod.Items.ArcaneArmor.FlightMask


				#region ThoriumMod.Items.ThrownItems.FungusHat
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThrownItems.FungusHat", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.FungusHat.UpdateArmorSet.3590","Damage done against mycelium infected enemies is increased by 10%\nDealing damage to enemies infected with mycelium briefly increases throwing speed by 10%"},
				});
				#endregion ThoriumMod.Items.ThrownItems.FungusHat


				#region ThoriumMod.Items.ThrownItems.PlagueDoctorsMask
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThrownItems.PlagueDoctorsMask", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.PlagueDoctorsMask.UpdateArmorSet.3604","Your plague gas will linger in the air twice as long and your plague reactions will deal 20% more damage"},
				});
				#endregion ThoriumMod.Items.ThrownItems.PlagueDoctorsMask


				#region ThoriumMod.Items.ThrownItems.ShadeMasterMask
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThrownItems.ShadeMasterMask", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.ShadeMasterMask.UpdateArmorSet.3611","Up to 50% of the damage you take is staggered over the next 10 seconds"},
				});
				#endregion ThoriumMod.Items.ThrownItems.ShadeMasterMask


				#region ThoriumMod.Items.ThrownItems.WhiteDwarfMask
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.Items.ThrownItems.WhiteDwarfMask", "UpdateArmorSet", new ()
				{
					{"ThoriumMod.ThoriumMod.Items.ThrownItems.WhiteDwarfMask.UpdateArmorSet.3627","Critical strikes will unleash ivory flares from the cosmos\nIvory flares deal 0.1% of the hit target's maximum life as damage"},
				});
				#endregion ThoriumMod.Items.ThrownItems.WhiteDwarfMask


				//NPC需求

				#region ThoriumMod.NPCs.HealingDummy
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.NPCs.HealingDummy", "AI", new ()
				{
					{"ThoriumMod.ThoriumMod.NPCs.HealingDummy.AI.1994"," life/5 sec"},
				});
				#endregion ThoriumMod.NPCs.HealingDummy


				#region ThoriumMod.NPCs.ThoriumGlobalNPC
				TranslatorLoad.LocalizeByTypeFullName("ThoriumMod.NPCs.ThoriumGlobalNPC", "GetChat", new ()
				{
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2108","Ah, a "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2109","woman of music!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2110","man of music!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2111"," How well can you carry a tune?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2112","You know, people would pay good money for quality music like yours. Care to hear my business proposition...?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2113","In my younger years I was quite the experienced bard too! I've since left that behind me, though."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2114","Are you sure you really need my help healing you and your allies? You seem to have it under control..."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2115","Another healer in town? Ugh, this will be bad for business..."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2116","Say, if you're going to explore the dungeon, keep an eye out for this bizarre mirror. I only caught a glance at it while tied up, but it gave me serious heebie-jeebies..."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2117","How I got kidnapped in the first place? One of their guys had crazy illusion magic, had me convinced I was being brought in to help install some new lighting!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2118","Aye, so the legends be true... A great and terrible beast lurks beneath the depths, matey. Best if you go and handle it, eh?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2119","Aye, I once saw a sea demon risin' from those depths. Somethin' dark, somethin' ancient, somethin'... uhh... You gonna buy somethin'?!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2120","Got a special deal for ya, straight from this poor lot who wandered into that old Bat's lair unprepared."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2121","You see lots when you wander these caverns, y'know? Other day I stumbled upon this chamber absolutely drenched in blood! Sight shook me to my bones, I'll tell you what!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2125","Yeah, yeah, everyone's going crazy over your 'saving the world' thing. But have you saved the 200 fancy fish I've asked for? If not then it's back to work, minion!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2126","'Ocean Essences', huh? Do you think if I have enough, I'll become the Supreme God-Emperor of all Fishkind?! I've got a new quest for you, Supreme Helper Minion! Get for me 100 MILLION of those Ocean thingies, pronto!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2127","Peace is all fine and dandy, but what am I supposed to use as target practice now?!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2128","Heh, I told you from day one, brat: I came here to watch the fireworks, and you sure delivered."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2129","Ever since you freed me from my curse, I figured you were tailor-made for this whole hero business."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2130","I can't believe it, never in a million years... But look at you, standing so triumphantly! Ha ha hah! Congratulations, but more importantly: thank you, from the bottom of my heart, hero. Thanks to your incredible bravery, an old friend of mine can rest easy now..."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2131","I barely remember anything from before I died, but that doesn't mean I can't make new memories. I'll be sure to remember your victory for as long as this body can move!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2132","I could see the battle from here. To think you would risk your life to save us from something as overwhelming as... that. Take a seat kid, I'll cook your favorite meal - it's on me."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2133","Simply incredible. I had calculated your odds of survival at less than 0.001% against those creatures and yet here you stand. Truly the will of man is a thing of wonder."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2134","What a series of fireworks that purple guy let out! Can't help but take it as a challenge; one pyrotechnics show that'll blow your socks off, comin' right up!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2135","It seems I was right to place my trust in you, my friend. You've protected us from every threat that arose, and for that, I'm truly grateful. Maybe now I can finally relax a little."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2136","Not bad, kid... Not bad at all. Hopefully you've had fun during all of your adventures out there. I guess you could say I've always been keeping an eye on you."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2137","Normally I'd say something like, 'nature finds a way', but I'm not even sure if Mother Nature could survive if you failed to stop those spirits' carnage... Please take these lilies, in gratitude for your courage!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2138","To think a threat even more dangerous than the Moon Lord existed out there... It makes me wonder what else lies beyond what we see. Let's not worry about that for now though, "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2139",", we should celebrate your victory!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2140","Ah... must you keep that crown above your head, darling? The colors are rich, but its aesthetic is... garish."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2141","I thought for sure we were all doomed when those creatures emerged so I jumped the gun on a confession of mine. It ended up working out though, so maybe I'm glad we almost all died!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2142","I'd say that battle looked like a hole in one to me, "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2143",". Maybe you can finally relax after all that ceaseless fighting and play some golf with me; What do you say?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2144","Congratulations on your victory! I'm sure you've already noticed, but each of the primordial spirits left behind part of their essence over the domain they control after you defeated them. They're as powerful as they sound, and you can make some extremely potent gear with them. As always, I can help you see what you can craft with them!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2145","It seems like things are gonna be a lot more peaceful from here on out. Maybe now I can finally focus on my machines... and maybe someone special to me."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2146","Amazing work, friend! I sold off all my 'end of the world' merchandise, and now thanks to you, I can actually live long enough to kick back and enjoy the benefits!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2147","I assume that you won't be having too many injuries from here on out? Shame, there goes my greatest money maker."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2148","I see you're quite the curious person... Thought I might say something interesting, hm? Well savor your victory for now. Our true master will return one day, and when he does, this world will know death once more."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2149","Not another word, "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2150","! I'm already starting my newest masterpiece: a capturing of your stupendous battle!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2151","That crown! Does that mean you're now the "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2152","QUEEN"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2153","KING"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2154"," OF THE UNIVERSE?! Do you know what this calls for?! The greatest coronation party EVER!!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2155","Best be reckonin' that travelin' the seven seas will be smoother sailin' than a newborn's behind now that the Lady High Tide has been quell'd... And prob'ly high time for this ol' swashbuckler to set voyage for a new adventure!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2156","Thank you, "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2157",", from the bottom of my heart. It's thanks to you that my subjects and I can enjoy peace and prosperity once more. You're my knight in shining armor!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2158","If saving the world doesn't make you a good "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2159","girl"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2160","boy"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2161",", then I don't know what does. No coal for you this year!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2162","Take a gander at that crown above your head! Just which poor sap did you nab that from?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2163","From the moment we first spoke I sensed something special within you. Your spirit exudes an incredible energy, one that I'm honored to have witnessed. Stay golden my friend."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2164","An endless source of fire and water fell from those creatures you say? Oy, that sounds like a great way to generate some steam!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2165","Wasn't aware the primordial forces of Terraria had a sense of humor. 'I saved the world and all I got was this gaudy crown' and all that, right hun?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2166","Well now. Even back in Etheria I haven't seen a hero defend their home with such bravery and tenacity before. Maybe you do measure up after all."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2167","I see that fancy crown above your head, alright. Bah! You already acted like a despot, now you have the looks to back it up. Just separate me from my lovely gold and leave!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2168","A reality-ending nightmare entity, kid? You certainly don't cut corners, there's no way I can top that!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2169","Hey, I'm back in town! Did I miss anything exciting...?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2170","I would have never seen the things I've seen recently if I had stayed underground, so thank you for that wonderful - and totally not at all terrifying - show!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2171","I was exiled from my people when I chose to side with your kind. They thought me foolish, placing faith in those that dwelled above. I'm sure they're feeling rather foolish themselves after what you've just accomplished. Well done, "},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2173","Heroism inspires legends, legends inspire heroism."},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2174","Everyone is quite lively right now! I'm so glad all of you remembered that today was my birthday!"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2175","Okay, like, wait. One more time. You say there were three of them? Okay yeah, and what did they look like exactly? Like, for real? This bestiary entry is gonna really test my drawing skills, huh?"},
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2176","I see you've got yourself an instrument. Instruments use ‘inspiration’ to provide helpful buffs to you and your team, as well as damage enemies. You’ll need Inspiration Fragments to increase your maximum inspiration, which can be crafted from fallen stars and a strange ore underground! Who knows, maybe later on you can increase it even more with other unique materials..."},
				});
				#endregion ThoriumMod.NPCs.ThoriumGlobalNPC


			}
		}
	}
}
