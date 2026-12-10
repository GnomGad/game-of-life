using System.Numerics;
using Raylib_cs;

namespace GameOfLife;

internal static class Program
{
    public static void Main()
    {
        const int SCREEN_WIDTH = 1000;
        const int SCREEN_HEIGHT = 1000;
        const string TITLE = "Game of life";
        const int CELL_SIZE = 10;
        Color bgColor = Color.Gray;

        Raylib.InitWindow(SCREEN_WIDTH, SCREEN_HEIGHT, TITLE);
        Raylib.SetTargetFPS(60);
        Game game = new Game(SCREEN_WIDTH, SCREEN_HEIGHT, CELL_SIZE);

        float accumulator = 0f;
        float generationInterval = 0.1f;

        while (!Raylib.WindowShouldClose())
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

            Raylib.SetWindowTitle(TITLE + " gen: " + game.Generation);
            Raylib.BeginDrawing();
            Raylib.ClearBackground(bgColor);
            game.Draw();
            Raylib.EndDrawing();
        }


        Raylib.CloseWindow();
    }
}