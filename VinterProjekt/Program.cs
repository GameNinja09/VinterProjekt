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

Raylib.InitWindow(1000, 800, "A circle?? In the triangle factory??");

Vector2 movement = new(0, 0);

float speed = 10f; //orginal speed = 10f

bool Collide = false;



float timeSincelastL = 0f;
float timeBetweenL = 100f;


Char p1 = new();

Room r1 = new();



Laser l3 = new(new(1, 0));
Laser l4 = new(new(0, 1));

fall f1 = new();


Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    l3.Update();
    l4.Update();



    Raylib.BeginDrawing();
    r1.Draw();
    p1.DrawChar();



    movement = Vector2.Zero;
    if (Raylib.IsKeyDown(KeyboardKey.Right) || Raylib.IsKeyDown(KeyboardKey.D)) movement.X = 10;
    if (Raylib.IsKeyDown(KeyboardKey.Left) || Raylib.IsKeyDown(KeyboardKey.A)) movement.X = -10;
    if (Raylib.IsKeyDown(KeyboardKey.Up) || Raylib.IsKeyDown(KeyboardKey.W)) movement.Y = -10;
    if (Raylib.IsKeyDown(KeyboardKey.Down) || Raylib.IsKeyDown(KeyboardKey.S)) movement.Y = 10;
    //förflyttning

    if (movement.Length() > 0) movement = Vector2.Normalize(movement);

    movement *= speed;
    p1.position += movement;

    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.LeftWall)) p1.position.X = 80;
    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.RightWall)) p1.position.X = 920;
    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.TopWall)) p1.position.Y = 80;
    if (Raylib.CheckCollisionCircleRec(p1.position, p1.Rad, r1.BottomWall)) p1.position.Y = 720;
    //väggar stoppar dig

    l3.Draw();//
    l4.Draw();//

    f1.Draw();

    timeSincelastL = timeSincelastL + 0.5f;
    if (timeSincelastL > timeBetweenL)
    {
        // L1.DrawL();
        // L1.Move();

        timeSincelastL = 0;
    }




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

    public void Draw() //Rita ut rummet
    {
        Raylib.ClearBackground(ground);
        Raylib.DrawRectangleRec(LeftWall, Wallcolor);
        Raylib.DrawRectangleRec(RightWall, Wallcolor);
        Raylib.DrawRectangleRec(TopWall, Wallcolor);
        Raylib.DrawRectangleRec(BottomWall, Wallcolor);
    }
}

class Char //innehåller position/spawn/färg/storlek för karaktär
{
    public Vector2 position = new(450, 600);

    public Color PCol = new(0, 159, 224); //färg
    public int Rad = 30;
    public void DrawChar() //rita ut karaktären
    {
        Raylib.DrawCircleV(position, Rad, PCol); //XPos, YPos, Rad, col
    }
}



class Laser
{
    Color LCol = new(252, 198, 3);
    Rectangle rect;
    float speed = 20f;
    Vector2 direction;

    public Laser(Vector2 dir)
    {
        direction = dir;

        rect = new(0, 0, 50 + (150 * direction.X), 50 + (150 * direction.Y)); //rect är beroende på om l3/l4 är (1,0)(höger) eller (0,1)(rakt ner)

        Reposition();
    }

    public void Update()
    {
        rect.Position += direction * speed; //rektangelns position är beroende på dess rikting (höfer eller neråt) och farten
        if (rect.Position.X > Raylib.GetScreenWidth() || rect.Position.Y > Raylib.GetScreenHeight())
        {
            Reposition(); //kör reposition då hela lasern åker utanför skärmen
        }
    }

    public void Reposition()
    {
        int height = Raylib.GetScreenHeight();

        rect.X = Random.Shared.Next(0, (int)(direction.Y * Raylib.GetScreenWidth() /*+ 1*/)) - 50; //får ta och fråga micke angående +1
        rect.Y = Random.Shared.Next(0, (int)(direction.X * height + 1));
        /*då reposition() körs så slumpas ett tal mellan noll och en y-position, där spawnar lasern*/
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(rect, LCol); //rita ut lasern med rect och LCol
    }
}

// class Atk // Klassen för attacker (gammal sak)
// {
//     Color LCol = new(252, 198, 3);
//     Rectangle HLazer;
//     Rectangle VLazer;
//     float LSpeed = 30f;

//     public Atk() //denna konstruktor kallar på metoden Move();
//     {
//         Move();
//     }

//     public void Move() //slumpar position för var laser spawnar
//     {
//         float RanLXPos = Random.Shared.Next(1001);
//         float RanLYPos = Random.Shared.Next(801);

//         HLazer = new(RanLXPos, 0, 50, 200);
//         VLazer = new(0, RanLYPos, 200, 50);
//     }

//     public void DrawL() //slumpar vilken laser som ritas ut.
//     {
//         int LRandom = Random.Shared.Next(2);
//         if (LRandom == 0)
//         {
//             Raylib.DrawRectangleRec(HLazer, LCol);
//         }
//         if (LRandom == 1)
//         {
//             Raylib.DrawRectangleRec(VLazer, LCol);

//         }

//     }

// }

class fall
{
    Color PitCol = new(0, 0, 0);
    // Rectangle pit = new(100, 500, 100, 100);
    Rectangle rect;
    int FXPos = Random.Shared.Next(50, Raylib.GetScreenWidth() - 50);
    int FYPos = Random.Shared.Next(50, Raylib.GetScreenHeight() - 50);

    public fall(/*int FX, int FY*/)
    {
        // FXPos = FX;
        // FYPos = FY;

        rect = new(FXPos, FYPos, 100, 100);
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(rect, PitCol);
    }

    public void placeIt()
    {
        int FXPos = Random.Shared.Next(50, Raylib.GetScreenWidth() - 50);
        int FYPos = Random.Shared.Next(50, Raylib.GetScreenHeight() - 50);
    }

}