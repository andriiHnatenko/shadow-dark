using ShadowDark.Core.Domain.Models;
using ShadowDark.DataMigrator.DataDamps.Abstract;

namespace ShadowDark.DataMigrator.DataDamps;

public class TitleDataDamp : BaseDataDamp<Title>
{
    public TitleDataDamp() : base(titles) { }

    private readonly static Title[] titles = [
    // Priest Titles
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Acolyte", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Initiate", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Seeker", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Crusader", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Zealot", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Invoker", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Templar", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Cultist", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Haruspex", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Champion", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Scourge", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Mystic", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Paladin", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Chaos Knight", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Oracle", ClassName = "Priest", AlignmentLaw = AlignmentLaw.Neutral },

    // Fighter Titles
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Squire", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Knave", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Warrior", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Cavalier", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Bandit", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Barbarian", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Knight", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Slayer", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Battlerager", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Thane", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Reaver", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Warchief", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Lord/Lady", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Warlord", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Chieftain", ClassName = "Fighter", AlignmentLaw = AlignmentLaw.Neutral },

    // Thief Titles
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Footpad", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Thug", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Robber", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Burglar", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Cutthroat", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Outlaw", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Rook", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Shadow", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Rogue", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Underboss", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Assassin", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Renegade", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Boss", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Wraith", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Bandit King/Queen", ClassName = "Thief", AlignmentLaw = AlignmentLaw.Neutral },

    // Wizard Titles
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Apprentice", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Adept", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [1, 2], Name = "Shaman", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Conjurer", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Channeler", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [3, 4], Name = "Seer", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Arcanist", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Witch/Warlock", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [5, 6], Name = "Warden", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Mage", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Diabolist", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [7, 8], Name = "Sage", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Neutral },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Archmage", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Lawful },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Sorcerer", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Chaotic },
    new() { Id = Guid.NewGuid(),  Levels = [9, 10], Name = "Druid", ClassName = "Wizard", AlignmentLaw = AlignmentLaw.Neutral }
    ];

}
