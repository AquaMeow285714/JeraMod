using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace AquaIroncladMod;

public sealed class MushroomChooseNoVulnerableCard : MyCharacterCard, IMushroomChoice
{
    public MushroomChooseNoVulnerableCard()
        : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        return Task.CompletedTask;
    }

    public async Task OnChosen(Player player)
    {
        await PowerCmd.Apply<MushroomNoVulnerablePower>(
            player.Creature,
            1m,
            player.Creature,
            null,
            false
        );

        FileLogger.Write("[MushroomChooseNoVulnerableCard] Chosen");
    }
}