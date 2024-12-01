using LightMe.Forms;
using LightMe.Models;
using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LightMe
{
    public partial class LightMeRibbon
    {
        private void LightMeRibbon_Load(object sender, RibbonUIEventArgs e)
        {

        }

        private void button1_Click(object sender, RibbonControlEventArgs e)
        {
            var form = new ModelEditorForm();
            form.Show();
        }

       
    }
}
