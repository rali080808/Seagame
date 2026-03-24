using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game2
{
    public partial class Form1 : Form
    {
        static private int ROCKS_COUNT = 40;
        public int SCORE = 0;
       
        Label scoreLabel = new Label();
      
        public static int WIDTH = 1024;
        public static int HEIGHT = 512;

        static public Difficulty difficulty; 
       
        Dictionary<DirectionType, bool> pressed = new Dictionary<DirectionType, bool>() { { DirectionType.Right, false }, { DirectionType.Left, false }, { DirectionType.Up, false }, { DirectionType.Down, false } };

        static public House house = new House();
        static public Player player = new Player();
        PufferFish pufferFish1 = new PufferFish(1); 
        Crab crab = new Crab();
        static public List<GameObject> gameobjects;  
     
        Label gameover = new Label(); 
        static public char[,] map = new char[Form1.WIDTH*2 , Form1.HEIGHT*2]; 
        public Form1(ComboBox combobox)
        {
            string selectedDifficulty = (string)combobox.SelectedItem;
            Console.WriteLine($"Selected difficulty: {selectedDifficulty}");
            if (selectedDifficulty == "Easy") difficulty = Difficulty.easy;
            else if (selectedDifficulty == "Medium") difficulty = Difficulty.medium;
            else difficulty = Difficulty.hard;

            if (difficulty == Difficulty.easy) ROCKS_COUNT = 20;
                InitializeComponent();

            this.Controls.Add(pufferFish1.pictureBox); 
            this.Controls.Add(crab.pictureBox);
            this.Controls.Add(player.pictureBox); 
            this.Controls.Add(house.pictureBox); 
          
            scoreLabel.Location = new System.Drawing.Point(400, 0);
            scoreLabel.Size = new Size(300, 60);
            scoreLabel.Font = new Font("Arial", 40);
            scoreLabel.ForeColor = Color.DarkOrange; 
         
            this.Controls.Add(player.Hearts);
            this.Controls.Add(player.Seaweed);
            this.Controls.Add(player.Hungry);

            this.Controls.Add(scoreLabel);
            scoreLabel.TabIndex = 0;

            gameobjects = new List<GameObject> { pufferFish1, player, house, crab };
            
            for (int x = 0; x < Form1.WIDTH * 2; x++)
            {
                for (int y = 0; y < Form1.HEIGHT * 2; y++)
                {
                    Form1.map[x, y] = ' ';
                }
            }
            for ( int i=0; i<ROCKS_COUNT; i++ )
            {
                Rock rock = new Rock();
                Console.WriteLine(rock.pictureBox.Location);
                this.Controls.Add(rock.pictureBox);
                gameobjects.Add(rock); 
            }
            for (int x = 800; x < Form1.WIDTH * 2; x++)
            {
                for (int y = 300; y < Form1.HEIGHT * 2; y++)
                {
                    Form1.map[x, y] = 'r';
                }
            }

            this.Width = WIDTH;
            this.Height = HEIGHT;
           
            always.Start();
            seaweed.Start();
            seaweed.Interval = 2000;
            fallingObjects.Start();
            hungryFy.Start();
            for (int i = 0; i < Form1.HEIGHT; i += 16)
            {
                for (int j = 0; j < Form1.WIDTH; j += 16)
                {
                    Console.Write(Form1.map[j, i]);
                }
                Console.WriteLine();
            }
             
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        { 
          
            switch (e.KeyCode)
            {
                case Keys.Left:
                    pressed[DirectionType.Left] = true;
                    break;
                case Keys.Right:
                    pressed[DirectionType.Right] = true;
                    break;
                case Keys.Up:
                    pressed[DirectionType.Up] = true;
                    break;
                case Keys.Down:
                    pressed[DirectionType.Down] = true;
                    break;
                default:
                    break;
            }
            update_Tick(sender, new EventArgs());
        }

        private void update_Tick(object sender, EventArgs e)
        {
            
         //   log.Text = "update";
            if ( pressed[DirectionType.Left] )
                player.Move(DirectionType.Left);
            if ( pressed[DirectionType.Right] )
                player.Move(DirectionType.Right);
            if ( pressed[DirectionType.Up] )
                player.Move(DirectionType.Up);  
            if (pressed[DirectionType.Down])
                player.Move(DirectionType.Down);
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
           // log.Text = "up";
             
            //update_Tick(sender, new EventArgs());
            switch (e.KeyCode)
            {
                case Keys.Left:
                    pressed[DirectionType.Left] = false;
                    break;
                case Keys.Right:
                    pressed[DirectionType.Right] = false;
                    break;
                case Keys.Up:
                    pressed[DirectionType.Up] = false;
                    break;
                case Keys.Down:
                    pressed[DirectionType.Down] = false;
                    break;
                default:
                    break;
            }
        }
        void gameOver()
        {
            gameover.Location = new System.Drawing.Point(190, 150);
            gameover.Size = new System.Drawing.Size(700, 200);
            gameover.Font = new Font("Arial", 80);
            gameover.ForeColor = Color.Bisque;
            gameover.Text = "GAME OVER";
            always.Stop();
            scoreLabel.Text = "Final Score: " + SCORE.ToString();
            scoreLabel.Size = new Size(800, 80);
            scoreLabel.Location = new System.Drawing.Point(250, 300);
           
            this.Controls.Add(gameover);
        }
        private void always_Tick(object sender, EventArgs e)
        {
            SCORE++;
              
            scoreLabel.Text = (SCORE < 100)? "Score: " + SCORE.ToString() : SCORE.ToString();
            if ( player.isAlive == false)
            {
                gameOver();
                return;
            }
            if (player.InHouse ) hungryFy.Start(); 
            else hungryFy.Stop();

                pufferFish1.MoveTowards(player);


          //  pufferFish2.MoveTowards(player);
            crab.MoveTowards(player);
            foreach (GameObject gameObject in gameobjects)
            {
                //if ( gameObject is PufferFish) 
                //{
                //    PufferFish enemy = (PufferFish)gameObject;
                //    enemy.MoveTowards(player);
                //}
                gameObject.onCollision(ref gameobjects);
                gameObject.OutOfBorders();
                if ( gameObject is Seaweed)
                {
                   // log.Text = "seaweed moving";
                    Seaweed seaweed = (Seaweed)gameObject;
                    seaweed.MoveRandomly();
                }
                if ( gameObject is FallingObject)
                {
                    FallingObject fallingObject = (FallingObject)gameObject;
                    fallingObject.Move(DirectionType.Down);
                }
            }
            for ( int i=gameobjects.Count-1; i>=0; i-- )
            {
                if (gameobjects[i].isAlive == false )
                {
                    if (gameobjects[i] is Rock) continue;

                    gameobjects[i].pictureBox.Dispose();
                   
                  
                }
            }
            gameobjects.RemoveAll(o => !o.isAlive);
        }

        private void seaweed_Tick(object sender, EventArgs e)
        {
            Seaweed seaweed = new Seaweed();
            this.Controls.Add(seaweed.pictureBox);
            gameobjects.Add(seaweed);
        }

        private void fallingObjects_Tick(object sender, EventArgs e)
        {
            FallingObject fallingObject = new FallingObject();
            this.Controls.Add(fallingObject.pictureBox);
            gameobjects.Add(fallingObject);
        }
        private void hungryFy_Tick(object sender, EventArgs e)
        {
            player.hungrify();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        //private void addEnemy_Tick(object sender, EventArgs e)
        //{
        //    PufferFish pufferFish = new PufferFish(2);
        //    this.Controls.Add(pufferFish.pictureBox);
        //    gameobjects.Add(pufferFish);

        //}
    }

}


