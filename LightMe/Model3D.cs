using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace LightMe.Models
{

    public class Model3D
    {
        private readonly OpenXmlElement modelElement;
        internal readonly PowerPoint.Shape powerPointShape;
        private readonly List<AmbientLight> ambientLights = new List<AmbientLight>();
        private readonly List<PointLight> pointLights = new List<PointLight>();

        public IReadOnlyList<AmbientLight> AmbientLights => ambientLights;
        public IReadOnlyList<PointLight> PointLights => pointLights;
        public int ModelId => powerPointShape.Id;
        public string Name => powerPointShape?.Name ?? "Unnamed Model";

        public Model3D(OpenXmlElement element, PowerPoint.Shape shape)
        {
            modelElement = element;
            powerPointShape = shape;

            // Populate lights
            foreach (var ambientLightElement in modelElement.Descendants().Where(x => x.LocalName == "ambientLight"))
            {
                ambientLights.Add(new AmbientLight(ambientLightElement));
            }

            foreach (var pointLightElement in modelElement.Descendants().Where(x => x.LocalName == "ptLight"))
            {
                pointLights.Add(new PointLight(pointLightElement));
            }
        }

        public void RemoveLight(Light light)
        {

        }
        public void RefreshView()
        {
            dynamic model = powerPointShape;
            if (model.Model3D != null)
            {
                model.Model3D.RotationX += 1;
                model.Model3D.RotationX -= 1;
            }
        }

        public override string ToString()
        {
            return Name;
        }
    }   
}
