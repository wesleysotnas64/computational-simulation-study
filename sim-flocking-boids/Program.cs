
using System.Numerics;
using Raylib_cs;

// =============================================
// CONFIGURAÇÕES DA JANELA
// =============================================

const int ScreenWidth = 1000;
const int ScreenHeight = 800;

const int SimulationWidth = 800;
const int PanelWidth = 200;

Raylib.InitWindow(
    ScreenWidth,
    ScreenHeight,
    "Boids - Flocking Simulation"
);

Raylib.SetTargetFPS(60);

// =============================================
// CORES
// =============================================

Color backgroundColor = new(8, 12, 22, 255);
Color panelColor = new(13, 19, 33, 255);
Color separatorColor = new(35, 48, 68, 255);
Color textColor = new(150, 170, 195, 255);

Color sliderBackground = new(35, 48, 68, 255);
Color sliderColor = new(70, 150, 220, 255);
Color buttonColor = new(35, 48, 68, 255);

// =============================================
// ÁREA DE SIMULAÇÃO
// =============================================

Rectangle simulationBounds = new(
    0, 0,
    SimulationWidth,
    ScreenHeight
);

// =============================================
// AGENTES
// =============================================

List<Agent> agents = [];

int qtdAgents = 100;
bool simulationStarted = false;

// =============================================
// ATRIBUTOS DOS AGENTES
// =============================================

float agentSize = 5f;
float agentSpeed = 100f;

float perceptionRadius = 30f;
float separationRadius = 12f;

float maxTurnRate = 120f;

float separationWeight = 1.5f;
float alignmentWeight = 1.0f;
float cohesionWeight = 0.5f;

// =============================================
// FUNÇÃO PARA CRIAR OS AGENTES
// =============================================

void CreateAgents()
{
    agents.Clear();

    for (int i = 0; i < qtdAgents; i++)
    {
        Agent agent = new(
            size: agentSize,
            bounds: simulationBounds
        );

        agent.Speed = agentSpeed;

        agent.PerceptionRadius = perceptionRadius;
        agent.SeparationRadius = separationRadius;

        agent.MaxTurnRate = maxTurnRate;

        agent.SeparationWeight = separationWeight;
        agent.AlignmentWeight = alignmentWeight;
        agent.CohesionWeight = cohesionWeight;

        agents.Add(agent);
    }

    simulationStarted = true;
}

// =============================================
// LOOP PRINCIPAL
// =============================================

while (!Raylib.WindowShouldClose())
{
    float deltaTime = Raylib.GetFrameTime();

    // -----------------------------------------
    // CONTROLES PELO TECLADO
    // -----------------------------------------


    if (Raylib.IsKeyPressed(KeyboardKey.One))
        ApplyPreset(1);

    if (Raylib.IsKeyPressed(KeyboardKey.Two))
        ApplyPreset(2);

    if (Raylib.IsKeyPressed(KeyboardKey.Three))
        ApplyPreset(3);

    if (Raylib.IsKeyPressed(KeyboardKey.Four))
        ApplyPreset(4);

    if (Raylib.IsKeyPressed(KeyboardKey.Five))
        ApplyPreset(5);


    // R: Reset
    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        agents.Clear();
        qtdAgents = 0;
        simulationStarted = false;
    }

    // W: Aumentar quantidade
    if (Raylib.IsKeyPressed(KeyboardKey.W))
    {
        qtdAgents += 50;
    }

    // S: Diminuir quantidade
    if (Raylib.IsKeyPressed(KeyboardKey.S))
    {
        qtdAgents = Math.Max(0, qtdAgents - 50);
    }

    // I: Iniciar simulação
    if (Raylib.IsKeyPressed(KeyboardKey.I))
    {
        CreateAgents();
    }

    // -----------------------------------------
    // ATUALIZAÇÃO DOS AGENTES
    // -----------------------------------------

    if (simulationStarted && agents.Count > 0)
    {
        // Aplicar os atributos atuais
        foreach (Agent agent in agents)
        {
            agent.Size = agentSize;
            agent.Speed = agentSpeed;

            agent.PerceptionRadius = perceptionRadius;
            agent.SeparationRadius = separationRadius;

            agent.MaxTurnRate = maxTurnRate;

            agent.SeparationWeight = separationWeight;
            agent.AlignmentWeight = alignmentWeight;
            agent.CohesionWeight = cohesionWeight;
        }

        // 1. Calcular comportamentos
        foreach (Agent agent in agents)
        {
            agent.CalculateFlocking(agents);
        }

        // 2. Atualizar posições e direções
        foreach (Agent agent in agents)
        {
            agent.Update(deltaTime);
        }
    }

    // =========================================
    // DESENHO
    // =========================================

    Raylib.BeginDrawing();
    Raylib.ClearBackground(backgroundColor);

    // -----------------------------------------
    // ÁREA DE SIMULAÇÃO
    // -----------------------------------------

    if (simulationStarted && agents.Count > 0)
    {
        foreach (Agent agent in agents)
        {
            agent.Draw();
        }
    }

    // -----------------------------------------
    // PAINEL LATERAL
    // -----------------------------------------

    Raylib.DrawRectangle(
        SimulationWidth,
        0,
        PanelWidth,
        ScreenHeight,
        panelColor
    );

    Raylib.DrawLine(
        SimulationWidth,
        0,
        SimulationWidth,
        ScreenHeight,
        separatorColor
    );

    // Cabeçalho
    Raylib.DrawText(
        "BOIDS CONTROL",
        812, 15, 16, textColor
    );

    Raylib.DrawLine(
        810, 37,
        990, 37,
        separatorColor
    );

    // -----------------------------------------
    // SLIDERS
    // -----------------------------------------

    agentSize = DrawSlider(
        "SIZE", agentSize, 1f, 15f, 55
    );

    agentSpeed = DrawSlider(
        "SPEED", agentSpeed, 10f, 300f, 125
    );

    perceptionRadius = DrawSlider(
        "PERCEPTION", perceptionRadius, 5f, 150f, 195
    );

    separationRadius = DrawSlider(
        "SEPARATION", separationRadius, 1f, 100f, 265
    );

    maxTurnRate = DrawSlider(
        "TURN RATE", maxTurnRate, 10f, 360f, 335
    );

    separationWeight = DrawSlider(
        "SEPARATION W.", separationWeight, 0f, 5f, 405
    );

    alignmentWeight = DrawSlider(
        "ALIGNMENT W.", alignmentWeight, 0f, 5f, 475
    );

    cohesionWeight = DrawSlider(
        "COHESION W.", cohesionWeight, 0f, 5f, 545
    );

    // -----------------------------------------
    // INFORMAÇÕES
    // -----------------------------------------

    Raylib.DrawLine(
        810, 620,
        990, 620,
        separatorColor
    );

    Raylib.DrawText(
        $"AGENTS: {agents.Count}",
        812, 635, 13, textColor
    );

    Raylib.DrawText(
        $"TARGET: {qtdAgents}",
        812, 655, 13, textColor
    );

    string status = simulationStarted
        ? "RUNNING"
        : "STOPPED";

    Raylib.DrawText(
        $"STATUS: {status}",
        812, 675, 12, textColor
    );

    // -----------------------------------------
    // BOTÕES DA INTERFACE
    // -----------------------------------------

    if (DrawButton("R", 810, 730, 42, 35))
    {
        agents.Clear();
        qtdAgents = 0;
        simulationStarted = false;
    }

    if (DrawButton("W", 856, 730, 42, 35))
    {
        qtdAgents += 50;
    }

    if (DrawButton("S", 902, 730, 42, 35))
    {
        qtdAgents = Math.Max(0, qtdAgents - 50);
    }

    if (DrawButton("I", 948, 730, 42, 35))
    {
        CreateAgents();
    }

    Raylib.EndDrawing();
}

Raylib.CloseWindow();


void ApplyPreset(int preset)
{
    switch (preset)
    {
        // Movimento individual, sem interação
        case 1:
            separationWeight = 0f;
            alignmentWeight = 0f;
            cohesionWeight = 0f;
            break;

        // Apenas separação
        case 2:
            separationWeight = 1.5f;
            alignmentWeight = 0f;
            cohesionWeight = 0f;
            break;

        // Apenas alinhamento
        case 3:
            separationWeight = 0f;
            alignmentWeight = 1.0f;
            cohesionWeight = 0f;
            break;

        // Apenas coesão
        case 4:
            separationWeight = 0f;
            alignmentWeight = 0f;
            cohesionWeight = 0.5f;
            break;

        // Três comportamentos combinados
        case 5:
            separationWeight = 1.5f;
            alignmentWeight = 1.0f;
            cohesionWeight = 0.5f;
            break;
    }
}


// =============================================
// FUNÇÕES DA INTERFACE
// =============================================

float DrawSlider(
    string label,
    float value,
    float minValue,
    float maxValue,
    int y)
{
    const int sliderX = 812;
    const int sliderWidth = 176;
    const int sliderHeight = 8;

    Vector2 mousePosition = Raylib.GetMousePosition();

    // Texto do atributo
    Raylib.DrawText(
        label,
        sliderX,
        y,
        12,
        textColor
    );

    // Valor atual
    Raylib.DrawText(
        value.ToString("F1"),
        sliderX + 125,
        y,
        12,
        Color.White
    );

    int trackY = y + 28;

    // Fundo do slider
    Raylib.DrawRectangle(
        sliderX,
        trackY,
        sliderWidth,
        sliderHeight,
        sliderBackground
    );

    // Normalizar valor
    float normalizedValue =
        (value - minValue) / (maxValue - minValue);

    normalizedValue = Math.Clamp(
        normalizedValue,
        0f,
        1f
    );

    // Posição do indicador
    int indicatorX = sliderX +
        (int)(normalizedValue * sliderWidth);

    // Barra preenchida
    Raylib.DrawRectangle(
        sliderX,
        trackY,
        indicatorX - sliderX,
        sliderHeight,
        sliderColor
    );

    // Indicador circular
    Raylib.DrawCircle(
        indicatorX,
        trackY + sliderHeight / 2,
        7,
        Color.White
    );

    // Verificar interação com o mouse
    bool mouseOverSlider =
        mousePosition.X >= sliderX - 5 &&
        mousePosition.X <= sliderX + sliderWidth + 5 &&
        mousePosition.Y >= trackY - 10 &&
        mousePosition.Y <= trackY + sliderHeight + 10;

    if (mouseOverSlider &&
        Raylib.IsMouseButtonDown(MouseButton.Left))
    {
        float mouseNormalized =
            (mousePosition.X - sliderX) / sliderWidth;

        mouseNormalized = Math.Clamp(
            mouseNormalized,
            0f,
            1f
        );

        value = minValue +
            mouseNormalized * (maxValue - minValue);
    }

    return value;
}

// =============================================
// BOTÕES
// =============================================

bool DrawButton(
    string label,
    int x,
    int y,
    int width,
    int height)
{
    Vector2 mousePosition = Raylib.GetMousePosition();

    bool mouseOver =
        mousePosition.X >= x &&
        mousePosition.X <= x + width &&
        mousePosition.Y >= y &&
        mousePosition.Y <= y + height;

    Color currentColor = mouseOver
        ? sliderColor
        : buttonColor;

    Raylib.DrawRectangle(
        x, y, width, height,
        currentColor
    );

    Raylib.DrawRectangleLines(
        x, y, width, height,
        separatorColor
    );

    int textWidth = Raylib.MeasureText(label, 16);

    Raylib.DrawText(
        label,
        x + (width - textWidth) / 2,
        y + 9,
        16,
        Color.White
    );

    return mouseOver &&
        Raylib.IsMouseButtonPressed(MouseButton.Left);
}
