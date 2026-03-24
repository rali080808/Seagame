using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game2
{
    public static class BFS
    {
        private static Queue<BFSstate> q;
        private static bool[,] visited;
        private static Direction[] directions; 
        private static Direction[,] previous; 
        public static Stack<Direction> bfs(Enemy enemy, Player player)
        {
            int speed = enemy.SPEED_set;
            directions = new Direction[4] { new Direction(0, speed), new Direction(speed, 0), new Direction(0, -speed), new Direction(-speed, 0) }; //new Direction(-speed/2, -speed/2), new Direction(-speed/2, speed/2), new Direction(speed/2, -speed/2), new Direction(speed/2, speed/2)};
            Direction playerDir = enemy.PlayerDirection(player, Difficulty.easy);
            q = new Queue<BFSstate>();
            q.Enqueue(new BFSstate(0, enemy.pictureBox.Location.X, enemy.pictureBox.Location.Y));
            int size = enemy.pictureBox.Size.Width;
           
            visited = new bool[Form1.WIDTH*2, Form1.HEIGHT*2];
          
            previous = new Direction[Form1.WIDTH*2, Form1.HEIGHT*2];
                previous[enemy.pictureBox.Location.X, enemy.pictureBox.Location.Y] = new Direction(-1, -1);
            visited[enemy.pictureBox.Location.X, enemy.pictureBox.Location.Y] = true;
                while (q.Count != 0)
                {
                    int curX = q.Peek().X;
                    int curY = q.Peek().Y;
                    int curDistance = q.Peek().Distance;

                    q.Dequeue();
                    if (curX- enemy.pictureBox.Width < player.pictureBox.Location.X && curX + enemy.pictureBox.Width > player.pictureBox.Location.X && curY - enemy.pictureBox.Width < player.pictureBox.Location.Y && curY + enemy.pictureBox.Width > player.pictureBox.Location.Y)
                    {
                        Stack<Direction> path = new Stack<Direction>();
                    Direction dir = new Direction(curX, curY);
                        while (previous[dir.x, dir.y].x != -1 && previous[dir.x, dir.y].y != -1)
                        {
                            Direction moveDir = new Direction(dir.x - previous[dir.x, dir.y].x, dir.y - previous[dir.x, dir.y].y);
                            path.Push(moveDir);
                            dir = new Direction(previous[dir.x, dir.y].x, previous[dir.x, dir.y].y);
                             Console.WriteLine($"prev {dir.x}, {dir.y}");
                        }
                        return path;
                    }
                    foreach (Direction dir in directions)
                    {
                        int newX = curX + dir.x;
                        int newY = curY + dir.y;
                        if (newX < 0 || newY < 0 || newX >= Form1.WIDTH - size || newY >= Form1.HEIGHT - size-size*2)
                            continue;
                        if (visited[newX, newY])
                            continue;

                        if (Form1.map[newX , newY ] == 'r' ) continue;
                         
                         if (Form1.map[newX + size, newY ] == 'r') continue;

                         if (Form1.map[newX , newY + size] == 'r') continue;

        
                          if (Form1.map[newX + size/2, newY ] == 'r') continue;

                         if (Form1.map[newX, newY + size / 2] == 'r') continue;

                           if (Form1.map[newX + size, newY +size] == 'r') continue;

                           visited[newX, newY] = true;
                        q.Enqueue(new BFSstate(curDistance + 1, newX, newY));
                        previous[newX, newY] = new Direction(curX, curY);
                    } 
                } 
                return new Stack<Direction>();
            }
        }
    }
