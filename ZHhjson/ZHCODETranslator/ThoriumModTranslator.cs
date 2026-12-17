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
					{"ThoriumMod.ThoriumMod.NPCs.ThoriumGlobalNPC.GetChat.2176","I see you've got yourself an instrument. Instruments use ‘inspiration’ to provide helpful buffs to you and your team, as well as damage enemies. You’ll need Inspiration Fragments to increase your maximum inspiration, which can be crafted from fallen stars and a strange ore underground! Who knows, maybe later on you can increase it even more with other unique materials..."},
				});
				#endregion ThoriumMod.NPCs.ThoriumGlobalNPC


			}
		}
	}
}
