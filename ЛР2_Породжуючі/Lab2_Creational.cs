using System;
using System.Collections.Generic;

namespace ClanBattle
{
    public enum PlayerType { Warrior, Elf, Dwarf }

    // Prototype: кожен гравець уміє копіювати себе
    public abstract class Player
    {
        public PlayerType Type { get; protected set; }
        public string Weapon { get; protected set; }
        public string Movement { get; protected set; }
        public int X { get; set; }
        public int Y { get; set; }

        public abstract Player Clone();
        public override string ToString() =>
            $"{Type} (зброя: {Weapon}, рух: {Movement}) [{X},{Y}]";
    }

    public class Warrior : Player
    {
        public Warrior() { Type = PlayerType.Warrior; Weapon = "меч"; Movement = "пішки"; }
        public override Player Clone() => (Player)MemberwiseClone();
    }
    public class Elf : Player
    {
        public Elf() { Type = PlayerType.Elf; Weapon = "лук"; Movement = "біг"; }
        public override Player Clone() => (Player)MemberwiseClone();
    }
    public class Dwarf : Player
    {
        public Dwarf() { Type = PlayerType.Dwarf; Weapon = "сокира"; Movement = "повільно"; }
        public override Player Clone() => (Player)MemberwiseClone();
    }
}

using System;

namespace ClanBattle
{
    // Abstract Factory / Factory Method: створення гравців різних типів
    public interface IPlayerFactory
    {
        Player Create();
    }

    public class WarriorFactory : IPlayerFactory
    { public Player Create() => new Warrior(); }
    public class ElfFactory : IPlayerFactory
    { public Player Create() => new Elf(); }
    public class DwarfFactory : IPlayerFactory
    { public Player Create() => new Dwarf(); }

    public static class FactoryProvider
    {
        public static IPlayerFactory Get(PlayerType type) => type switch
        {
            PlayerType.Warrior => new WarriorFactory(),
            PlayerType.Elf     => new ElfFactory(),
            _                  => new DwarfFactory()
        };
    }
}

using System;
using System.Collections.Generic;

namespace ClanBattle
{
    public class Squad
    {
        public PlayerType Type { get; }
        public List<Player> Players { get; } = new List<Player>();
        public Squad(PlayerType type) { Type = type; }
    }

    public class Clan
    {
        public List<Squad> Squads { get; } = new List<Squad>();

        public void Print()
        {
            foreach (var squad in Squads)
            {
                Console.WriteLine($"Загін {squad.Type} ({squad.Players.Count} гравців):");
                foreach (var p in squad.Players)
                    Console.WriteLine("   " + p);
            }
        }
    }

    // Singleton: голова клану існує в єдиному екземплярі
    public sealed class ClanLeader
    {
        private static ClanLeader _instance;
        public Player Player { get; private set; }

        private ClanLeader() { }

        public static ClanLeader Instance => _instance ??= new ClanLeader();

        public void Choose(Clan clan)
        {
            var rnd = new Random();
            var squad = clan.Squads[rnd.Next(clan.Squads.Count)];
            Player = squad.Players[rnd.Next(squad.Players.Count)];
        }
    }
}

using System;

namespace ClanBattle
{
    class Program
    {
        static void Main()
        {
            var rnd = new Random();
            var clan = new Clan();

            // для кожного типу — випадкова кількість гравців і випадкові координати
            foreach (PlayerType type in Enum.GetValues(typeof(PlayerType)))
            {
                var factory = FactoryProvider.Get(type);
                var squad = new Squad(type);
                int count = rnd.Next(2, 6);

                Player prototype = factory.Create();     // Factory Method
                for (int i = 0; i < count; i++)
                {
                    Player p = prototype.Clone();         // Prototype
                    p.X = rnd.Next(0, 10);
                    p.Y = rnd.Next(0, 10);
                    squad.Players.Add(p);
                }
                clan.Squads.Add(squad);
            }

            clan.Print();

            ClanLeader.Instance.Choose(clan);            // Singleton
            Console.WriteLine("\nГолова клану: " + ClanLeader.Instance.Player);
        }
    }
}