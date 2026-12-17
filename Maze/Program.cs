using Microsoft.Win32.SafeHandles;
using System.Net;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace Maze
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Get the path to the level data file. 
            string basePath = AppContext.BaseDirectory;
            string levelData = Path.Combine(basePath, @"..\..\..\Levels.txt");

            const string startChar = "O";
            const string endChar = "E";
            const string incompleteEndChar = "e";
            const string starChar = "*";

            Vec2 anyPos = new Vec2(-1, -1);


            // Text file locating.
            int numberOfLevels = File.ReadAllLines(levelData).Length / 8;
            int levelNumber = 1;

            // Set up level terrain (including flags).
            string[,] tiles = GetTiles(levelData, levelNumber);
            Vec2 startPoint = FindTile(tiles, startChar);
            Vec2 endPoint = FindTile(tiles, endChar);

            // Set up entities (including player). 
            List<Entity> entities = GetEntities(levelData, levelNumber);
            Entity player = new Entity(levelNumber, "0", startPoint.x, startPoint.y);
            entities.Add(player);
            if (Exists(entities, "*", anyPos, levelNumber))
            {
                Replace(ref tiles, endChar, incompleteEndChar, anyPos);
            }

            while (true)
            {
                // Draw and get input. 
                DisplayTiles(tiles, entities, "Stage: " + levelNumber + "/" + numberOfLevels);
                char key = Console.ReadKey().KeyChar;

                // Move player. 
                Vec2 moveAmount = new Vec2(0, 0);
                if (key == 'a')
                {
                    moveAmount.x -= 1;
                }
                else if (key == 'd')
                {
                    moveAmount.x += 1;
                }
                else if (key == 'w')
                {
                    moveAmount.y -= 1;
                }
                else if (key == 's')
                {
                    moveAmount.y += 1;
                }
                // Reset level.
                else if (key == 'r')
                {
                    tiles = GetTiles(levelData, levelNumber);
                    entities = GetEntities(levelData, levelNumber);
                    entities.Add(player);
                    if (Exists(entities, "*", anyPos, levelNumber))
                    {
                        Replace(ref tiles, endChar, incompleteEndChar, anyPos);
                    }
                    player.position = startPoint;
                }
                // Debug mode.
                else if (key == 'z')
                {
                    // Get input.
                    Console.Clear();
                    string? input = "";
                    int result = 0;
                    while (!int.TryParse(input, out result) || result < 0 || result > numberOfLevels)
                    {
                        Console.Write("Enter level to warp to: ");
                        input = Console.ReadLine();
                    }

                    // Warp.
                    levelNumber = result;
                    tiles = GetTiles(levelData, levelNumber);
                    startPoint = FindTile(tiles, startChar);
                    endPoint = FindTile(tiles, endChar);
                    player.position = startPoint;
                    player.levelNumber = levelNumber;
                    entities = GetEntities(levelData, levelNumber);
                    entities.Add(player);
                    if (Exists(entities, "*", anyPos, levelNumber))
                    {
                        Replace(ref tiles, endChar, incompleteEndChar, anyPos);
                    }
                }

                player.Move(moveAmount, ref tiles, ref entities, endChar, incompleteEndChar, starChar, levelNumber);

                // Check if player has beaten the level.
                if (Equals(player.position, endPoint) && tiles[player.position.x, player.position.y] == "E")
                {
                    levelNumber += 1;
                    if (levelNumber > numberOfLevels)
                    {
                        EndGame();
                    }
                    else
                    {
                        tiles = GetTiles(levelData, levelNumber);
                        entities = GetEntities(levelData, levelNumber);
                        entities.Add(player);
                        startPoint = FindTile(tiles, startChar);
                        endPoint = FindTile(tiles, endChar);
                        player.position = startPoint;
                        player.levelNumber = levelNumber;
                        if (Exists(entities, "*", anyPos, levelNumber))
                        {
                            Replace(ref tiles, endChar, incompleteEndChar, anyPos);
                        }
                    }
                }
            }
        }


        static void EndGame()
        {
            Console.Clear();
            Console.WriteLine("Congratulations!\nYou have escaped the maze.");
            Environment.Exit(0);
        }


        static Vec2 FindTile(string[,] tiles, string tile)
        {
            for (int x = 0; x < tiles.GetLength(0); x += 1)
            {
                for (int y = 0; y < tiles.GetLength(1); y += 1)
                {
                    if (tiles[x, y] == tile)
                    {
                        return new Vec2(x, y);
                    }
                }
            }
            return new Vec2(-1, -1);
        }


        static string[,] GetTiles(string levelData, int levelNumber)
        {
            string[,] tiles = new string[16, 8];
            string[] lines = File.ReadAllLines(levelData);
            for (int y = (levelNumber - 1) * 8; y < (levelNumber) * 8; y += 1)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    string tile = Convert.ToString(lines[y][x]);
                    if (tile == "*")
                    {
                        tiles[x, y % 8] = ".";
                    }
                    else if (tile == "S")
                    {
                        tiles[x, y % 8] = "▓";
                    }
                    else if (tile == "W")
                    {
                        tiles[x, y % 8] = ".";
                    }
                    else
                    {
                        tiles[x, y % 8] = tile;
                    }
                }
            }
            return tiles;
        }


        static List<Entity> GetEntities(string levelData, int levelNumber)
        {
            List<Entity> entities = new List<Entity>();
            string[] lines = File.ReadAllLines(levelData);
            for (int y = (levelNumber - 1) * 8; y < (levelNumber) * 8; y += 1)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    string tile = Convert.ToString(lines[y][x]);
                    if (tile == "*")
                    {
                        entities.Add(new Entity(levelNumber, "*", x, y % 8)); 
                    }
                    else if (tile == "S")
                    {
                        entities.Add(new Entity(levelNumber, "S", x, y % 8));
                    }
                    else if (tile == "W")
                    {
                        entities.Add(new Entity(levelNumber, "W", x, y % 8));
                    }
                }
            }
            return entities;
        }


        static void DisplayTiles(string[,] tiles, List<Entity> entities, string title = "")
        {
            // Clear console so it can be updated. 
            Console.Clear();

            // Write stage number.
            if (title != "")
            {
                Console.WriteLine(title + "\n");
            }

            Console.WriteLine("+------------------+");
            Console.WriteLine("|▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓|");

            // Draw each tile, iterating through them. 
            for (int y = 0; y < tiles.GetLength(1); y++)
            {
                Console.Write("|▓");
                for (int x = 0; x < tiles.GetLength(0); x++)
                {
                    string entitySprite = IsEntityInSpace(entities, x, y);
                    if (entitySprite == "" || (entitySprite == "*" && tiles[x, y] == "░"))
                    {
                        Console.Write(tiles[x, y]);
                    }
                    else
                    {
                        if (entitySprite == "S" || entitySprite == "W")
                        {
                            Console.Write("▓");
                        }
                        else
                        {
                            Console.Write(entitySprite);
                        }
                    }
                }
                Console.Write("▓|\n");
            }

            Console.WriteLine("|▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓▓|");
            Console.WriteLine("+------------------+");
        }


        static string IsEntityInSpace(List<Entity> entities, int x, int y)
        {
            foreach (Entity entity in entities)
            {
                if (entity.position.x == x && entity.position.y == y)
                {
                    return entity.sprite;
                }
            }
            return "";
        }


        static void Eradicate(ref List<Entity> entities, string sprite)
        {
            for (int i = 0; i < entities.Count; i++)
            {
                if (entities[i].sprite == sprite)
                {
                    entities.RemoveAt(i);
                    i -= 1;
                }
            }
        }


        static bool Equals(Vec2 a, Vec2 b)
        {
            return a.x == b.x && a.y == b.y;
        }

        static bool Equals(Entity e1, Entity e2)
        {
            return e1.levelNumber == e2.levelNumber && Equals(e1.position, e2.position);
        }


        static bool Exists(List<Entity> entities, string sprite, Vec2 position, int levelNumber)
        {
            bool anyPosition = Equals(position, new Vec2(-1, -1));

            foreach (Entity entity in entities)
            {
                if (entity.sprite == sprite)
                {
                    if (Equals(entity.position, position) || anyPosition)
                    {
                        return true;
                    }
                }
            }
            return false;
        }


        static void Replace(ref string[,] tiles, string before, string after, Vec2 position)
        {
            bool anyPosition = Equals(position, new Vec2(-1, -1));

            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                for (int y = 0; y < tiles.GetLength(1); y++)
                {
                    if (tiles[x, y] == before && (Equals(new Vec2(x, y), position) || anyPosition))
                    {
                        tiles[x, y] = after;
                    }
                }
            }
        }


        public class Entity
        {
            public int levelNumber;
            public string sprite;
            public Vec2 position = new Vec2(0, 0);

            public void Move(Vec2 amount, ref string[,] tiles, ref List<Entity> entities, string endChar, string incompleteEndChar, string starChar, int levelNumber)
            {
                Vec2 anyPosition = new Vec2(-1, -1);

                position.x += amount.x;
                position.y += amount.y;

                if (position.x > 15)
                {
                    position.x = 15;
                }
                else if (position.x < 0)
                {
                    position.x = 0;
                }

                if (position.y > 7)
                {
                    position.y = 7;
                }
                else if (position.y < 0)
                {
                    position.y = 0;
                }

                // Collide player with walls.
                if (tiles[position.x, position.y] == "▓" && !Exists(entities, "S", position, levelNumber))
                {
                    position.x -= amount.x;
                    position.y -= amount.y;
                }
                else
                {
                    // Let player use push blocks.
                    if (tiles[position.x, position.y] == "░")
                    {
                        if (CanPush(tiles, position, amount))
                        {
                            Push(tiles, position, amount);
                        }
                        else
                        {
                            position.x -= amount.x;
                            position.y -= amount.y;
                        }
                    }

                    // Let the player collect stars.
                    for (int i = 0; i < entities.Count; i++)
                    {
                        Entity entity = entities[i];
                        // Check if it is a star on the same space.
                        if (Equals(position, entity.position) && entity.sprite == starChar)
                        {
                            // Consume the star.
                            entities.Remove(entity);
                            i--;

                            // Check if all stars have been consumed.
                            if (!Exists(entities, starChar, anyPosition, levelNumber))
                            {
                                Replace(ref tiles, incompleteEndChar, endChar, anyPosition);
                            }
                        }
                    }
                }

                // Check if found secret.
                if (Exists(entities, "S", position, levelNumber))
                {
                    Replace(ref tiles, "▓", ".", position);
                    Eradicate(ref entities, "S");
                    Eradicate(ref entities, "W");
                }
            }

            public Entity(int levelNumber, string sprite, int x, int y)
            {
                this.levelNumber = levelNumber;
                this.sprite = sprite;
                position.x = x;
                position.y = y;
            }
        }


        static void Push(string[,] tiles, Vec2 position, Vec2 amount)
        {
            Vec2 logicPosition = new Vec2(position.x + amount.x, position.y + amount.y);
            while (tiles[logicPosition.x, logicPosition.y] == "░")
            {
                logicPosition = new Vec2(logicPosition.x + amount.x, logicPosition.y + amount.y);
            }
            while (logicPosition != position)
            {
                tiles[logicPosition.x, logicPosition.y] = "░";
                logicPosition = new Vec2(logicPosition.x - amount.x, logicPosition.y - amount.y);
            }
            tiles[logicPosition.x, logicPosition.y] = ".";
        }


        static bool CanPush(string[,] tiles, Vec2 position, Vec2 amount)
        {
            Vec2 pushPosition = new Vec2(position.x + amount.x, position.y + amount.y);
            // World boundaries.
            if (pushPosition.x < 0 || pushPosition.x > 15 || pushPosition.y < 0 || pushPosition.y > 7)
            {
                return false;
            }
            // Solid wall.
            else if (tiles[pushPosition.x, pushPosition.y] == "▓")
            {
                return false;
            }
            // Chain of blocks.
            else if (tiles[pushPosition.x, pushPosition.y] == "░")
            {
                return CanPush(tiles, pushPosition, amount);
            }
            // Empty space.
            else
            {
                return true;
            }
        }


        public record struct Vec2(int x, int y);
    }
}