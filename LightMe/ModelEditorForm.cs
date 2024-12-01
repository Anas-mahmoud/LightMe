using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LightMe.Models;

namespace LightMe.Forms
{
    public partial class ModelEditorForm : Form
    {
        private SlideManager slideManager;
        private Slide currentSlide;
        private Model3D selectedModel;
        private Light selectedLight;
        private bool hasUnsavedChanges;
        private Timer debounceTimer;
        private bool debounce;
        private const int DebounceInterval = 200; // 200 milliseconds
        private bool autoUpdate = true;
        // Control declarations
        private ListBox modelList;
        private ListBox lightList;
        private Panel propertyPanel;
        private Panel colorPanel;
        private TextBox hexTextBox;
        private TrackBar intensityTrackBar;
        private NumericUpDown intensityNumeric;
        private Label intensityLabel;
        private Button applyButton;
        private Panel positionPanel;
        private NumericUpDown xNumeric;
        private NumericUpDown yNumeric;
        private NumericUpDown zNumeric;
        private Label xLabel;
        private Label yLabel;
        private Label zLabel;
        private TrackBar xTack;
        private TrackBar zTack;
        private TrackBar yTack;
        private Label colorLabel;
        private TrackBar radiusTack;
        private Label radiusLabel;
        private NumericUpDown radiusNumeric;
        private CheckBox EnableCheck;
        private CheckBox AutoUpdateCheck;
        private bool updatingUi=false;
        public ModelEditorForm()
        {
            
            InitializeComponent();
            debounce = false;
            BindTrackNumeric(xTack, xNumeric, (light, value) => ((PointLight)light).X = value);
            BindTrackNumeric(yTack, yNumeric, (light, value) => ((PointLight)light).Y = value);
            BindTrackNumeric(zTack, zNumeric, (light, value) => ((PointLight)light).Z = value);
            BindTrackNumeric(radiusTack, radiusNumeric, (light, value) => ((PointLight)light).Radius = value);
            BindTrackNumeric(intensityTrackBar, intensityNumeric, (light, value) => light.Intensity = value);

            debounceTimer = new Timer();
            debounceTimer.Interval = DebounceInterval; // 200 ms debounce interval
            debounceTimer.Tick += DebounceTimer_Tick;

            debounceTimer.Stop(); // Ensure it's stopped initially
            Initialize();
        }


        private void InitializeComponent()
        {
            this.modelList = new System.Windows.Forms.ListBox();
            this.lightList = new System.Windows.Forms.ListBox();
            this.propertyPanel = new System.Windows.Forms.Panel();
            this.AutoUpdateCheck = new System.Windows.Forms.CheckBox();
            this.EnableCheck = new System.Windows.Forms.CheckBox();
            this.colorLabel = new System.Windows.Forms.Label();
            this.colorPanel = new System.Windows.Forms.Panel();
            this.hexTextBox = new System.Windows.Forms.TextBox();
            this.intensityLabel = new System.Windows.Forms.Label();
            this.intensityTrackBar = new System.Windows.Forms.TrackBar();
            this.intensityNumeric = new System.Windows.Forms.NumericUpDown();
            this.positionPanel = new System.Windows.Forms.Panel();
            this.yTack = new System.Windows.Forms.TrackBar();
            this.radiusTack = new System.Windows.Forms.TrackBar();
            this.zTack = new System.Windows.Forms.TrackBar();
            this.xTack = new System.Windows.Forms.TrackBar();
            this.xLabel = new System.Windows.Forms.Label();
            this.radiusLabel = new System.Windows.Forms.Label();
            this.yLabel = new System.Windows.Forms.Label();
            this.zLabel = new System.Windows.Forms.Label();
            this.xNumeric = new System.Windows.Forms.NumericUpDown();
            this.radiusNumeric = new System.Windows.Forms.NumericUpDown();
            this.yNumeric = new System.Windows.Forms.NumericUpDown();
            this.zNumeric = new System.Windows.Forms.NumericUpDown();
            this.applyButton = new System.Windows.Forms.Button();
            this.propertyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.intensityTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.intensityNumeric)).BeginInit();
            this.positionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.yTack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radiusTack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zTack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xTack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radiusNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zNumeric)).BeginInit();
            this.SuspendLayout();
            // 
            // modelList
            // 
            this.modelList.Dock = System.Windows.Forms.DockStyle.Left;
            this.modelList.ItemHeight = 16;
            this.modelList.Location = new System.Drawing.Point(0, 0);
            this.modelList.Name = "modelList";
            this.modelList.Size = new System.Drawing.Size(200, 845);
            this.modelList.TabIndex = 2;
            this.modelList.SelectedIndexChanged += new System.EventHandler(this.modelList_SelectedIndexChanged);
            // 
            // lightList
            // 
            this.lightList.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightList.ItemHeight = 16;
            this.lightList.Location = new System.Drawing.Point(200, 0);
            this.lightList.Name = "lightList";
            this.lightList.Size = new System.Drawing.Size(200, 845);
            this.lightList.TabIndex = 1;
            this.lightList.SelectedIndexChanged += new System.EventHandler(this.lightList_SelectedIndexChanged);
            // 
            // propertyPanel
            // 
            this.propertyPanel.Controls.Add(this.AutoUpdateCheck);
            this.propertyPanel.Controls.Add(this.EnableCheck);
            this.propertyPanel.Controls.Add(this.colorLabel);
            this.propertyPanel.Controls.Add(this.colorPanel);
            this.propertyPanel.Controls.Add(this.hexTextBox);
            this.propertyPanel.Controls.Add(this.intensityLabel);
            this.propertyPanel.Controls.Add(this.intensityTrackBar);
            this.propertyPanel.Controls.Add(this.intensityNumeric);
            this.propertyPanel.Controls.Add(this.positionPanel);
            this.propertyPanel.Controls.Add(this.applyButton);
            this.propertyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyPanel.Location = new System.Drawing.Point(400, 0);
            this.propertyPanel.Name = "propertyPanel";
            this.propertyPanel.Padding = new System.Windows.Forms.Padding(10);
            this.propertyPanel.Size = new System.Drawing.Size(495, 845);
            this.propertyPanel.TabIndex = 0;
            // 
            // AutoUpdateCheck
            // 
            this.AutoUpdateCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AutoUpdateCheck.AutoSize = true;
            this.AutoUpdateCheck.Checked = true;
            this.AutoUpdateCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.AutoUpdateCheck.Location = new System.Drawing.Point(282, 53);
            this.AutoUpdateCheck.Name = "AutoUpdateCheck";
            this.AutoUpdateCheck.Size = new System.Drawing.Size(107, 21);
            this.AutoUpdateCheck.TabIndex = 9;
            this.AutoUpdateCheck.Text = "Auto Update";
            this.AutoUpdateCheck.UseVisualStyleBackColor = true;
            this.AutoUpdateCheck.CheckedChanged += new System.EventHandler(this.AutoUpdateCheck_CheckedChanged);
            // 
            // EnableCheck
            // 
            this.EnableCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.EnableCheck.AutoSize = true;
            this.EnableCheck.Checked = true;
            this.EnableCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.EnableCheck.Location = new System.Drawing.Point(398, 53);
            this.EnableCheck.Name = "EnableCheck";
            this.EnableCheck.Size = new System.Drawing.Size(78, 21);
            this.EnableCheck.TabIndex = 8;
            this.EnableCheck.Text = "Enabled";
            this.EnableCheck.UseVisualStyleBackColor = true;
            this.EnableCheck.CheckedChanged += new System.EventHandler(this.EnableCheck_CheckedChanged);
            // 
            // colorLabel
            // 
            this.colorLabel.AutoSize = true;
            this.colorLabel.Location = new System.Drawing.Point(13, 10);
            this.colorLabel.Name = "colorLabel";
            this.colorLabel.Size = new System.Drawing.Size(45, 17);
            this.colorLabel.TabIndex = 0;
            this.colorLabel.Text = "Color:";
            // 
            // colorPanel
            // 
            this.colorPanel.BackColor = System.Drawing.Color.White;
            this.colorPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.colorPanel.Location = new System.Drawing.Point(10, 40);
            this.colorPanel.Name = "colorPanel";
            this.colorPanel.Size = new System.Drawing.Size(100, 40);
            this.colorPanel.TabIndex = 1;
            this.colorPanel.Click += new System.EventHandler(this.colorPanel_Click);
            // 
            // hexTextBox
            // 
            this.hexTextBox.Location = new System.Drawing.Point(116, 53);
            this.hexTextBox.Name = "hexTextBox";
            this.hexTextBox.Size = new System.Drawing.Size(100, 24);
            this.hexTextBox.TabIndex = 2;
            this.hexTextBox.TextChanged += new System.EventHandler(this.hexTextBox_TextChanged);
            // 
            // intensityLabel
            // 
            this.intensityLabel.AutoSize = true;
            this.intensityLabel.Location = new System.Drawing.Point(13, 102);
            this.intensityLabel.Name = "intensityLabel";
            this.intensityLabel.Size = new System.Drawing.Size(66, 17);
            this.intensityLabel.TabIndex = 3;
            this.intensityLabel.Text = "Intensity:";
            // 
            // intensityTrackBar
            // 
            this.intensityTrackBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.intensityTrackBar.Location = new System.Drawing.Point(13, 122);
            this.intensityTrackBar.Maximum = 5000;
            this.intensityTrackBar.Name = "intensityTrackBar";
            this.intensityTrackBar.Size = new System.Drawing.Size(383, 56);
            this.intensityTrackBar.TabIndex = 4;
            this.intensityTrackBar.TickFrequency = 10;
            // 
            // intensityNumeric
            // 
            this.intensityNumeric.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.intensityNumeric.DecimalPlaces = 2;
            this.intensityNumeric.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.intensityNumeric.Location = new System.Drawing.Point(406, 122);
            this.intensityNumeric.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.intensityNumeric.Name = "intensityNumeric";
            this.intensityNumeric.Size = new System.Drawing.Size(70, 24);
            this.intensityNumeric.TabIndex = 5;
            // 
            // positionPanel
            // 
            this.positionPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.positionPanel.Controls.Add(this.yTack);
            this.positionPanel.Controls.Add(this.radiusTack);
            this.positionPanel.Controls.Add(this.zTack);
            this.positionPanel.Controls.Add(this.xTack);
            this.positionPanel.Controls.Add(this.xLabel);
            this.positionPanel.Controls.Add(this.radiusLabel);
            this.positionPanel.Controls.Add(this.yLabel);
            this.positionPanel.Controls.Add(this.zLabel);
            this.positionPanel.Controls.Add(this.xNumeric);
            this.positionPanel.Controls.Add(this.radiusNumeric);
            this.positionPanel.Controls.Add(this.yNumeric);
            this.positionPanel.Controls.Add(this.zNumeric);
            this.positionPanel.Location = new System.Drawing.Point(10, 195);
            this.positionPanel.Name = "positionPanel";
            this.positionPanel.Size = new System.Drawing.Size(483, 604);
            this.positionPanel.TabIndex = 6;
            this.positionPanel.Visible = false;
            // 
            // yTack
            // 
            this.yTack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.yTack.Location = new System.Drawing.Point(12, 140);
            this.yTack.Maximum = 5000;
            this.yTack.Minimum = -5000;
            this.yTack.Name = "yTack";
            this.yTack.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.yTack.Size = new System.Drawing.Size(56, 461);
            this.yTack.TabIndex = 7;
            // 
            // radiusTack
            // 
            this.radiusTack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radiusTack.Location = new System.Drawing.Point(378, 140);
            this.radiusTack.Maximum = 5000;
            this.radiusTack.Name = "radiusTack";
            this.radiusTack.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.radiusTack.Size = new System.Drawing.Size(56, 461);
            this.radiusTack.TabIndex = 7;
            this.radiusTack.Value = 5000;
            // 
            // zTack
            // 
            this.zTack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.zTack.Location = new System.Drawing.Point(137, 140);
            this.zTack.Maximum = 5000;
            this.zTack.Minimum = -5000;
            this.zTack.Name = "zTack";
            this.zTack.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.zTack.Size = new System.Drawing.Size(56, 461);
            this.zTack.TabIndex = 7;
            // 
            // xTack
            // 
            this.xTack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.xTack.Location = new System.Drawing.Point(7, 24);
            this.xTack.Maximum = 5000;
            this.xTack.Minimum = -5000;
            this.xTack.Name = "xTack";
            this.xTack.Size = new System.Drawing.Size(372, 56);
            this.xTack.TabIndex = 6;
            // 
            // xLabel
            // 
            this.xLabel.AutoSize = true;
            this.xLabel.Location = new System.Drawing.Point(8, 0);
            this.xLabel.Name = "xLabel";
            this.xLabel.Size = new System.Drawing.Size(21, 17);
            this.xLabel.TabIndex = 0;
            this.xLabel.Text = "X:";
            // 
            // radiusLabel
            // 
            this.radiusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.radiusLabel.AutoSize = true;
            this.radiusLabel.Location = new System.Drawing.Point(336, 95);
            this.radiusLabel.Name = "radiusLabel";
            this.radiusLabel.Size = new System.Drawing.Size(53, 17);
            this.radiusLabel.TabIndex = 2;
            this.radiusLabel.Text = "Radius:";
            // 
            // yLabel
            // 
            this.yLabel.AutoSize = true;
            this.yLabel.Location = new System.Drawing.Point(3, 95);
            this.yLabel.Name = "yLabel";
            this.yLabel.Size = new System.Drawing.Size(21, 17);
            this.yLabel.TabIndex = 1;
            this.yLabel.Text = "Y:";
            // 
            // zLabel
            // 
            this.zLabel.AutoSize = true;
            this.zLabel.Location = new System.Drawing.Point(127, 95);
            this.zLabel.Name = "zLabel";
            this.zLabel.Size = new System.Drawing.Size(21, 17);
            this.zLabel.TabIndex = 2;
            this.zLabel.Text = "Z:";
            // 
            // xNumeric
            // 
            this.xNumeric.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.xNumeric.DecimalPlaces = 2;
            this.xNumeric.Location = new System.Drawing.Point(396, 21);
            this.xNumeric.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.xNumeric.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.xNumeric.Name = "xNumeric";
            this.xNumeric.Size = new System.Drawing.Size(70, 24);
            this.xNumeric.TabIndex = 3;
            // 
            // radiusNumeric
            // 
            this.radiusNumeric.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.radiusNumeric.DecimalPlaces = 2;
            this.radiusNumeric.Location = new System.Drawing.Point(396, 95);
            this.radiusNumeric.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.radiusNumeric.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.radiusNumeric.Name = "radiusNumeric";
            this.radiusNumeric.Size = new System.Drawing.Size(70, 24);
            this.radiusNumeric.TabIndex = 5;
            // 
            // yNumeric
            // 
            this.yNumeric.DecimalPlaces = 2;
            this.yNumeric.Location = new System.Drawing.Point(34, 93);
            this.yNumeric.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.yNumeric.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.yNumeric.Name = "yNumeric";
            this.yNumeric.Size = new System.Drawing.Size(70, 24);
            this.yNumeric.TabIndex = 4;
            // 
            // zNumeric
            // 
            this.zNumeric.DecimalPlaces = 2;
            this.zNumeric.Location = new System.Drawing.Point(157, 93);
            this.zNumeric.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.zNumeric.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.zNumeric.Name = "zNumeric";
            this.zNumeric.Size = new System.Drawing.Size(70, 24);
            this.zNumeric.TabIndex = 5;
            // 
            // applyButton
            // 
            this.applyButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.applyButton.Location = new System.Drawing.Point(11, 809);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(472, 24);
            this.applyButton.TabIndex = 7;
            this.applyButton.Text = "Update";
            this.applyButton.Click += new System.EventHandler(this.ApplyButton_Click);
            // 
            // ModelEditorForm
            // 
            this.ClientSize = new System.Drawing.Size(895, 845);
            this.Controls.Add(this.propertyPanel);
            this.Controls.Add(this.lightList);
            this.Controls.Add(this.modelList);
            this.Name = "ModelEditorForm";
            this.Text = "3D Model Light Editor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ModelEditorForm_FormClosing);
            this.propertyPanel.ResumeLayout(false);
            this.propertyPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.intensityTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.intensityNumeric)).EndInit();
            this.positionPanel.ResumeLayout(false);
            this.positionPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.yTack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radiusTack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zTack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xTack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radiusNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zNumeric)).EndInit();
            this.ResumeLayout(false);

        }
       
       
    }
}