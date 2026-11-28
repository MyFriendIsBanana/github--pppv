using System;
using System.Collections.Generic;

namespace ClanBattle
{
    // Command: кожна команда — окремий обʼєкт
    public interface ICommand
    {
        void Execute(BattlePlayer p);
    }

    public class ForwardCommand : ICommand
    { public void Execute(BattlePlayer p) => p.Forward(); }
    public class FightCommand : ICommand
    { public void Execute(BattlePlayer p) => p.Fight(); }
    public class BackCommand : ICommand
    { public void Execute(BattlePlayer p) => p.Back(); }

    // команда передається по всьому загону (ланцюжок із ЛР4)
    public class Squad
    {
        public List<BattlePlayer> Players { get; } = new();
        public void Send(ICommand command)
        {
            foreach (var p in Players)
                command.Execute(p);
        }
    }
}

using System;

namespace ClanBattle
{
    // State: стан гравця впливає на його поведінку
    public interface IPlayerState
    {
        void OnForward(BattlePlayer p);
        void OnFight(BattlePlayer p);
        void OnBack(BattlePlayer p);
        string Name { get; }
    }

    // здоровий
    public class HealthyState : IPlayerState
    {
        public string Name => "здоровий";
        public void OnForward(BattlePlayer p) { if (Hit()) p.Wound(); }
        public void OnFight(BattlePlayer p)   { if (Hit()) p.Wound(); }
        public void OnBack(BattlePlayer p)    { }
        private static bool Hit() => new Random().Next(2) == 0; // випадкове поранення
    }

    // поранений
    public class WoundedState : IPlayerState
    {
        public string Name => "поранений";
        public void OnForward(BattlePlayer p) { if (Hit()) p.KnockOut(); }
        public void OnFight(BattlePlayer p)   { if (Hit()) p.KnockOut(); }
        public void OnBack(BattlePlayer p)    { p.Heal(); }  // назад — відновлення
        private static bool Hit() => new Random().Next(2) == 0;
    }

    // вийшов з бою
    public class OutOfBattleState : IPlayerState
    {
        public string Name => "вийшов з бою";
        public void OnForward(BattlePlayer p) { }
        public void OnFight(BattlePlayer p)   { }
        public void OnBack(BattlePlayer p)    { }
    }
}

using System;

namespace ClanBattle
{
    public class BattlePlayer
    {
        public PlayerType Type { get; }
        public IPlayerState State { get; private set; } = new HealthyState();

        public BattlePlayer(PlayerType type) { Type = type; }

        public void Wound()
        {
            State = new WoundedState();
            Console.WriteLine($"   {Type}: поранений");
        }
        public void KnockOut()
        {
            State = new OutOfBattleState();
            Console.WriteLine($"   {Type}: вийшов з бою");
        }
        public void Heal()
        {
            State = new HealthyState();
            Console.WriteLine($"   {Type}: відновився");
        }

        public void Forward() => State.OnForward(this);
        public void Fight()   => State.OnFight(this);
        public void Back()    => State.OnBack(this);
    }
}

using System;

namespace ClanBattle
{
    class Program
    {
        static void Main()
        {
            var squad = new Squad();
            for (int i = 0; i < 3; i++)
                squad.Players.Add(new BattlePlayer(PlayerType.Warrior));

            Console.WriteLine("Команда «вперед»:");
            squad.Send(new ForwardCommand());

            Console.WriteLine("Команда «битися»:");
            squad.Send(new FightCommand());

            Console.WriteLine("Команда «назад»:");
            squad.Send(new BackCommand());

            Console.WriteLine("\nСтан загону:");
            foreach (var p in squad.Players)
                Console.WriteLine($"   {p.Type}: {p.State.Name}");
        }
    }
}