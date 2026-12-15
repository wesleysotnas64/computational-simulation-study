
using System.Numerics;
using Raylib_cs;

public class Agent
{
    public Vector2 Position { get; private set; }
    public Vector2 Direction { get; private set; }

    public Color Color { get; private set; }

    public float Size { get; private set; }
    public float Speed { get; private set; }

    public float PerceptionRadius { get; private set; } = 20f;

    private readonly Rectangle Bounds;

    private Vector2 nextDirection;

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

        nextDirection = Direction;

        // Velocidade aleatória
        Speed = speed ?? Random.Shared.NextSingle() * 100f + 50f;

        // Cor aleatória
        Color = color ?? GetRandomColor();
    }

    public void CalculateSeparation(List<Agent> agents)
    {
        Vector2 separation = Vector2.Zero;

        foreach (Agent other in agents)
        {
            // Ignora o próprio agente
            if (other == this)
                continue;

            // Distância considerando o contorno periódico
            Vector2 offset = GetToroidalOffset(other.Position - Position);

            float distance = offset.Length();

            // Considera apenas vizinhos dentro do raio de percepção
            if (distance <= 0 || distance >= PerceptionRadius)
                continue;

            // Força de afastamento
            separation -= offset / (distance * distance);
        }

        // Se não houver vizinhos próximos, mantém a direção atual
        if (separation.LengthSquared() > 0.0001f)
        {
            // Combina a direção atual com a força de separação
            Vector2 newDirection = Direction + Vector2.Normalize(separation);

            if (newDirection.LengthSquared() > 0.0001f)
                nextDirection = Vector2.Normalize(newDirection);
            else
                nextDirection = Direction;
        }
        else
        {
            nextDirection = Direction;
        }
    }


    public void CalculateFlocking(List<Agent> agents)
    {
        Vector2 separation = Vector2.Zero;
        Vector2 alignment = Vector2.Zero;

        int neighborCount = 0;

        foreach (Agent other in agents)
        {
            if (other == this)
                continue;

            // Distância considerando o contorno periódico
            Vector2 offset = GetToroidalOffset(other.Position - Position);

            float distanceSquared = offset.LengthSquared();

            if (distanceSquared <= 0 ||
                distanceSquared >= PerceptionRadius * PerceptionRadius)
                continue;

            // Separação
            separation -= offset / distanceSquared;

            // Alinhamento
            alignment += other.Direction;

            neighborCount++;
        }

        if (neighborCount == 0)
        {
            nextDirection = Direction;
            return;
        }

        // Força de separação
        Vector2 separationForce = separation.LengthSquared() > 0.0001f
            ? Vector2.Normalize(separation)
            : Vector2.Zero;

        // Direção média dos vizinhos
        Vector2 averageDirection = alignment / neighborCount;

        Vector2 alignmentForce = Vector2.Zero;

        if (averageDirection.LengthSquared() > 0.0001f)
        {
            averageDirection = Vector2.Normalize(averageDirection);
            alignmentForce = averageDirection - Direction;
        }

        // Combinação das regras
        Vector2 newDirection =
            Direction +
            separationForce +
            alignmentForce;

        nextDirection = newDirection.LengthSquared() > 0.0001f
            ? Vector2.Normalize(newDirection)
            : Direction;
    }


    public void Update(float deltaTime)
    {
        // Aplica a nova direção calculada
        Direction = nextDirection;

        // Movimentação
        Position += Direction * Speed * deltaTime;

        // Condições de contorno periódicas
        WrapPosition();
    }

    private Vector2 GetToroidalOffset(Vector2 offset)
    {
        float halfWidth = Bounds.Width / 2f;
        float halfHeight = Bounds.Height / 2f;

        if (offset.X > halfWidth)
            offset.X -= Bounds.Width;
        else if (offset.X < -halfWidth)
            offset.X += Bounds.Width;

        if (offset.Y > halfHeight)
            offset.Y -= Bounds.Height;
        else if (offset.Y < -halfHeight)
            offset.Y += Bounds.Height;

        return offset;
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
