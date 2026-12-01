/*
Fack allt annat om vad jag tänkte innan, OVERHAUL.

Cutscene:
    Du är blå cirkel som på något sätt befinner sig i en röd triangel-fabrik.

    En AI får syn på dig och säger "a circle?? osv." 
    chefen för placet (också en AI) dyker upp och tycker "OH HELL NAW!! GET THAT SHIT OUT OF HERE"

GP:
    bullet-hell style zelda bossfight där du för det mesta undviker lasrar och pistolskott (project buzzkill), kanske måste blocka. Blocken får gå på en timer

*/


using System.Numerics;
using Raylib_cs;

Char p1 = new();

Room r1 = new();

Vector2 movement = new(0, 0);

Raylib.InitWindow(1000, 800, "A circle?? In the triangle factory??");
Raylib.SetTargetFPS(60);



while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    r1.Draw();
    p1.DrawChar();

    movement = Vector2.Zero;
    if (Raylib.IsKeyDown(KeyboardKey.Right) || Raylib.IsKeyDown(KeyboardKey.D)) movement.X = 10; 
    if (Raylib.IsKeyDown(KeyboardKey.Left) || Raylib.IsKeyDown(KeyboardKey.A) ) movement.X = -10;
    if (Raylib.IsKeyDown(KeyboardKey.Up) || Raylib.IsKeyDown(KeyboardKey.W)) movement.Y = -10;
    if (Raylib.IsKeyDown(KeyboardKey.Down) || Raylib.IsKeyDown(KeyboardKey.S)) movement.Y = 10;


    p1.position += movement;

    

    Raylib.EndDrawing();
}

class Room
{
    Color ground = new(67, 75, 94);
    Color Wallcolor = new(28, 41, 71);
    Rectangle LeftWall = new(0, 0, 50, 800);
    Rectangle RightWall = new(950, 0, 50, 800);
    Rectangle TopWall = new(0, 0, 1000, 50);
    Rectangle BottomWall = new(0, 750, 1000, 50);

    public void Draw()
    {
        Raylib.ClearBackground(ground);
        Raylib.DrawRectangleRec(LeftWall, Wallcolor);
        Raylib.DrawRectangleRec(RightWall, Wallcolor);
        Raylib.DrawRectangleRec(TopWall, Wallcolor);
        Raylib.DrawRectangleRec(BottomWall, Wallcolor);
    }
}

class Char
{
    public Vector2 position= new(450, 600);
    
    Color PCol = new(0, 159, 224);

    int Rad = 30;

    // int XPos = 450;
    // int YPos = 600;

    // Size = new(450, 350, 50, 50);

    public void DrawChar()
    {
        Raylib.DrawCircleV(position, Rad, PCol); //XPos, YPos, Rad, col
    }
}