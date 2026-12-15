
using Raylib_cs;

// Configurações da janela
const int ScreenWidth = 800;
const int ScreenHeight = 850;
const int HeaderHeight = 50;

Raylib.InitWindow(ScreenWidth, ScreenHeight, "Boids - Flocking Simulation");
Raylib.SetTargetFPS(60);

// Cores da interface
Color backgroundColor = new(8, 12, 22, 255);
Color headerColor = new(13, 19, 33, 255);
Color separatorColor = new(35, 48, 68, 255);
Color textColor = new(150, 170, 195, 255);

// Área de simulação
Rectangle simulationBounds = new(
    0, HeaderHeight,
    ScreenWidth, ScreenHeight - HeaderHeight
);

// Criação dos agentes
List<Agent> agents = [];
int qtdAgents = 100;

for (int i = 0; i < qtdAgents; i++)
{
    agents.Add(new Agent(
        size: 5f,
        bounds: simulationBounds
    ));
}

// Loop principal
while (!Raylib.WindowShouldClose())
{
    float deltaTime = Raylib.GetFrameTime();

    // 1. Calcular o comportamento de todos os agentes
    foreach (Agent agent in agents)
    {
        agent.CalculateSeparation(agents);
    }

    // 2. Atualizar a posição e direção de todos os agentes
    foreach (Agent agent in agents)
    {
        agent.Update(deltaTime);
    }

    Raylib.BeginDrawing();
    Raylib.ClearBackground(backgroundColor);

    // Desenhar os agentes
    foreach (Agent agent in agents)
    {
        agent.Draw();
    }

    // Cabeçalho
    Raylib.DrawRectangle(
        0, 0, ScreenWidth, HeaderHeight, headerColor
    );

    Raylib.DrawLine(
        0, HeaderHeight,
        ScreenWidth, HeaderHeight,
        separatorColor
    );

    // Informações
    Raylib.DrawText("BOIDS SIMULATION", 15, 17, 16, textColor);
    Raylib.DrawText($"AGENTS: {qtdAgents}", 580, 18, 13, textColor);
    Raylib.DrawText($"FPS: {Raylib.GetFPS()}", 700, 18, 13, textColor);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();
