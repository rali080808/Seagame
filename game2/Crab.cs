using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game2
{
    public class Crab : Enemy
    {
        public Crab() : base(@"C:\Users\ralin\Downloads\game2\game2\game2\assets\rak.gif", 5) 
        {
            pictureBox.Location = new System.Drawing.Point(100, 400);
        }
        override public void specialPower( )
        {
            specialPowerLeft += 5;
            if (specialPowerActivated) return;
           
            specialPowerActivated = true;
            SPEED_set += 2;
        }
        override public void deactivateSpecialPower( )
        {
            if (!specialPowerActivated) return; 
            specialPowerActivated = false;
            SPEED_set -= 2;
        }
        override public void MoveTowards(GameObject gameObject)
        {
            specialPowerLeft--;
            Direction dir = PlayerDirection(gameObject as Player);
            if (dir.x > 0) Move(DirectionType.Right);
            else if (dir.x < 0) Move(DirectionType.Left);

        }
    }
}
