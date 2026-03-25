using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace AquaIroncladMod;

public sealed class Textbook : MyCharacterCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    public Textbook()
        : base(0, CardType.Skill, CardRarity.Event, TargetType.Self, true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner == null)
        {
            FileLogger.Write("[Textbook] OnPlay aborted: Owner is null");
            return;
        }

        FileLogger.Write("[Textbook] OnPlay START");

        MushroomThree relic = FindMushroomThree();
        if (relic == null)
        {
            FileLogger.Write("[Textbook] MushroomThree not found");
            return;
        }

        List<CardModel> options = GetRecordedCards(relic);

        FileLogger.Write("[Textbook] Recorded options count = " + options.Count);

        if (options.Count == 0)
        {
            FileLogger.Write("[Textbook] No recorded cards");
            return;
        }

        CardModel chosen = await CardSelectCmd.FromChooseACardScreen(
            choiceContext,
            options,
            base.Owner,
            true
        );

        if (chosen == null)
        {
            FileLogger.Write("[Textbook] No card chosen");
            return;
        }


        await CardPileCmd.AddGeneratedCardToCombat(
            chosen,
            PileType.Hand,
            true,
            CardPilePosition.Bottom
        );

        FileLogger.Write("[Textbook] Added chosen card to hand: " + chosen.Id.Entry);
        FileLogger.Write("[Textbook] OnPlay END");
    }

    private List<CardModel> GetRecordedCards(MushroomThree relic)
    {
        List<CardModel> result = new();

        foreach (ModelId id in relic.GetRecordedIds())
        {
            CardModel template = ModelDb.GetById<CardModel>(id);
            if (template == null)
            {
                FileLogger.Write("[Textbook] Failed to resolve template for id: " + id.Entry);
                continue;
            }
            CardModel created = base.Owner.Creature.CombatState.CreateCard(template, base.Owner);
            result.Add(created);

            FileLogger.Write("[Textbook] Recreated card: " + created.Id.Entry);
        }

        return result;
    }

    private MushroomThree FindMushroomThree()
    {
        foreach (RelicModel relic in base.Owner.Relics)
        {
            if (relic is MushroomThree mushroomThree)
                return mushroomThree;
        }

        return null;
    }
}