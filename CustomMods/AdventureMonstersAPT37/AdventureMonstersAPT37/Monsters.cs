using Dawnsbury.Audio;
using Dawnsbury.Campaign.Encounters;
using Dawnsbury.Core;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Creatures.Parts;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Intelligence;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Display.Illustrations;
using Dawnsbury.Modding;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Collections.Generic;

namespace Dawnsbury.Mods.APT37.AdventureMonstersAPT37;

public class AddMonsters
{
    ModManager.RegisterNewCreature("Onlooker", (encounter) =>
        {
            return Monsters.L_1.Onlooker.CreateOnlooker();
        });

    
}