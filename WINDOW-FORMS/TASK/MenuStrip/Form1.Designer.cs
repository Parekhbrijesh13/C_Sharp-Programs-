namespace MenuStrip
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            fILEToolStripMenuItem = new ToolStripMenuItem();
            nEWToolStripMenuItem = new ToolStripMenuItem();
            oPENToolStripMenuItem = new ToolStripMenuItem();
            sAVEToolStripMenuItem = new ToolStripMenuItem();
            sAVEASToolStripMenuItem = new ToolStripMenuItem();
            eDITToolStripMenuItem = new ToolStripMenuItem();
            uNDOToolStripMenuItem = new ToolStripMenuItem();
            rEDOToolStripMenuItem = new ToolStripMenuItem();
            vIEWToolStripMenuItem = new ToolStripMenuItem();
            pROJECTToolStripMenuItem = new ToolStripMenuItem();
            aDDFORMToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripComboBox1 = new ToolStripComboBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            propertiesToolStripMenuItem = new ToolStripMenuItem();
            filesToolStripMenuItem = new ToolStripMenuItem();
            locationToolStripMenuItem = new ToolStripMenuItem();
            toolTip1 = new ToolTip(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fILEToolStripMenuItem, eDITToolStripMenuItem, vIEWToolStripMenuItem, pROJECTToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(726, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            toolTip1.SetToolTip(menuStrip1, "this is the file");
            // 
            // fILEToolStripMenuItem
            // 
            fILEToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nEWToolStripMenuItem, oPENToolStripMenuItem, sAVEToolStripMenuItem, sAVEASToolStripMenuItem });
            fILEToolStripMenuItem.Name = "fILEToolStripMenuItem";
            fILEToolStripMenuItem.Size = new Size(49, 24);
            fILEToolStripMenuItem.Text = "FILE";
            // 
            // nEWToolStripMenuItem
            // 
            nEWToolStripMenuItem.Name = "nEWToolStripMenuItem";
            nEWToolStripMenuItem.Size = new Size(224, 26);
            nEWToolStripMenuItem.Text = "NEW";
            // 
            // oPENToolStripMenuItem
            // 
            oPENToolStripMenuItem.Name = "oPENToolStripMenuItem";
            oPENToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            oPENToolStripMenuItem.Size = new Size(224, 26);
            oPENToolStripMenuItem.Text = "OPEN";
            oPENToolStripMenuItem.Click += oPENToolStripMenuItem_Click;
            // 
            // sAVEToolStripMenuItem
            // 
            sAVEToolStripMenuItem.Name = "sAVEToolStripMenuItem";
            sAVEToolStripMenuItem.Size = new Size(224, 26);
            sAVEToolStripMenuItem.Text = "SAVE";
            // 
            // sAVEASToolStripMenuItem
            // 
            sAVEASToolStripMenuItem.Name = "sAVEASToolStripMenuItem";
            sAVEASToolStripMenuItem.Size = new Size(224, 26);
            sAVEASToolStripMenuItem.Text = "SAVE AS";
            // 
            // eDITToolStripMenuItem
            // 
            eDITToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { uNDOToolStripMenuItem, rEDOToolStripMenuItem });
            eDITToolStripMenuItem.Name = "eDITToolStripMenuItem";
            eDITToolStripMenuItem.Size = new Size(54, 24);
            eDITToolStripMenuItem.Text = "EDIT";
            // 
            // uNDOToolStripMenuItem
            // 
            uNDOToolStripMenuItem.Name = "uNDOToolStripMenuItem";
            uNDOToolStripMenuItem.Size = new Size(135, 26);
            uNDOToolStripMenuItem.Text = "UNDO";
            // 
            // rEDOToolStripMenuItem
            // 
            rEDOToolStripMenuItem.Name = "rEDOToolStripMenuItem";
            rEDOToolStripMenuItem.Size = new Size(135, 26);
            rEDOToolStripMenuItem.Text = "REDO";
            // 
            // vIEWToolStripMenuItem
            // 
            vIEWToolStripMenuItem.Name = "vIEWToolStripMenuItem";
            vIEWToolStripMenuItem.Size = new Size(58, 24);
            vIEWToolStripMenuItem.Text = "VIEW";
            // 
            // pROJECTToolStripMenuItem
            // 
            pROJECTToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aDDFORMToolStripMenuItem });
            pROJECTToolStripMenuItem.Name = "pROJECTToolStripMenuItem";
            pROJECTToolStripMenuItem.Size = new Size(81, 24);
            pROJECTToolStripMenuItem.Text = "PROJECT";
            // 
            // aDDFORMToolStripMenuItem
            // 
            aDDFORMToolStripMenuItem.Name = "aDDFORMToolStripMenuItem";
            aDDFORMToolStripMenuItem.Size = new Size(168, 26);
            aDDFORMToolStripMenuItem.Text = "ADD FORM";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripComboBox1 });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(726, 28);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(29, 25);
            toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStripComboBox1
            // 
            toolStripComboBox1.Name = "toolStripComboBox1";
            toolStripComboBox1.Size = new Size(121, 28);
            toolStripComboBox1.Click += toolStripComboBox1_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { propertiesToolStripMenuItem, filesToolStripMenuItem, locationToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(146, 76);
            // 
            // propertiesToolStripMenuItem
            // 
            propertiesToolStripMenuItem.Name = "propertiesToolStripMenuItem";
            propertiesToolStripMenuItem.Size = new Size(145, 24);
            propertiesToolStripMenuItem.Text = "Properties";
            // 
            // filesToolStripMenuItem
            // 
            filesToolStripMenuItem.Name = "filesToolStripMenuItem";
            filesToolStripMenuItem.Size = new Size(145, 24);
            filesToolStripMenuItem.Text = "Files";
            // 
            // locationToolStripMenuItem
            // 
            locationToolStripMenuItem.Name = "locationToolStripMenuItem";
            locationToolStripMenuItem.Size = new Size(145, 24);
            locationToolStripMenuItem.Text = "Location";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(726, 450);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private ToolStripMenuItem fILEToolStripMenuItem;
        private ToolStripMenuItem nEWToolStripMenuItem;
        private ToolStripMenuItem oPENToolStripMenuItem;
        private ToolStripMenuItem sAVEToolStripMenuItem;
        private ToolStripMenuItem sAVEASToolStripMenuItem;
        private ToolStripMenuItem eDITToolStripMenuItem;
        private ToolStripMenuItem uNDOToolStripMenuItem;
        private ToolStripMenuItem rEDOToolStripMenuItem;
        private ToolStripMenuItem vIEWToolStripMenuItem;
        private ToolStripMenuItem pROJECTToolStripMenuItem;
        private ToolStripMenuItem aDDFORMToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripComboBox toolStripComboBox1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem propertiesToolStripMenuItem;
        private ToolStripMenuItem filesToolStripMenuItem;
        private ToolStripMenuItem locationToolStripMenuItem;
        private ToolTip toolTip1;
    }
}
