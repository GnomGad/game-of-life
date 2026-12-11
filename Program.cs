using System.Numerics;
using Raylib_cs;

#if BROWSER
using System.Runtime.InteropServices.JavaScript;
#endif

namespace GameOfLife;

internal static partial class Program
{
    const int SCREEN_WIDTH = 800;
    const int SCREEN_HEIGHT = 800;
    const string TITLE = "Game of life";
    const int CELL_SIZE = 10;

    static Game game = null!;
    static float accumulator = 0f;
    static float generationInterval = 0.1f;

    public static void Main()
    {
        Raylib.InitWindow(SCREEN_WIDTH, SCREEN_HEIGHT, TITLE);
        game = new Game(SCREEN_WIDTH, SCREEN_HEIGHT, CELL_SIZE);

#if !BROWSER
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            UpdateFrame();
        }

        Raylib.CloseWindow();
#endif
    }

#if BROWSER
    [JSExport]
#endif
    public static void UpdateFrame()
    {
        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            Vector2 mousePos = Raylib.GetMousePosition();
            int row = (int)(mousePos.Y / CELL_SIZE);
            int column = (int)(mousePos.X / CELL_SIZE);
            game.ToggleCell(row, column);
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            game.ToggleRunningState();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.N) && !game.IsRunning)
        {
            game.NextGeneration();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            game.RestartGame();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.C))
        {
            game.ClearGrid();
        }

        if (game.IsRunning)
        {
            accumulator += Raylib.GetFrameTime();

            while (accumulator >= generationInterval)
            {
                game.NextGeneration();
                accumulator -= generationInterval;
            }
        }

#if !BROWSER
        Raylib.SetWindowTitle(TITLE + " gen: " + game.Generation);
#endif

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Gray);
        game.Draw();

#if BROWSER
        Raylib.DrawText($"Generation: {game.Generation}", 10, 10, 20, Color.White);
#endif
        Raylib.EndDrawing();
    }
}