
using System.Numerics;
using Raylib_cs;

public class Agent
{
    public Vector2 Position { get; set; }
    public Vector2 Direction { get; set; }

    public Color Color { get; set; }

    public float Size { get; set; }
    public float Speed { get; set; }

    // Parâmetros de percepção
    public float PerceptionRadius { get; set; } = 30f;
    public float SeparationRadius { get; set; } = 12f;

    // Parâmetros de comportamento
    public float MaxTurnRate { get; set; } = 120f;

    public float SeparationWeight { get; set; } = 1.5f;
    public float AlignmentWeight { get; set; } = 1.0f;
    public float CohesionWeight { get; set; } = 0.5f;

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

    public void CalculateFlocking(List<Agent> agents)
    {
        Vector2 separation = Vector2.Zero;
        Vector2 alignment = Vector2.Zero;
        Vector2 cohesion = Vector2.Zero;

        int neighborCount = 0;
        int separationCount = 0;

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

            // 1. Separação: considera apenas vizinhos muito próximos
            if (distanceSquared < SeparationRadius * SeparationRadius)
            {
                separation -= offset / distanceSquared;
                separationCount++;
            }

            // 2. Alinhamento: soma as direções dos vizinhos
            alignment += other.Direction;

            // 3. Coesão: soma os deslocamentos até os vizinhos
            cohesion += offset;

            neighborCount++;
        }

        // Calcula a força de separação
        Vector2 separationForce = Vector2.Zero;

        if (separationCount > 0 &&
            separation.LengthSquared() > 0.0001f)
        {
            separationForce = Vector2.Normalize(separation);
        }

        // Calcula a força de alinhamento
        Vector2 alignmentForce = Vector2.Zero;

        if (neighborCount > 0)
        {
            Vector2 averageDirection = alignment / neighborCount;

            if (averageDirection.LengthSquared() > 0.0001f)
            {
                averageDirection = Vector2.Normalize(averageDirection);
                alignmentForce = averageDirection - Direction;
            }
        }

        // Calcula a força de coesão
        Vector2 cohesionForce = Vector2.Zero;

        if (neighborCount > 0)
        {
            Vector2 averageOffset = cohesion / neighborCount;

            if (averageOffset.LengthSquared() > 0.0001f)
            {
                cohesionForce = Vector2.Normalize(averageOffset);
            }
        }

        // Combina as três regras com pesos individuais
        Vector2 newDirection =
            Direction +
            separationForce * SeparationWeight +
            alignmentForce * AlignmentWeight +
            cohesionForce * CohesionWeight;

        // Armazena a direção desejada
        nextDirection = newDirection.LengthSquared() > 0.0001f
            ? Vector2.Normalize(newDirection)
            : Direction;
    }

    public void Update(float deltaTime)
    {
        // Limita a velocidade de rotação
        float maxRadiansDelta =
            MaxTurnRate * MathF.PI / 180f * deltaTime;

        Direction = RotateTowards(
            Direction,
            nextDirection,
            maxRadiansDelta
        );

        // Movimentação
        Position += Direction * Speed * deltaTime;

        // Condições de contorno periódicas
        WrapPosition();
    }

    private static Vector2 RotateTowards(
        Vector2 current,
        Vector2 target,
        float maxRadiansDelta)
    {
        float cross = current.X * target.Y - current.Y * target.X;
        float dot = Vector2.Dot(current, target);

        float angle = MathF.Atan2(cross, dot);

        float rotation = Math.Clamp(
            angle,
            -maxRadiansDelta,
            maxRadiansDelta
        );

        float cos = MathF.Cos(rotation);
        float sin = MathF.Sin(rotation);

        Vector2 result = new(
            current.X * cos - current.Y * sin,
            current.X * sin + current.Y * cos
        );

        return Vector2.Normalize(result);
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
