using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace AquaIroncladMod;

public sealed class AquaStargazeRestSiteOption : RestSiteOption
{
    private const int _cardsToTransform = 2;

    public override string OptionId => "AQUA_STARGAZE";

    public override LocString Description
    {
        get
        {
            if (base.IsEnabled)
            {
                LocString locString = new LocString("rest_site_ui", "OPTION_" + OptionId + ".description");
                locString.Add("Cards", _cardsToTransform);
                return locString;
            }

            return new LocString("rest_site_ui", "OPTION_" + OptionId + ".descriptionDisabled");
        }
    }

public AquaStargazeRestSiteOption(Player owner)
    : base(owner)
{
    FileLogger.Write("===== AquaStargazeRestSiteOption ctor ===== OptionId = " + OptionId);
    base.IsEnabled = GetTransformCandidateCount(owner) >= _cardsToTransform;
}

    public override async Task<bool> OnSelect()
    {
        FileLogger.Write("[AquaStargazeRestSiteOption] OnSelect, OptionId = " + OptionId);

        CardSelectorPrefs prefs = new CardSelectorPrefs(
            CardSelectorPrefs.TransformSelectionPrompt,
            _cardsToTransform
        )
        {
            Cancelable = true,
            RequireManualConfirmation = true
        };

        IEnumerable<CardModel> enumerable = await CardSelectCmd.FromDeckForTransformation(base.Owner, prefs);
        if (!enumerable.Any())
        {
            return false;
        }

        foreach (CardModel item in enumerable)
        {
            await CardCmd.TransformToRandom(item, base.Owner.RunState.Rng.Niche);
        }

        return true;
    }

    private static int GetTransformCandidateCount(Player player)
    {
        return PileType.Deck.GetPile(player).Cards.Count((CardModel c) => c.IsRemovable);
    }
}