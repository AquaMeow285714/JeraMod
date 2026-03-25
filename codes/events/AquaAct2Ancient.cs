using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Runs;

namespace AquaIroncladMod;

public sealed class AquaAct2Ancient : AncientEventModel
{
    public AquaAct2Ancient()
    {
        FileLogger.Write("===== AquaAct2Ancient ctor =====");
    }

    public override Color ButtonColor => new Color(0.08f, 0.04f, 0.00f, 0.75f);

    public override Color DialogueColor => new Color("33251E");

    public override IEnumerable<CharacterModel> AnyCharacterDialogueBlacklist
        => Array.Empty<CharacterModel>();

   public override IEnumerable<string> GetAssetPaths(IRunState runState)
{
    FileLogger.Write("[AquaAct2Ancient] GetAssetPaths START");

    var paths = new[]
    {
        "res://scenes/events/ancient_event_layout.tscn",
        "res://AquaIronclad/scenes/events/background_scenes/aqua_act2_ancient.tscn"
    };

    for (int i = 0; i < paths.Length; i++)
    {
        FileLogger.Write($"[AquaAct2Ancient] GetAssetPaths[{i}] = {paths[i]}");
    }

    FileLogger.Write("[AquaAct2Ancient] GetAssetPaths END");
    return paths;
}
    protected override AncientDialogueSet DefineDialogues()
    {
        FileLogger.Write("[AquaAct2Ancient] DefineDialogues START");

        try
        {
            var set = new AncientDialogueSet
            {
                FirstVisitEverDialogue = new AncientDialogue(""),
                CharacterDialogues = new Dictionary<string, IReadOnlyList<AncientDialogue>>(),
                AgnosticDialogues = Array.Empty<AncientDialogue>()
            };

            FileLogger.Write("[AquaAct2Ancient] DefineDialogues END");
            return set;
        }
        catch (Exception ex)
        {
            FileLogger.Write("[AquaAct2Ancient] DefineDialogues EXCEPTION = " + ex);
            throw;
        }
    }

   protected override IReadOnlyList<EventOption> GenerateInitialOptions()
{
    FileLogger.Write("[AquaAct2Ancient] GenerateInitialOptions START");

    try
    {
        string optionKey = "AQUA_ACT2_ANCIENT.pages.INITIAL.options.CONTINUE";
        FileLogger.Write("[AquaAct2Ancient] optionKey = " + optionKey);
        FileLogger.Write("[AquaAct2Ancient] LocTable = " + this.LocTable);
        FileLogger.Write("[AquaAct2Ancient] title key exists? " +
            MegaCrit.Sts2.Core.Localization.LocString.Exists(this.LocTable, optionKey + ".title"));
        FileLogger.Write("[AquaAct2Ancient] desc key exists? " +
            MegaCrit.Sts2.Core.Localization.LocString.Exists(this.LocTable, optionKey + ".description"));

        var option = new EventOption(
            this,
            OnContinueSelected,
            optionKey
        );

        FileLogger.Write("[AquaAct2Ancient] option created");
        FileLogger.Write("[AquaAct2Ancient] option.TextKey = " + option.TextKey);
        FileLogger.Write("[AquaAct2Ancient] option.Title null? " + (option.Title == null));
        FileLogger.Write("[AquaAct2Ancient] option.Description null? " + (option.Description == null));

        return new[] { option };
    }
    catch (Exception ex)
    {
        FileLogger.Write("[AquaAct2Ancient] GenerateInitialOptions EXCEPTION = " + ex);
        throw;
    }
}

    public override IEnumerable<EventOption> AllPossibleOptions
    {
        get
        {
            FileLogger.Write("[AquaAct2Ancient] AllPossibleOptions GET");
            return GenerateInitialOptions();
        }
    }

private Task OnContinueSelected()
{
    FileLogger.Write("[AquaAct2Ancient] OnContinueSelected");

    var leaveOption = new EventOption(
        this,
        OnLeaveSelected,
        "AQUA_ACT2_ANCIENT.pages.RESULT.options.LEAVE",
        true,
        true
    );

    SetEventState(
        L10NLookup("AQUA_ACT2_ANCIENT.pages.RESULT.description"),
        new[] { leaveOption }
    );

    return Task.CompletedTask;
}
private Task OnLeaveSelected()
{
    FileLogger.Write("[AquaAct2Ancient] OnLeaveSelected");

    SetEventFinished(L10NLookup("AQUA_ACT2_ANCIENT.pages.RESULT.description"));
    return Task.CompletedTask;
}
}