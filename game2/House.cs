using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game2
{
    public class House : GameObject
    {
        public House() : base(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\house.gif", 0, 256) 
        {
            pictureBox.Location = new System.Drawing.Point(800, 300);
        }
        //public void onCollision(GameObject[] gameobjects)
        //{
           
        //}
    }
}
