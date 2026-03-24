using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game2
{
    public class Player : GameObject
    {
        private Label hearts = new Label();
        private Label hungry = new Label();
        public Label Hungry { get { return hungry; } }
        public Label Hearts { get { return hearts; } }
     
        private Label seaweed = new Label();
        public Label Seaweed { get { return seaweed; } }
        private int seaweedCount = 0;
        private bool inHouse = false;
         public bool InHouse { get { return inHouse; } }
        public Player() : base(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\github-octopuss.gif", 10, 32)
        {
            pictureBox.Location = new Point(Form1.house.pictureBox.Location.X+50, Form1.house.pictureBox.Location.Y+50);
            hearts.Location = new System.Drawing.Point(0, 0);
            hearts.Text = "♥♥♥";
            hearts.Size = new Size(300, 60);
            hearts.Font = new Font("Arial", 50);
            hearts.ForeColor = Color.White;

            seaweed.Location = new System.Drawing.Point(Form1.WIDTH-150, 0);
            seaweed.Text = $"{seaweedCount}";
            seaweed.Size = new Size(250, 66);
            seaweed.Font = new Font("Arial", 50);
            seaweed.ForeColor = Color.DarkGreen;

            hungry.Location = new System.Drawing.Point(Form1.WIDTH - 150, 100);
            hungry.Text = "Hungry";
            hungry.Size = new Size(150, 30);
            hungry.Font = new Font("Arial", 20);
            hungry.ForeColor = Color.Red;
        }
        public void hungrify()
        {
            if (seaweedCount == 0) {
                reduceHearts();
                return; 
            }
            hungry.Visible = true;
            seaweedCount--;
            seaweed.Text = $"{seaweedCount}";
        }
            private void reduceHearts()
            {
                 string new_hearts = "";
                  for (int i = 0; i < hearts.Text.Length - 1; i++)
                        new_hearts += hearts.Text[i];
                  hearts.Text = new_hearts;
            if (hearts.Text.Length == 0)
            { 
               isAlive = false;
            }
             }
        public void addHeart()
        {
            if (hearts.Text.Length < 5)
                hearts.Text += "♥";
        }
        override public void onCollision(ref List<GameObject> gameobjects)
        {
            foreach (GameObject gameObject in gameobjects)
            {
                if (gameObject == this) continue;

                if (this.pictureBox.Bounds.IntersectsWith(gameObject.pictureBox.Bounds))
                {
                    if (gameObject is House) inHouse = true;
                    if (gameObject is Enemy)
                    {
                        pictureBox.Location = new Point(Form1.house.pictureBox.Location.X + 100, Form1.house.pictureBox.Location.Y + 100);
                        reduceHearts();
                    }
                    if (gameObject is Seaweed)
                    {
                        seaweedCount += 1;
                        if (seaweedCount >= 5)
                        {
                            seaweedCount -= 5;
                            addHeart();


                        }
                        seaweed.Text = $"{seaweedCount}";
                    }
                    if (gameObject is FallingObject)
                    {
                        if (((FallingObject)gameObject).isGood)
                        {
                            addHeart();
                        }
                        else
                        {
                            reduceHearts();
                            pictureBox.Location = new Point(Form1.house.pictureBox.Location.X, Form1.house.pictureBox.Location.Y + 100);
                        }
                    }
                }
                else if (gameObject is House) {
                    inHouse = false;
                    hungry.Visible = false;
                 }

            }
        }
        public override void Move(DirectionType dir)
        {
            base.Move(dir);
            foreach (GameObject gameObject in Form1.gameobjects)
            {
                if (gameObject is Enemy)
                {
                    ((Enemy)gameObject).pathNotFoundInARowCounter = 0;
                }
            }
        }
       
    }
 }






