using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;

namespace AquaIroncladMod;

public interface IMushroomChoice
{
    Task OnChosen(Player player);
}