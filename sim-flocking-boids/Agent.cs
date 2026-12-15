
using System.Numerics;
using Raylib_cs;

public class Agent
{
    public Vector2 Position { get; private set; }
    public Vector2 Direction { get; private set; }

    public Color Color { get; private set; }

    public float Size { get; private set; }
    public float Speed { get; private set; }

    private readonly Rectangle Bounds;

    public Agent(
        float size,
        Rectangle bounds,
        Vector2? position = null,
        Vector2? direction = null,
        float? speed = null,
        Color? color = null)
    {
        Size = size;
        Bounds = bounds;

        // Posição inicial aleatória
        Position = position ?? new Vector2(
            Random.Shared.Next(
                (int)(bounds.X + size),
                (int)(bounds.X + bounds.Width - size)
            ),
            Random.Shared.Next(
                (int)(bounds.Y + size),
                (int)(bounds.Y + bounds.Height - size)
            )
        );

        // Direção aleatória e normalizada
        Direction = direction ?? GenerateRandomDirection();
        Direction = Vector2.Normalize(Direction);

        // Velocidade aleatória
        Speed = speed ?? Random.Shared.NextSingle() * 60f + 40f;

        // Cor aleatória
        Color = color ?? GetRandomColor();
    }

    public void Update(float deltaTime)
    {
        // Movimentação
        Position += Direction * Speed * deltaTime;

        // Condições de contorno periódicas
        WrapPosition();
    }

    private void WrapPosition()
    {
        float minX = Bounds.X - Size;
        float maxX = Bounds.X + Bounds.Width + Size;

        float minY = Bounds.Y - Size;
        float maxY = Bounds.Y + Bounds.Height + Size;

        if (Position.X > maxX)
            Position = new Vector2(minX + (Position.X - maxX), Position.Y);
        else if (Position.X < minX)
            Position = new Vector2(maxX - (minX - Position.X), Position.Y);

        if (Position.Y > maxY)
            Position = new Vector2(Position.X, minY + (Position.Y - maxY));
        else if (Position.Y < minY)
            Position = new Vector2(Position.X, maxY - (minY - Position.Y));
    }

    private static Vector2 GenerateRandomDirection()
    {
        float angle = Random.Shared.NextSingle() * MathF.Tau;

        return new Vector2(
            MathF.Cos(angle),
            MathF.Sin(angle)
        );
    }

    public void Draw()
    {
        Vector2 tip = Position + Direction * Size;

        Vector2 perpendicular = new(
            -Direction.Y,
            Direction.X
        );

        Vector2 left = Position - Direction * (Size * 0.6f)
            + perpendicular * (Size * 0.6f);

        Vector2 right = Position - Direction * (Size * 0.6f)
            - perpendicular * (Size * 0.6f);

        Raylib.DrawLineV(tip, left, Color);
        Raylib.DrawLineV(left, right, Color);
        Raylib.DrawLineV(right, tip, Color);
    }

    private static Color GetRandomColor()
    {
        Color[] colors =
        [
            Color.SkyBlue,
            Color.Magenta,
            Color.Lime,
            Color.Yellow,
            Color.Orange,
            Color.Pink
        ];

        return colors[Random.Shared.Next(colors.Length)];
    }
}
