using HarmonyLib;

namespace AIExtension;


[HarmonyPatch(typeof(FacilityNote), "UpdateFacility")]
public static class FacilityNote_UpdateFacility_Patch
{
    public static void Postfix()
    {
        MManager._facilityChat.UpdateFacility();
    }

}