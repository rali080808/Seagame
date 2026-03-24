using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game2
{
    public class GameObject : IGameObject
    {

        static protected Random rand = new Random();
        private int SPEED;
        public PictureBox pictureBox;
        public bool isAlive = true;
        protected int size = 0;
        public int SPEED_set
        {
            set
            {
               // if (value < 0) SPEED_set = Math.Max(0, value); // TODO exception
                SPEED = Math.Max(1,value);
            }
            get => SPEED;
         }
        protected GameObject() { pictureBox = new PictureBox(); }
        protected GameObject(string appearance_file_path, int speed)
        {
            pictureBox = new PictureBox();
         
               try
            {
                 pictureBox.Image = new Bitmap(appearance_file_path); 
            }
               catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load image '{appearance_file_path}': {ex}");
                pictureBox.Image = null;
            } 
            pictureBox.Size = new Size(64, 64);
            size = 64;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.BackColor = Color.Transparent;
            SPEED_set = speed; 
        }
        protected GameObject(string appearance_file_path, int speed, int n) :this(appearance_file_path, speed)
        {
            pictureBox.Size = new Size(n, n);
            size = n;
        }
        public virtual void onCollision(ref List<GameObject> gameobjects)  { }
        virtual public void Move(DirectionType dir)
        {
            switch (dir)
            {
                case DirectionType.Left:
                    if (pictureBox.Location.X - SPEED >= 0)
                        pictureBox.Location = new Point(pictureBox.Location.X - SPEED, pictureBox.Location.Y);
                    break;
                case DirectionType.Right:
                    if (pictureBox.Location.X + SPEED <= Form1.WIDTH)
                        pictureBox.Location = new Point(pictureBox.Location.X + SPEED, pictureBox.Location.Y);
                    break;
                case DirectionType.Up:
                    if (pictureBox.Location.Y - SPEED >= 0)
                        pictureBox.Location = new Point(pictureBox.Location.X, pictureBox.Location.Y - SPEED);
                    break;
                case DirectionType.Down:
                    if (pictureBox.Location.Y + SPEED <= Form1.HEIGHT)
                        pictureBox.Location = new Point(pictureBox.Location.X, pictureBox.Location.Y + SPEED);
                    break;
            }
            
        }
       
       
        public void OutOfBorders()
        {
            int x = pictureBox.Location.X;
            int y = pictureBox.Location.Y;
            if ( this is FallingObject && y > Form1.HEIGHT)             {
                isAlive = false;return;
            }
            if ( x < 0 ) pictureBox.Location = new Point(100, y);
            if ( y < 0 ) pictureBox.Location = new Point(x, 100);
            if ( x > Form1.WIDTH -50) pictureBox.Location = new Point(Form1.WIDTH-50, y);
            if ( y > Form1.HEIGHT-50 ) pictureBox.Location = new Point(x, Form1.HEIGHT-50);
        }
    }
}
