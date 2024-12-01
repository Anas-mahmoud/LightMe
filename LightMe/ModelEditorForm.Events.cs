using DocumentFormat.OpenXml.Drawing.Charts;
using LightMe.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LightMe.Forms
{
    partial class ModelEditorForm
    {
        private void TrackBarValueChanged(TrackBar trackBar, NumericUpDown numericUpDown)
        {
            numericUpDown.Value = (decimal)(trackBar.Value / 100f);
        }
        private void NumericUpDownValueChanged(TrackBar trackBar, NumericUpDown numericUpDown, Action<Light, float> updateAction)
        {
            trackBar.Value = (int)((float)numericUpDown.Value * 100f);
            if (updatingUi) return;
            debounceTimer.Stop();
            if (selectedLight is Light light)
            {
                updateAction(light, (float)(numericUpDown.Value));
                hasUnsavedChanges = true;
            }
            if (autoUpdate) debounceTimer.Start();
        }
        private void modelList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (modelList.SelectedItem is Model3D model)
            {
                selectedModel = model;

                currentSlide.powerPointSlide.Select();
                try
                {
                    model.powerPointShape.Select();

                }
                catch (Exception)
                { }

                lightList.Items.Clear();
                lightList.Items.AddRange(model.AmbientLights.Cast<Light>().ToArray());
                lightList.Items.AddRange(model.PointLights.Cast<Light>().ToArray());
                lightList.SelectedIndex = 0;
                this.Focus();
            }
        }
        private void lightList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lightList.SelectedItem is Light light)
            {
                updatingUi = true;
                selectedLight = light;
                switch (light)
                {
                    case PointLight pointLight:
                        positionPanel.Visible = true;
                        intensityNumeric.Maximum = 50;
                        intensityTrackBar.Maximum = 5000;

                        break;

                    case AmbientLight ambientLight:
                        positionPanel.Visible = false;
                        intensityNumeric.Maximum = 1.5M;
                        intensityTrackBar.Maximum = 150;

                        break;

                    default:
                        break;
                }
                updatingUi = false;
                UpdateControlValues();
            }
        }
        private void colorPanel_Click(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            using (var colorDialog = new ColorDialog())
            {
                colorDialog.Color = colorPanel.BackColor;
                if (colorDialog.ShowDialog() == DialogResult.OK && selectedLight != null)
                {
                    colorPanel.BackColor = colorDialog.Color;
                    hexTextBox.Text = $"#{colorDialog.Color.R:X2}{colorDialog.Color.G:X2}{colorDialog.Color.B:X2}";
                    selectedLight.Color = colorDialog.Color;
                    hasUnsavedChanges = true;
                    if (autoUpdate) Apply();
                }

            }
        }
        private void hexTextBox_TextChanged(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            if (selectedLight != null && hexTextBox.Text.Length == 7 && hexTextBox.Text[0] == '#')
            {
                try
                {
                    var color = ColorTranslator.FromHtml(hexTextBox.Text);
                    colorPanel.BackColor = color;
                    selectedLight.Color = color;
                    hasUnsavedChanges = true;
                    if (autoUpdate) debounceTimer.Start();
                }
                catch { }
            }
        }
        private void ApplyButton_Click(object sender, EventArgs e)
        {
            Apply();
        }
        private void DebounceTimer_Tick(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            Apply();
        }
        private void EnableCheck_CheckedChanged(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            if (selectedLight == null) return;

            selectedLight.Enabled = EnableCheck.Checked;
            hasUnsavedChanges = true;
            if (autoUpdate) Apply();

        }
        private void AutoUpdateCheck_CheckedChanged(object sender, EventArgs e)
        {
            autoUpdate = AutoUpdateCheck.Checked;
            if (autoUpdate) Apply();
        }
        private void ModelEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!hasUnsavedChanges) return;

            var result = MessageBox.Show(
                "You have unsaved changes. Do you want to apply them before closing?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel);

            if (result == DialogResult.Yes)
            {
                Apply();
            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

        }
    }


}