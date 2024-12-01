using LightMe.Models;
using System.Linq;
using System.Windows.Forms;
using System;

namespace LightMe.Forms
{
    partial class ModelEditorForm
    {
        private void Initialize()
        {
            slideManager = new SlideManager();
            LoadCurrentSlide();
        }
        private void LoadCurrentSlide()
        {

            try
            {
                currentSlide = slideManager.Slide;
                modelList.Items.Clear();
                modelList.Items.AddRange(currentSlide.Models.ToArray());
                modelList.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading slide: {ex.Message}");
            }
        }
        private void BindTrackNumeric(TrackBar trackBar, NumericUpDown numericUpDown, Action<Light, float> action)
        {
            trackBar.ValueChanged += (s, e) => { TrackBarValueChanged(trackBar, numericUpDown); };
            numericUpDown.ValueChanged += (s, e) => { NumericUpDownValueChanged(trackBar, numericUpDown, action); };

        }
        private void UpdateControlValues()
        {
            if (selectedLight != null)
            {
                updatingUi = true;
                SetControlsState(selectedLight.Enabled);
                colorPanel.BackColor = selectedLight.Color;
                hexTextBox.Text = $"#{selectedLight.Color.R:X2}{selectedLight.Color.G:X2}{selectedLight.Color.B:X2}";
                intensityNumeric.Value = (decimal)selectedLight.Intensity;
                EnableCheck.Checked = selectedLight.Enabled;
                if (selectedLight is PointLight pointLight)
                {
                    xNumeric.Value = (decimal)pointLight.X;
                    yNumeric.Value = (decimal)pointLight.Y;
                    zNumeric.Value = (decimal)pointLight.Z;
                    radiusNumeric.Value = (decimal)pointLight.Radius;
                }

            }
            updatingUi = false;
            debounceTimer.Stop();
        }
        private void SetControlsState(bool enabled)
        {
            Control[] controls = { xNumeric,
                yNumeric,
                zNumeric,
                colorPanel,
                hexTextBox,
                xTack,
                yTack,
                zTack,
                intensityNumeric,
                intensityTrackBar,
                radiusNumeric,
                radiusTack };
            Array.ForEach(controls, x => x.Enabled = enabled);
        }
        void Apply()
        {
            if (updatingUi) return;
            if (!hasUnsavedChanges) return;

            int s1 = modelList.SelectedIndex;
            int s2 = lightList.SelectedIndex;
            slideManager.CommitChanges();
            slideManager.Dispose();
            Initialize();
            modelList.SelectedIndex = s1;
            lightList.SelectedIndex = s2;
            hasUnsavedChanges = false;

        }
    }
}