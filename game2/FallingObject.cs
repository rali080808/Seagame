using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game2
{
    internal class FallingObject : GameObject
    {
        public bool isGood;
        public FallingObject() : base(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\diamand.gif", 2)
        {
            
            int num = rand.Next(0, 3);
            switch (num)
            {
                case 0:
                    pictureBox.Image = new Bitmap(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\diamand.gif");
                    isGood = true;
                    break;
                case 1:
                    pictureBox.Image = new Bitmap(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\bottle.gif");
                    isGood = false;
                    break;
                case 2:
                    pictureBox.Image = new Bitmap(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\paper.gif");
                    isGood = false;
                    break;
            }
            pictureBox.Location = new System.Drawing.Point(new Random().Next(0, Form1.WIDTH - pictureBox.Width), 0);
        }
        public void Fall()
        {
            Move(DirectionType.Down);
        }
        public override void onCollision(ref List<GameObject> gameobjects)
        {
            foreach (GameObject gameObject in gameobjects)
            {
                if (gameObject == this) continue;
                if (gameObject is FallingObject) continue;
                if (gameObject is Seaweed) continue;
                if (this.pictureBox.Bounds.IntersectsWith(gameObject.pictureBox.Bounds))
                {
                    isAlive = false;
                }
            }
        }
    }
}
