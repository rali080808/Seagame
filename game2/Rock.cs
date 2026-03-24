using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game2
{
    public class Rock : GameObject
    {
        
        public Rock() : base(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\rock.gif", 0, 32) 
        {
            

            int rockX =  rand.Next(0, Form1.WIDTH - size) ;
            int rockY = rand.Next(50, Form1.HEIGHT - size-120);

            while ( Form1.map[rockX , rockY ] == 'r' || Form1.map[rockX +size , rockY] == 'r' || Form1.map[rockX , rockY+ size] == 'r' || Form1.map[rockX + size, rockY +size] == 'r')
            {
                rockX = rand.Next(0, Form1.WIDTH - size)  ;
                rockY = rand.Next(100, Form1.HEIGHT - size-120) ;
            }
            for ( int x = rockX; x < rockX + size; x += 1)
                for ( int y = rockY; y < rockY + size; y += 1)
                  Form1.map[x,y] = 'r';

            pictureBox.Location = new System.Drawing.Point(rockX,rockY);
        }
        public void removeRockFromMap()
        {
            int rockX = pictureBox.Location.X;
            int rockY = pictureBox.Location.Y;
            for (int x = rockX; x < rockX + size; x += 1)
                for (int y = rockY; y < rockY + size; y += 1)
                    if ( x < 800 || y < 300) Form1.map[x , y ] = '#';
            pictureBox.Dispose();


            for (int i = 0; i < Form1.HEIGHT; i += 16)
            {
                for (int j = 0; j < Form1.WIDTH; j += 16)
                {

                    Console.Write(Form1.map[j, i]);
                }
                Console.WriteLine();
            }
        }
        public override void onCollision(ref List<GameObject> gameobjects)
        {
            foreach (GameObject gameObject in gameobjects)
            {
                if (gameObject == this) continue;
                if (this.pictureBox.Bounds.IntersectsWith(gameObject.pictureBox.Bounds)) { 
                    if (gameObject is FallingObject)
                {
                         this.isAlive = false;
                        removeRockFromMap();
                        break;
                }
                }
            }
        }
    }
}
