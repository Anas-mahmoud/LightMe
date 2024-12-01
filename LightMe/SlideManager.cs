using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.Office.Core;
using PowerPoint = Microsoft.Office.Interop.PowerPoint;

namespace LightMe.Models
{

    public class SlideManager : IDisposable
    {
        private readonly PowerPoint.Application powerPointApp;
        private MemoryStream currentSlideStream;
        private PresentationDocument presentationDoc;
        private bool isDisposed;
        public Slide Slide { get;  }
        private PowerPoint.Slide activeSlide ;
        public SlideManager()
        {
            powerPointApp = Globals.ThisAddIn.Application;
            powerPointApp.SlideSelectionChanged+= (e)=> slidechange(e);
            Slide =GetCurrentSlide();
        }
        public void slidechange(dynamic e)
        {
        }

        public Slide GetCurrentSlide()
        {
            CleanupCurrentSession();

            activeSlide = powerPointApp.ActiveWindow?.View?.Slide;
            if (activeSlide == null)
                throw new InvalidOperationException("No active slide selected.");

            // Copy slide to memory
            currentSlideStream = CopySlideToMemoryStream();

            // Keep presentation document open
            presentationDoc = PresentationDocument.Open(currentSlideStream, true);

            var slidePart = presentationDoc.PresentationPart.SlideParts.FirstOrDefault();
            if (slidePart == null)
                throw new InvalidOperationException("Cannot access slide XML data.");
            return new Slide(activeSlide, slidePart);
             }

        private MemoryStream CopySlideToMemoryStream()
        {
            // Copy current slide to clipboard
            activeSlide.Select();
            activeSlide.Copy();
            System.Threading.Thread.Sleep(200);
            // Get slide data from clipboard
            string clipboardFormat = "PowerPoint 14.0 Slides Package";
            var clipboardData = Clipboard.GetDataObject();

            if (!clipboardData.GetFormats().Contains(clipboardFormat))
                throw new InvalidOperationException("Clipboard does not contain PowerPoint slide data.");

            var slideStream = clipboardData.GetData(clipboardFormat) as MemoryStream;
            if (slideStream == null)
                throw new InvalidOperationException("Failed to retrieve slide data from clipboard.");

            return slideStream;
        }

        public void CommitChanges()
        {
            if (currentSlideStream == null || presentationDoc == null)
                throw new InvalidOperationException("No slide data to commit.");

            //try
            //{
                // Save changes to the document
            presentationDoc.Save();
            // Reset stream position
            currentSlideStream.Seek(0, SeekOrigin.Begin);

                // Write modified data back to clipboard
            string clipboardFormat = "PowerPoint 14.0 Slides Package";
            DataObject dataObject = new DataObject();
            dataObject.SetData(clipboardFormat, currentSlideStream);
            // Set clipboard data with retry
            Clipboard.Clear();
            Clipboard.SetDataObject(dataObject, true, 5, 100);

            // Delete current slide and paste modified version
            var activeSlide = Slide.powerPointSlide;
            var bkcolor = activeSlide.Background.Fill.ForeColor.RGB;
            
            powerPointApp.ActiveWindow.View.Paste();
            activeSlide.Delete();
            //powerPointApp.CommandBars.ExecuteMso("PasteSourceFormatting");
            PowerPoint.Slide pastedSlide = powerPointApp.ActiveWindow.View.Slide;
            pastedSlide.FollowMasterBackground = MsoTriState.msoFalse;
            pastedSlide.Background.Fill.ForeColor.RGB = bkcolor;

            RefreshView();
            // Clean up after successful commit
            CleanupCurrentSession();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Error committing changes: {ex.Message}");
            //}
        }

        private void CleanupCurrentSession()
        {
            if (presentationDoc != null)
            {
                presentationDoc.Dispose();
                presentationDoc = null;
            }

            if (currentSlideStream != null)
            {
                currentSlideStream.Dispose();
                currentSlideStream = null;
            }
        }
        public void RefreshView()
        {
            PowerPoint.Slide activeSlide = powerPointApp.ActiveWindow.View.Slide;

            foreach (dynamic model in activeSlide.Shapes)
            {
                if ((int)model.Type == 30)
                {
                    // Access the Model3D object
                    var model3D = model.Model3D;

                    if (model3D != null)
                    {
                        // Rotate the model along specific axes
                        model3D.RotationX += 1; // Rotate 1 degree along X-axis
                        model3D.RotationX -= 1; // Rotate 1 degree along X-axis

                        // You can also use RotationY or RotationZ for other axes
                        // model3D.RotationY += 1;
                        // model3D.RotationZ += 1;
                    }
                }
            }
        }

        public void Dispose()
        {
            if (!isDisposed)
            {
                CleanupCurrentSession();
                isDisposed = true;
            }
        }
    }
}
