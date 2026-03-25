using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Commands;

namespace AquaIroncladMod;

public sealed class MushroomOne : MyCharacterRelic
{
    public MushroomOne() : base("mushroom_one")
    {
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task BeforeCombatStart()
    {
        if (base.Owner == null)
            return;

        List<CardModel> choices =
        [
            base.Owner.RunState.CreateCard(ModelDb.Card<MushroomChooseNoVulnerableCard>(), base.Owner),
            base.Owner.RunState.CreateCard(ModelDb.Card<MushroomChooseNoWeakCard>(), base.Owner)
        ];

        CardModel chosen = await CardSelectCmd.FromChooseACardScreen(
            new BlockingPlayerChoiceContext(),
            choices,
            base.Owner,
            false
        );

        if (chosen is IMushroomChoice mushroomChoice)
        {
            Flash();
            await mushroomChoice.OnChosen(base.Owner);
        }
    }
}