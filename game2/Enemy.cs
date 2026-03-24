using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game2
{
    public abstract class Enemy : GameObject
    {
        protected bool specialPowerActivated = false;
        protected int specialPowerLeft = 0;
         
        DirectionType lastdir = DirectionType.Left;
        protected Enemy(string appearance_file_path, int speed) : base(appearance_file_path, speed) { }
        protected Enemy(string appearance_file_path, int speed, int n) : base(appearance_file_path, speed, n) { }
        public int pathNotFoundInARowCounter = 0;
        abstract public void specialPower();
        abstract public void deactivateSpecialPower();
        abstract public void MoveTowards(GameObject gameObject);
        override public void Move(DirectionType dir)
        {
            base.Move(dir);
            lastdir = dir;
        }
        virtual public Direction PlayerDirection(Player player, Difficulty? difficulty = null)
        {
            
                return new Direction(player.pictureBox.Location.X - this.pictureBox.Location.X,
                                      player.pictureBox.Location.Y - this.pictureBox.Location.Y);
        }

        override public void onCollision(ref List<GameObject> gameobjects)
        {
            foreach (GameObject gameObject in gameobjects)
            {
                if (gameObject == this)
                {
                    continue;
                }

                if (this.pictureBox.Bounds.IntersectsWith(gameObject.pictureBox.Bounds))
                {
                    if (gameObject is Seaweed)
                    {
                        specialPower();
                        
                    }
                    else if (gameObject is House || gameObject is Rock || gameObject is Enemy)
                    {  
                        if (this is Crab)
                        {
                            pictureBox.Location = new System.Drawing.Point(pictureBox.Location.X - SPEED_set*3, pictureBox.Location.Y);
                        }
                        else
                        {
                            if ( gameObject is Crab) this.pictureBox.Location = new Point(pictureBox.Location.X  , pictureBox.Location.Y-100);
                            else if (gameObject is House)
                            {
                                if (lastdir == DirectionType.Left || lastdir == DirectionType.Right)
                                    this.pictureBox.Location = new Point(pictureBox.Location.X - SPEED_set * 3, pictureBox.Location.Y);
                                else if (lastdir == DirectionType.Up || lastdir == DirectionType.Down)
                                    this.pictureBox.Location = new Point(pictureBox.Location.X, pictureBox.Location.Y - SPEED_set * 3);
                            }
                            else
                            {
                                if (lastdir == DirectionType.Left)
                                    this.pictureBox.Location = new Point(pictureBox.Location.X + SPEED_set * 3, pictureBox.Location.Y);
                                else if (lastdir == DirectionType.Right)
                                    this.pictureBox.Location = new Point(pictureBox.Location.X - SPEED_set * 3, pictureBox.Location.Y);
                                else if (lastdir == DirectionType.Up)
                                    this.pictureBox.Location = new Point(pictureBox.Location.X, pictureBox.Location.Y + SPEED_set * 3);
                                else if (lastdir == DirectionType.Down)
                                    this.pictureBox.Location = new Point(pictureBox.Location.X, pictureBox.Location.Y - SPEED_set * 3);
                            }
                            if (this is PufferFish)
                            {
                                ((PufferFish)this).nextStep = null;
                            }
                        }
                    }
                    else if (gameObject is FallingObject)
                    {
                        if (((FallingObject)gameObject).isGood)
                        {
                            specialPower();
                        }
                        else
                        {
                            if (!(this is Crab))
                            {
                                if (Form1.map[pictureBox.Location.X, pictureBox.Location.Y+size + 100]   !='r') 
                               this.pictureBox.Location = new Point(pictureBox.Location.X, pictureBox.Location.Y + 100);
                            }
                            SPEED_set = SPEED_set - 1;  
                            if (this.SPEED_set <= 2)
                            {
                                this.SPEED_set = 3;
                            }
                            gameObject.isAlive = false;
                        }
                    }
                }
                else
                {
                    if (gameObject is House)
                    {
                      
                    }
                }
            }
        }

    }
}
