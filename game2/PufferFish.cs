using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game2
{
    public  class PufferFish : Enemy
    {
      public  Stack<Direction> nextStep;
        private int halfpopped = 0;     
        public PufferFish(int type) : base(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\strashnatopka.gif",2, 32)
        {
            if (type == 1)
            { pictureBox.Location = new Point(200, 200); 
            pictureBox.Image = new Bitmap(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\chervenamigashtatopka.gif"); }

            else{
                pictureBox.Location = new Point(rand.Next(0, Form1.WIDTH), rand.Next(0, Form1.HEIGHT)); }
        }

        override public void specialPower( )
        {
            
            specialPowerLeft = 80;
            if (specialPowerActivated) return;
            halfpopped = 0;
            size = 64;
            pictureBox.Size = new Size(64, 64);
            specialPowerActivated = true;
            SPEED_set =6;
        }
        override public void deactivateSpecialPower( )
        {
            if (!specialPowerActivated) return;
            size = 32;
            pictureBox.Size = new Size(32, 32);
            specialPowerActivated = false;
            SPEED_set = 2;
        }
        override public void MoveTowards(GameObject gameObject)
        {
            Direction dir = PlayerDirection(gameObject as Player);
            int x = pictureBox.Location.X;
            int y = pictureBox.Location.Y;
            if (dir.x > 0 && Form1.map[x + SPEED_set * 2 + pictureBox.Size.Width, y] != 'r' && Form1.map[x + SPEED_set * 2 + pictureBox.Size.Width, y + size] != 'r')
            {
                specialPowerLeft--;
                Move(DirectionType.Right);

            }
            else if (dir.x < 0 && Form1.map[Math.Max(0, x - SPEED_set * 2), y] != 'r' && Form1.map[Math.Max(0, x - SPEED_set * 2), y + size] != 'r')
            {
                specialPowerLeft--;
                Move(DirectionType.Left);

            }
            else if (dir.y > 0)
            {
                specialPowerLeft--; 
                Move(DirectionType.Down);
            }
            else if (dir.y < 0)
            {
                specialPowerLeft--; 
                Move(DirectionType.Up);
            }
            if (specialPowerLeft <= 0) deactivateSpecialPower();
            
        }
        override public Direction PlayerDirection(Player player, Difficulty? difficulty = null)
        {
            difficulty = difficulty ?? Form1.difficulty;
            if (difficulty == Difficulty.easy )
            { 
                return base.PlayerDirection(player, difficulty);
            }
            else
            {
                if ((nextStep == null || nextStep.Count() == 0 || (difficulty == Difficulty.hard && halfpopped == 0)) && pathNotFoundInARowCounter < 5)
                {
                    nextStep = BFS.bfs(this, player); 
                    if ( difficulty == Difficulty.hard)
                        halfpopped = nextStep.Count() / 2; 
                }
                if (nextStep == null || nextStep.Count() == 0)
                {
                    pathNotFoundInARowCounter++;
                    return new Direction(0, 0);
                }
               
                if (specialPowerLeft <= 0 && specialPowerActivated)
                {
                    deactivateSpecialPower();
                }
                pathNotFoundInARowCounter = 0;

                Direction dir = nextStep.Peek();
               if ( difficulty == Difficulty.hard) halfpopped--;
                nextStep.Pop();
                return dir;
            }
        }
    }
 }