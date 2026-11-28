using System;
using System.Collections.Generic;

namespace ClanBattle
{
    // Memento: знімок стану гравців
    public class BattleMemento
    {
        private readonly List<(PlayerType type, string state)> _snapshot;
        public BattleMemento(List<(PlayerType, string)> snapshot) { _snapshot = snapshot; }
        public List<(PlayerType type, string state)> GetState() => _snapshot;
    }

    // Originator: загін, що вміє зберігати й відновлювати свій стан
    public class Squad
    {
        public List<BattlePlayer> Players { get; } = new();

        public BattleMemento Save()
        {
            var snap = new List<(PlayerType, string)>();
            foreach (var p in Players)
                snap.Add((p.Type, p.State.Name));
            Console.WriteLine("Контрольну точку збережено");
            return new BattleMemento(snap);
        }

        public void Restore(BattleMemento memento)
        {
            var data = memento.GetState();
            for (int i = 0; i < Players.Count && i < data.Count; i++)
                Players[i].SetState(data[i].state);
            Console.WriteLine("Стан відновлено з контрольної точки");
        }
    }

    // Caretaker: зберігає знімки
    public class Caretaker
    {
        private readonly Stack<BattleMemento> _history = new();
        public void Backup(BattleMemento m) => _history.Push(m);
        public BattleMemento Undo() => _history.Count > 0 ? _history.Pop() : null;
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

            var caretaker = new Caretaker();

            // зберігаємо контрольну точку, поки всі здорові
            caretaker.Backup(squad.Save());
            PrintStates(squad);

            // йде бій — гравці зазнають втрат
            Console.WriteLine("\n-- бій --");
            squad.Players[0].Wound();
            squad.Players[1].Wound();
            squad.Players[1].KnockOut();
            PrintStates(squad);

            // відкат до контрольної точки
            Console.WriteLine("\n-- відкат --");
            squad.Restore(caretaker.Undo());
            PrintStates(squad);
        }

        static void PrintStates(Squad squad)
        {
            foreach (var p in squad.Players)
                Console.WriteLine($"   {p.Type}: {p.State.Name}");
        }
    }
}