using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace AquaIroncladMod;

[HarmonyPatch(typeof(Ironclad))]
public static class IroncladPatch
{
    [HarmonyPatch(nameof(Ironclad.StartingDeck), MethodType.Getter)]
    [HarmonyPostfix]
    public static void AddCard(ref IEnumerable<CardModel> __result)
    {
        var deck = __result.ToList();

        deck.Add(ModelDb.Card<IronSlash>());
        deck.Add(ModelDb.Card<IronGuard>());

        __result = deck;
    }
}