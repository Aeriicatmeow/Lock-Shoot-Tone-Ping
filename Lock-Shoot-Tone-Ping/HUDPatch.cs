using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using NuclearOption.UIStyleSystem;
using NuclearOption.PhysicalHUD;
namespace Lock_Shoot_Tone_Ping
{
    [HarmonyPatch(typeof(PhysicalHUDMissileState), nameof(PhysicalHUDMissileState.UpdateWeaponDisplay))]
    internal static class MissileHUDPatch
    {
        static void Postfix(WeaponStation ___weaponStation, bool ___allRequirementsMet, float ___noEscapeRange, float ___maxTargetDist, float ___maxRange, float ___minRange,Aircraft aircraft, List<Unit> targetList)
        {
            //Plugin.I.Log(BepInEx.Logging.LogLevel.Message, "Fired Through Missile HUD");
            
            //Plugin.I.Log(BepInEx.Logging.LogLevel.Message, "MISSILE TYPE " + ___weaponStation.WeaponInfo.shortName);

            Plugin.I.ResolveLockAudio(___allRequirementsMet, ___noEscapeRange, ___maxTargetDist, ___maxRange, ___minRange, targetList.Count, ___weaponStation.Ammo >0, aircraft.gearDeployed,___weaponStation);

        }
    }

    [HarmonyPatch(typeof(PhysicalHUDLaserGuidedState), nameof(PhysicalHUDLaserGuidedState.UpdateWeaponDisplay))]
    internal static class LaserHUDPatch
    {
        static void Postfix(WeaponStation ___weaponStation, bool ___allRequirementsMet, float ___targetDist, float ___maxRange, float ___minRange, Aircraft aircraft, List<Unit> targetList)
        {
            //Plugin.I.Log(BepInEx.Logging.LogLevel.Message, "Fired Through Laser HUD");
            Plugin.I.ResolveLockAudio(___allRequirementsMet, ___targetDist, ___maxRange, ___minRange,targetList.Count, ___weaponStation.Ammo > 0, aircraft.gearDeployed,___weaponStation);
        }
    }
    [HarmonyPatch(typeof(PhysicalHUDBombingState), nameof(PhysicalHUDBombingState.UpdateWeaponDisplay))]
    internal static class BombHUDPatch
    {
        static void Postfix(WeaponStation ___weaponStation, float ___dropTime, Aircraft aircraft, List<Unit> targetList)
        {
            //Plugin.I.Log(BepInEx.Logging.LogLevel.Message, "Fired Through Bomb HUD");
            Plugin.I.ResolveLockAudio(Mathf.Abs(___dropTime) < 2f, 0, 0, 0, targetList.Count, ___weaponStation.Ammo > 0, aircraft.gearDeployed,___weaponStation, true);
        }
    }
    [HarmonyPatch(typeof(PhysicalHUDBoresightState), nameof(PhysicalHUDBoresightState.UpdateWeaponDisplay))]
    internal static class GunHUDPatch
    {

        static void Postfix(WeaponStation ___weaponStation, MeshRenderer ___boresightCrosshair, Aircraft aircraft, List<Unit> targetList)
        {
            ////Plugin.I.Log(BepInEx.Logging.LogLevel.Message, "Fired Through Gun HUD");
            Plugin.I.ResolveLockAudio(___boresightCrosshair.GetColor() == ThemeManager.Active.ColorTheme.AllClear, 0, 0, 0, targetList.Count, ___weaponStation.Ammo > 0, aircraft.gearDeployed, ___weaponStation, true);
        }
    }

}
