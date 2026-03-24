using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game2
{
    internal class Seaweed : GameObject
    {
        private int randomTimeMovement = 10;
        private int randomDir = 0;
        static private int seaweedCount = 0;
        static private int SEAWEED_MAX = 15;
        public Seaweed() : base(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\vodorasli.gif", 1, 32)
        {
            if ( seaweedCount >= SEAWEED_MAX)
            {
                isAlive = false;
                return;
            }
           
            pictureBox.Location = new System.Drawing.Point(rand.Next(0, Form1.WIDTH), rand.Next(0, Form1.HEIGHT));
           //pictureBox.Size = new System.Drawing.Size(32, 32);
            seaweedCount++;
        }
        public void MoveRandomly()
        {
            if (randomTimeMovement == 0)
            {
               
                randomDir = rand.Next(0, 4); // 0: right, 1: left, 2: up, 3: down
                randomTimeMovement = rand.Next(20, 100); // Set random duration for this direction

            }
            else
            {
                randomTimeMovement--;
            }
            switch (randomDir)
            {
                case 0:
                    Move(DirectionType.Right);
                    break;
                case 1:
                    Move(DirectionType.Left);
                    break;
                case 2:
                    Move(DirectionType.Up);
                    break;
                case 3:
                    Move(DirectionType.Down);
                    break;
            }
        }


        override public void onCollision(ref List<GameObject> gameobjects)
        {
            foreach (GameObject gameObject in gameobjects)
            {
                if (gameObject == this) continue;

                if (this.pictureBox.Bounds.IntersectsWith(gameObject.pictureBox.Bounds))
                {
                    if (gameObject is Player || gameObject is Enemy)
                    {
                        isAlive = false;
                        seaweedCount--;
                    }
                  

                }
               
            }
        }
    }
}