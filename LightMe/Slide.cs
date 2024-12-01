using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace LightMe.Models
{

    public class Slide
    {
        public readonly PowerPoint.Slide powerPointSlide;
        private readonly SlidePart slidePart;
        private readonly List<Model3D> models = new List<Model3D>();

        public IReadOnlyList<Model3D> Models => models;

        public Slide(PowerPoint.Slide slide, SlidePart slidePartXml)
        {
            powerPointSlide = slide;
            slidePart = slidePartXml;
            ScanForModels();
        }

        private void ScanForModels()
        {
            // Get all 3D model XML elements
            foreach (var model3D in slidePart.Slide.Descendants().Where(x => x.LocalName == "model3d"))
            {
                var gFrame = model3D.Ancestors().FirstOrDefault(x => x.LocalName == "graphicFrame");
                var cNvPr = gFrame.Descendants().FirstOrDefault(x => x.LocalName == "cNvPr");
                var name = cNvPr.GetAttribute("name", null).Value;
                var model3D_ID = int.Parse(cNvPr.GetAttribute("id", null).Value);
                var shape = powerPointSlide.Shapes.Cast<PowerPoint.Shape>().FirstOrDefault(x => x.Id == model3D_ID);
                // Match PowerPoint shapes with XML elements

                models.Add(new Model3D(model3D, shape));
            }
        }
        public void test()
        {
            System.Windows.Forms.MessageBox.Show(slidePart.ToString());
        }

        public void RefreshAllModels()
        {
            foreach (var model in models)
            {
                model.RefreshView();
            }
        }
    }
}
