using System;
using System.Drawing;
using System.Linq;
using DocumentFormat.OpenXml;

namespace LightMe.Models
{
    public class Light
    {
        protected readonly OpenXmlElement lightElement;
        protected readonly OpenXmlElement colorElement;
        protected readonly OpenXmlElement intensityElement;

        private const float COLOR_SCALE = 100000f;
        private const float INTENSITY_SCALE = 1000000f;


        public Light(OpenXmlElement element)
        {
            lightElement = element;
            colorElement = element.Descendants().FirstOrDefault(x => x.LocalName == "scrgbClr");
            intensityElement = element.Descendants().FirstOrDefault(x =>
                x.LocalName == "illuminance" || x.LocalName == "intensity");
        }

        public Color Color
        {
            get
            {
                if (colorElement == null) return Color.White;

                float r = float.Parse(colorElement.GetAttribute("r", null).Value ?? "0") / COLOR_SCALE;
                float g = float.Parse(colorElement.GetAttribute("g", null).Value ?? "0") / COLOR_SCALE;
                float b = float.Parse(colorElement.GetAttribute("b", null).Value ?? "0") / COLOR_SCALE;

                return Color.FromArgb(
                    (int)(r * 255),
                    (int)(g * 255),
                    (int)(b * 255)
                );
            }
            set
            {
                SetColor(value.R / 255f, value.G / 255f, value.B / 255f);
            }
        }

        public float Intensity
        {
            get
            {
                if (intensityElement == null) return 0f;
                float rawValue = float.Parse(intensityElement.GetAttribute("n", null).Value ?? "0");
                return rawValue / INTENSITY_SCALE;
            }
            set
            {
                SetIntensity(value);
            }
        }

        public bool Enabled
        {
            get
            {
                var EnabledAttribute = lightElement.GetAttributes().FirstOrDefault(x=>x.LocalName=="enabled");
                if (EnabledAttribute != null)
                {
                    switch (EnabledAttribute.Value)
                    {
                        case "0":
                        case "false":
                            return false;
                        case "1":
                        case "true":
                        default:
                            return true;                    
                    }
                }
                return true;
            }
            set
            {
                SetEnabled(value);
            }
        }

        private void SetEnabled(bool enabled)
        {
            //var EnabledAttribute = lightElement.GetAttributes().FirstOrDefault(x => x.LocalName == "enabled");
            //if (EnabledAttribute != null)
            //{ }
                lightElement?.SetAttribute(new OpenXmlAttribute("enabled", null, enabled.ToString().ToLower()));
        }
        

        public virtual void SetColor(float r, float g, float b)
        {
            colorElement?.SetAttribute(new OpenXmlAttribute("r", null, (r * COLOR_SCALE).ToString("F0")));
            colorElement?.SetAttribute(new OpenXmlAttribute("g", null, (g * COLOR_SCALE).ToString("F0")));
            colorElement?.SetAttribute(new OpenXmlAttribute("b", null, (b * COLOR_SCALE).ToString("F0")));
        }

        public virtual void SetIntensity(float intensity)
        {
            intensityElement?.SetAttribute(new OpenXmlAttribute("n", null, (intensity * INTENSITY_SCALE).ToString("F0")));
        }
    }

    public class AmbientLight : Light
    {
        public AmbientLight(OpenXmlElement element) : base(element) { }
    }

    public class PointLight : Light
    {
        private const float POS_SCALE = 10000000f;
        private const float RAD_SCALE = 1000000f;
        protected readonly OpenXmlElement posElement;
        public PointLight(OpenXmlElement element) : base(element) {
            posElement = element.Descendants().FirstOrDefault(x => x.LocalName == "pos");       
        }

        public float X
        {
            get => float.Parse(posElement.GetAttribute("x", null).Value ?? "0")/ POS_SCALE;
            set => posElement.SetAttribute(new OpenXmlAttribute("x", null, (value* POS_SCALE).ToString("F0")));
        }

        public float Y
        {
            get => float.Parse(posElement.GetAttribute("y", null).Value ?? "0") / POS_SCALE;
            set => posElement.SetAttribute(new OpenXmlAttribute("y", null, (value * POS_SCALE).ToString("F0")));
        }

        public float Z
        {
            get => float.Parse(posElement.GetAttribute("z", null).Value ?? "0") / POS_SCALE;
            set => posElement.SetAttribute(new OpenXmlAttribute("z", null, (value * POS_SCALE).ToString("F0")));
        }
        public float Radius
        {

            get
            {
                float rawValue = float.Parse(lightElement.GetAttribute("rad", null).Value);
                return rawValue / RAD_SCALE;
            }
            set
            {
                SetRadius(value);
            }
        }

        private void SetRadius(float radius)
        {
            lightElement?.SetAttribute(new OpenXmlAttribute("rad", null, (radius * RAD_SCALE).ToString("F0")));
        }
    }
}