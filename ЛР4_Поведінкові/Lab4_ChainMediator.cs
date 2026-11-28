using System;
using System.Collections.Generic;

namespace ClanBattle
{
    // Chain of Responsibility: команда передається по ланцюжку гравців
    public abstract class SoldierHandler
    {
        protected SoldierHandler Next;
        public Player Player { get; }

        protected SoldierHandler(Player player) { Player = player; }

        public SoldierHandler SetNext(SoldierHandler next)
        {
            Next = next;
            return next;
        }

        public void Handle(string command)
        {
            Execute(command);
            Next?.Handle(command);   // передаємо команду далі по ланцюжку
        }

        protected virtual void Execute(string command)
        {
            string action = command switch
            {
                "вперед" => "рухається вперед",
                "назад"  => "відходить назад",
                "битися" => "атакує ворога",
                _         => "очікує"
            };
            Console.WriteLine($"   {Player.Type} {action}");
        }
    }

    public class Soldier : SoldierHandler
    {
        public Soldier(Player p) : base(p) { }
    }
}

using System;
using System.Collections.Generic;

namespace ClanBattle
{
    // Mediator: голова клану віддає команди загонам через посередника
    public interface ICommandMediator
    {
        void SendCommand(string command, PlayerType target);
    }

    public class BattleMediator : ICommandMediator
    {
        private readonly Dictionary<PlayerType, SoldierHandler> _squads = new();

        public void Register(PlayerType type, SoldierHandler chainHead)
        {
            _squads[type] = chainHead;
        }

        public void SendCommand(string command, PlayerType target)
        {
            Console.WriteLine($"Голова: загону {target} — «{command}»");
            if (_squads.TryGetValue(target, out var head))
                head.Handle(command);
        }
    }
}

using System;
using System.Collections.Generic;

namespace ClanBattle
{
    class Program
    {
        static SoldierHandler BuildChain(List<Player> players)
        {
            SoldierHandler head = new Soldier(players[0]);
            SoldierHandler current = head;
            for (int i = 1; i < players.Count; i++)
                current = current.SetNext(new Soldier(players[i]));
            return head;
        }

        static void Main()
        {
            var warriors = new List<Player> { new Warrior(), new Warrior(), new Warrior() };
            var elves = new List<Player> { new Elf(), new Elf() };

            var mediator = new BattleMediator();
            mediator.Register(PlayerType.Warrior, BuildChain(warriors));
            mediator.Register(PlayerType.Elf, BuildChain(elves));

            // голова клану віддає команди окремим загонам
            mediator.SendCommand("вперед", PlayerType.Warrior);
            mediator.SendCommand("битися", PlayerType.Elf);
            mediator.SendCommand("назад", PlayerType.Warrior);
        }
    }
}