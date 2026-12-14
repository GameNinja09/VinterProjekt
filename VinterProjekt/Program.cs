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

Vector2 movement = new(0, 0);

float speed = 10f;

bool Collide = false;



float timeSincelastL = 0f;
float timeBetweenL = 100f;


Char p1 = new();

Room r1 = new();

Atk L1 = new();


Raylib.InitWindow(1000, 800, "A circle?? In the triangle factory??");
Raylib.SetTargetFPS(60);



while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    r1.Draw();
    p1.DrawChar();


    movement = Vector2.Zero;
    if (Raylib.IsKeyDown(KeyboardKey.Right) || Raylib.IsKeyDown(KeyboardKey.D)) movement.X = 10;
    if (Raylib.IsKeyDown(KeyboardKey.Left) || Raylib.IsKeyDown(KeyboardKey.A)) movement.X = -10;
    if (Raylib.IsKeyDown(KeyboardKey.Up) || Raylib.IsKeyDown(KeyboardKey.W)) movement.Y = -10;
    if (Raylib.IsKeyDown(KeyboardKey.Down) || Raylib.IsKeyDown(KeyboardKey.S)) movement.Y = 10;

    if (movement.Length() > 0) movement = Vector2.Normalize(movement);

    movement *= speed;
    p1.position += movement;

    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.LeftWall))
        p1.position.X = 80;

    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.RightWall))
        p1.position.X = 920;

    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.TopWall))
        p1.position.Y = 80;

    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.BottomWall))
        p1.position.Y = 720;


    // Atk a = new();

    timeSincelastL = timeSincelastL + 0.5f;
    if (timeSincelastL > timeBetweenL)
    {
        L1.DrawL();
        L1.Move();

        timeSincelastL = 0;
    }


    // timeSincelastL +=
    //time.deltaTime

    Raylib.EndDrawing();
}

class Room
{
    Color ground = new(194, 194, 194);
    Color Wallcolor = new(94, 94, 94);
    public Rectangle LeftWall = new(0, 0, 50, 800);
    public Rectangle RightWall = new(950, 0, 50, 800);
    public Rectangle TopWall = new(0, 0, 1000, 50);
    public Rectangle BottomWall = new(0, 750, 1000, 50);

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
    public Vector2 position = new(450, 600);

    public Color PCol = new(0, 159, 224);
    public int Rad = 30;
    public void DrawChar()
    {
        Raylib.DrawCircleV(position, Rad, PCol); //XPos, YPos, Rad, col
    }
}

class Atk // 
{
    Color LCol = new(252, 198, 3);
    Rectangle HLazer;
    Rectangle VLazer;

    public Atk() {
        Move();
    }

    public void Move ()
    {
        float RanLXPos = Random.Shared.Next(1001);
        float RanLYPos = Random.Shared.Next(801);

        HLazer = new(RanLXPos, 0, 50, 200);
        VLazer = new(0, RanLYPos, 200, 50);
    }

    public void DrawL()
    {
        int LRandom = Random.Shared.Next(2);
        if (LRandom == 0)
        {
            Raylib.DrawRectangleRec(HLazer, LCol);
        }
        if (LRandom == 1)
        {
            Raylib.DrawRectangleRec(VLazer, LCol);
        }

    }

}