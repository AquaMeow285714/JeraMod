using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.Runs;

namespace AquaIroncladMod;

public sealed class MushroomThree : MyCharacterRelic
{
    private const int OfferCount = 20;
    private const int PickCount = 3;
    private const int MaxCreateAttempts = 10;

    [SavedProperty]
    public ModelId RecordedCardId1
    {
        get => _recordedCardId1;
        set
        {
            base.AssertMutable();
            _recordedCardId1 = value;
        }
    }

    [SavedProperty]
    public ModelId RecordedCardId2
    {
        get => _recordedCardId2;
        set
        {
            base.AssertMutable();
            _recordedCardId2 = value;
        }
    }

    [SavedProperty]
    public ModelId RecordedCardId3
    {
        get => _recordedCardId3;
        set
        {
            base.AssertMutable();
            _recordedCardId3 = value;
        }
    }

    public MushroomThree() : base("mushroom_three")
    {
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool HasUponPickupEffect => true;

    public void RecordCards(ModelId id1, ModelId id2, ModelId id3)
    {
        base.AssertMutable();

        RecordedCardId1 = id1;
        RecordedCardId2 = id2;
        RecordedCardId3 = id3;

        FileLogger.Write("[MushroomThree] Recorded cards: "
            + id1.Entry + ", "
            + id2.Entry + ", "
            + id3.Entry);
    }

    public List<ModelId> GetRecordedIds()
    {
        List<ModelId> ids = new();

        if (RecordedCardId1 != default)
            ids.Add(RecordedCardId1);

        if (RecordedCardId2 != default)
            ids.Add(RecordedCardId2);

        if (RecordedCardId3 != default)
            ids.Add(RecordedCardId3);

        return ids;
    }

    public override async Task AfterObtained()
    {
        if (base.Owner == null)
            return;

        FileLogger.Write("[MushroomThree] AfterObtained START");

        // Neow / upon pickup 阶段先让出一次执行，避免 UI 还没 ready 就直接 await 选卡
        await Task.Yield();

        if (base.Owner.Character == null)
        {
            FileLogger.Write("[MushroomThree] Owner.Character is null");
            return;
        }

        var pool = base.Owner.Character.CardPool;
        if (pool == null)
        {
            FileLogger.Write("[MushroomThree] Character.CardPool is null");
            return;
        }

        CardCreationOptions options =
            CardCreationOptions.ForNonCombatWithUniformOdds(new[] { pool })
                .WithFlags(CardCreationFlags.NoRarityModification);

        FileLogger.Write("[MushroomThree] Before building reward list");

        // 尽量凑出 20 张；为了减少重复，按 card.Id 去重
        List<CardCreationResult> results = BuildDistinctRewardList(base.Owner, options, OfferCount);

        FileLogger.Write("[MushroomThree] After building reward list, count = " + results.Count);

        if (results.Count == 0)
        {
            FileLogger.Write("[MushroomThree] No cards generated, abort");
            return;
        }

        int actualPickCount = results.Count >= PickCount ? PickCount : results.Count;

        CardSelectorPrefs prefs = new CardSelectorPrefs(
            new LocString("relics", "MUSHROOM_THREE.selectionScreenPrompt"),
            actualPickCount
        )
        {
            Cancelable = false,
            RequireManualConfirmation = true
        };

        FileLogger.Write("[MushroomThree] Before FromSimpleGridForRewards");

        IEnumerable<CardModel> chosen = await CardSelectCmd.FromSimpleGridForRewards(
            new BlockingPlayerChoiceContext(),
            results,
            base.Owner,
            prefs
        );

        List<CardModel> selected = chosen?.ToList() ?? new List<CardModel>();

        FileLogger.Write("[MushroomThree] After FromSimpleGridForRewards, selected = " + selected.Count);

        if (selected.Count == 0)
        {
            FileLogger.Write("[MushroomThree] Nothing selected, abort");
            return;
        }

        while (selected.Count < 3)
        {
            selected.Add(selected.Last());
        }

        FileLogger.Write("[MushroomThree] Before RecordCards");

        RecordCards(
            selected[0].Id,
            selected[1].Id,
            selected[2].Id
        );

        FileLogger.Write("[MushroomThree] After RecordCards");
FileLogger.Write("[MushroomThree] Before creating Textbook template");

CardModel textbookTemplate = ModelDb.Card<Textbook>();

FileLogger.Write("[MushroomThree] After creating Textbook template");

CardModel textbook = base.Owner.RunState.CreateCard(textbookTemplate, base.Owner);

FileLogger.Write("[MushroomThree] After RunState.CreateCard textbook");

CardPileAddResult addResult = await CardPileCmd.Add(
    textbook,
    PileType.Deck,
    CardPilePosition.Bottom,
    null,
    false
);

        CardCmd.PreviewCardPileAdd(addResult, 1.2f, CardPreviewStyle.HorizontalLayout);

        FileLogger.Write("[MushroomThree] Added Textbook to deck");
        FileLogger.Write("[MushroomThree] AfterObtained END");
    }

    private static List<CardCreationResult> BuildDistinctRewardList(
        Player owner,
        CardCreationOptions options,
        int targetCount
    )
    {
        List<CardCreationResult> finalResults = new();
        HashSet<string> seenIds = new();

        for (int attempt = 1; attempt <= MaxCreateAttempts; attempt++)
        {
            int stillNeeded = targetCount - finalResults.Count;
            if (stillNeeded <= 0)
                break;

            FileLogger.Write("[MushroomThree] Create attempt " + attempt + ", stillNeeded = " + stillNeeded);

            List<CardCreationResult> batch = CardFactory.CreateForReward(
                owner,
                stillNeeded,
                options
            ).ToList();

            FileLogger.Write("[MushroomThree] Create attempt " + attempt + " returned = " + batch.Count);

            foreach (CardCreationResult result in batch)
            {
                if (result?.Card == null)
                    continue;

                string id = result.Card.Id.Entry;
                if (string.IsNullOrEmpty(id))
                    continue;

                if (seenIds.Add(id))
                {
                    finalResults.Add(result);
                    FileLogger.Write("[MushroomThree] Accepted card: " + id);
                }

                if (finalResults.Count >= targetCount)
                    break;
            }

            // 如果这一轮完全没有新增，提前停，避免死循环
            if (batch.Count == 0)
                break;
        }

        return finalResults;
    }

    private ModelId _recordedCardId1;
    private ModelId _recordedCardId2;
    private ModelId _recordedCardId3;
}