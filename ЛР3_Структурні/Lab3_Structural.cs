using System;

namespace ClanBattle
{
    // Decorator: динамічно додаємо гравцю властивості (колір, зріст, одяг)
    public abstract class PlayerDecorator : Player
    {
        protected readonly Player _inner;
        protected PlayerDecorator(Player inner)
        {
            _inner = inner;
            Type = inner.Type; Weapon = inner.Weapon;
            Movement = inner.Movement; X = inner.X; Y = inner.Y;
        }
        public override Player Clone() => _inner.Clone();
    }

    public class ColorDecorator : PlayerDecorator
    {
        private readonly string _color;
        public ColorDecorator(Player p, string color) : base(p) { _color = color; }
        public override string Describe() => _inner.Describe() + $", колір: {_color}";
    }

    public class HeightDecorator : PlayerDecorator
    {
        private readonly int _height;
        public HeightDecorator(Player p, int height) : base(p) { _height = height; }
        public override string Describe() => _inner.Describe() + $", зріст: {_height} см";
    }

    public class ClothesDecorator : PlayerDecorator
    {
        private readonly string _clothes;
        public ClothesDecorator(Player p, string clothes) : base(p) { _clothes = clothes; }
        public override string Describe() => _inner.Describe() + $", одяг: {_clothes}";
    }
}

using System;

namespace ClanBattle
{
    // Bridge: спосіб виведення відокремлено від гравця
    public interface IRenderer
    {
        void Render(Player p);
    }

    public class TextRenderer : IRenderer
    {
        public void Render(Player p) =>
            Console.WriteLine($"{p.Describe()} у позиції [{p.X},{p.Y}]");
    }

    public class PseudoGraphicRenderer : IRenderer
    {
        public void Render(Player p)
        {
            char symbol = p.Type switch
            {
                PlayerType.Warrior => 'W',
                PlayerType.Elf     => 'E',
                _                  => 'D'
            };
            Console.WriteLine($"({symbol}) {p.Describe()}");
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
            Player elf = new Elf { X = 3, Y = 5 };

            // навішуємо додаткові властивості через Decorator
            Player decorated = new ClothesDecorator(
                                new HeightDecorator(
                                new ColorDecorator(elf, "зелений"), 170),
                                "шкіряний обладунок");

            // виводимо двома способами через Bridge
            IRenderer text = new TextRenderer();
            IRenderer pseudo = new PseudoGraphicRenderer();

            Console.WriteLine("Текстовий вивід:");
            text.Render(decorated);

            Console.WriteLine("\nПсевдографічний вивід:");
            pseudo.Render(decorated);
        }
    }
}