namespace A_Star_Pathfind_Test
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            SplitContainer = new SplitContainer();
            FlowLayoutPanelRightControls = new FlowLayoutPanel();
            GroupBoxGridConfig = new GroupBox();
            btnPlaceTarget = new Button();
            btnSelectStart = new Button();
            btnObstacles = new Button();
            nudYSize = new NumericUpDown();
            labelYSize = new Label();
            nudX = new NumericUpDown();
            labelXSize = new Label();
            ((System.ComponentModel.ISupportInitialize)SplitContainer).BeginInit();
            SplitContainer.Panel2.SuspendLayout();
            SplitContainer.SuspendLayout();
            FlowLayoutPanelRightControls.SuspendLayout();
            GroupBoxGridConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudYSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudX).BeginInit();
            SuspendLayout();
            // 
            // SplitContainer
            // 
            SplitContainer.Dock = DockStyle.Fill;
            SplitContainer.FixedPanel = FixedPanel.Panel2;
            SplitContainer.IsSplitterFixed = true;
            SplitContainer.Location = new Point(0, 0);
            SplitContainer.Name = "SplitContainer";
            // 
            // SplitContainer.Panel2
            // 
            SplitContainer.Panel2.Controls.Add(FlowLayoutPanelRightControls);
            SplitContainer.Size = new Size(624, 441);
            SplitContainer.SplitterDistance = 325;
            SplitContainer.TabIndex = 0;
            // 
            // FlowLayoutPanelRightControls
            // 
            FlowLayoutPanelRightControls.AutoScroll = true;
            FlowLayoutPanelRightControls.Controls.Add(GroupBoxGridConfig);
            FlowLayoutPanelRightControls.Dock = DockStyle.Fill;
            FlowLayoutPanelRightControls.Location = new Point(0, 0);
            FlowLayoutPanelRightControls.Name = "FlowLayoutPanelRightControls";
            FlowLayoutPanelRightControls.Size = new Size(295, 441);
            FlowLayoutPanelRightControls.TabIndex = 0;
            // 
            // GroupBoxGridConfig
            // 
            GroupBoxGridConfig.Controls.Add(btnPlaceTarget);
            GroupBoxGridConfig.Controls.Add(btnSelectStart);
            GroupBoxGridConfig.Controls.Add(btnObstacles);
            GroupBoxGridConfig.Controls.Add(nudYSize);
            GroupBoxGridConfig.Controls.Add(labelYSize);
            GroupBoxGridConfig.Controls.Add(nudX);
            GroupBoxGridConfig.Controls.Add(labelXSize);
            GroupBoxGridConfig.Location = new Point(3, 3);
            GroupBoxGridConfig.Name = "GroupBoxGridConfig";
            GroupBoxGridConfig.Size = new Size(270, 107);
            GroupBoxGridConfig.TabIndex = 0;
            GroupBoxGridConfig.TabStop = false;
            GroupBoxGridConfig.Text = "Grid Configuration";
            // 
            // btnPlaceTarget
            // 
            btnPlaceTarget.Location = new Point(185, 75);
            btnPlaceTarget.Name = "btnPlaceTarget";
            btnPlaceTarget.Size = new Size(79, 23);
            btnPlaceTarget.TabIndex = 6;
            btnPlaceTarget.Text = "Place Target";
            btnPlaceTarget.UseVisualStyleBackColor = true;
            // 
            // btnSelectStart
            // 
            btnSelectStart.Location = new Point(109, 75);
            btnSelectStart.Name = "btnSelectStart";
            btnSelectStart.Size = new Size(70, 23);
            btnSelectStart.TabIndex = 5;
            btnSelectStart.Text = "Place Start";
            btnSelectStart.UseVisualStyleBackColor = true;
            // 
            // btnObstacles
            // 
            btnObstacles.Location = new Point(6, 75);
            btnObstacles.Name = "btnObstacles";
            btnObstacles.Size = new Size(97, 23);
            btnObstacles.TabIndex = 4;
            btnObstacles.Text = "Place Obstacles";
            btnObstacles.UseVisualStyleBackColor = true;
            // 
            // nudYSize
            // 
            nudYSize.Location = new Point(47, 46);
            nudYSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudYSize.Name = "nudYSize";
            nudYSize.Size = new Size(217, 23);
            nudYSize.TabIndex = 3;
            nudYSize.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // labelYSize
            // 
            labelYSize.AutoSize = true;
            labelYSize.Location = new Point(6, 48);
            labelYSize.Name = "labelYSize";
            labelYSize.Size = new Size(36, 15);
            labelYSize.TabIndex = 2;
            labelYSize.Text = "y Size";
            // 
            // nudX
            // 
            nudX.Location = new Point(47, 17);
            nudX.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudX.Name = "nudX";
            nudX.Size = new Size(217, 23);
            nudX.TabIndex = 1;
            nudX.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // labelXSize
            // 
            labelXSize.AutoSize = true;
            labelXSize.Location = new Point(6, 19);
            labelXSize.Name = "labelXSize";
            labelXSize.Size = new Size(35, 15);
            labelXSize.TabIndex = 0;
            labelXSize.Text = "x Size";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 441);
            Controls.Add(SplitContainer);
            MinimumSize = new Size(420, 150);
            Name = "MainForm";
            Text = "A* Pathfinding Demonstration";
            SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)SplitContainer).EndInit();
            SplitContainer.ResumeLayout(false);
            FlowLayoutPanelRightControls.ResumeLayout(false);
            GroupBoxGridConfig.ResumeLayout(false);
            GroupBoxGridConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudYSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudX).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer SplitContainer;
        private FlowLayoutPanel FlowLayoutPanelRightControls;
        private GroupBox GroupBoxGridConfig;
        private Label labelXSize;
        private Button btnPlaceTarget;
        private Button btnSelectStart;
        private Button btnObstacles;
        private NumericUpDown nudYSize;
        private Label labelYSize;
        private NumericUpDown nudX;
    }
}
