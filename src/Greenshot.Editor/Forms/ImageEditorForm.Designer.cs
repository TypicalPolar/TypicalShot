/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom
 * 
 * For more information see: https://getgreenshot.org/
 * The Greenshot project is hosted on GitHub https://github.com/greenshot/greenshot
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using System.Windows.Forms;
using Greenshot.Editor.Controls;
using Greenshot.Editor.Drawing;

namespace Greenshot.Editor.Forms
{
    partial class ImageEditorForm {
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent() {
			this.components = new System.ComponentModel.Container();
			this.topToolStripContainer = new System.Windows.Forms.ToolStripContainer();
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.dimensionsLabel = new System.Windows.Forms.ToolStripStatusLabel();
			this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.panel1 = new NonJumpingPanel();
			this.toolsToolStrip = new ToolStripEx();
			this.btnCursor = new ToolStripButton();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.btnRect = new ToolStripButton();
			this.btnEllipse = new ToolStripButton();
			this.btnLine = new ToolStripButton();
			this.btnArrow = new ToolStripButton();
			this.btnFreehand = new ToolStripButton();
			this.btnText = new ToolStripButton();
			this.btnSpeechBubble = new ToolStripButton();
			this.btnStepLabel = new ToolStripButton();
			this.btnEmoji = new ToolStripButton();
			this.toolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
			this.btnHighlight = new ToolStripButton();
			this.btnObfuscate = new ToolStripButton();
			this.toolStripSplitButton1 = new ToolStripDropDownButton();
			this.addBorderToolStripMenuItem = new ToolStripMenuItem();
			this.addDropshadowToolStripMenuItem = new ToolStripMenuItem();
			this.tornEdgesToolStripMenuItem = new ToolStripMenuItem();
			this.grayscaleToolStripMenuItem = new ToolStripMenuItem();
			this.invertToolStripMenuItem = new ToolStripMenuItem();
			this.removeTransparencyToolStripMenuItem = new ToolStripMenuItem();
			this.btnResize = new ToolStripButton();
			this.toolStripSeparator13 = new System.Windows.Forms.ToolStripSeparator();
			this.btnCrop = new ToolStripButton();
			this.rotateCwToolstripButton = new ToolStripButton();
			this.rotateCcwToolstripButton = new ToolStripButton();
			this.menuStrip1 = new MenuStripEx();
			this.fileStripMenuItem = new ToolStripMenuItem();
			this.editToolStripMenuItem = new ToolStripMenuItem();
			this.undoToolStripMenuItem = new ToolStripMenuItem();
			this.redoToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripSeparator15 = new System.Windows.Forms.ToolStripSeparator();
			this.cutToolStripMenuItem = new ToolStripMenuItem();
			this.copyToolStripMenuItem = new ToolStripMenuItem();
			this.pasteToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
			this.duplicateToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
			this.preferencesToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
			this.insert_window_toolstripmenuitem = new ToolStripMenuItem();
			this.obfuscateTextToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
			this.selectAllToolStripMenuItem = new ToolStripMenuItem();
			this.removeObjectToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
			this.upToTopButton = new ToolStripButton();
			this.upOneLevelButton = new ToolStripButton();
			this.downOneLevelButton = new ToolStripButton();
			this.downToBottomButton = new ToolStripButton();
			this.saveElementsButton = new ToolStripButton();
			this.loadElementsButton = new ToolStripButton();
			this.pluginToolStripMenuItem = new ToolStripMenuItem();
			this.helpToolStripMenuItem = new ToolStripMenuItem();
			this.helpToolStripMenuItem1 = new ToolStripMenuItem();
			this.aboutToolStripMenuItem = new ToolStripMenuItem();
			this.destinationsToolStrip = new ToolStripEx();
			this.btnSave = new ToolStripAccentButton();
			this.btnClipboard = new ToolStripButton();
			this.btnUndo = new ToolStripButton();
			this.btnRedo = new ToolStripButton();
			this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
			this.propertiesToolStrip = new ToolStripEx();
			this.obfuscateModeButton = new BindableToolStripDropDownButton();
			this.btnCropDefault = new ToolStripButton();
			this.btnCropVertical = new ToolStripButton();
			this.btnCropHorizontal = new ToolStripButton();
			this.btnCropAuto = new ToolStripButton();
			this.cutMarkLabel = new ToolStripLabel();
			this.cutMarkStyleButton = new BindableToolStripDropDownButton();
			this.toothHeightLabel = new ToolStripLabel();
			this.toothHeightUpDown = new ToolStripNumericUpDown();
			this.toothRangeLabel = new ToolStripLabel();
			this.toothRangeUpDown = new ToolStripNumericUpDown();
			this.pixelizeToolStripMenuItem = new ToolStripMenuItem();
			this.blurToolStripMenuItem = new ToolStripMenuItem();
			this.cutMarkNoneMenuItem = new ToolStripMenuItem();
			this.cutMarkLineMenuItem = new ToolStripMenuItem();
			this.cutMarkZigZagMenuItem = new ToolStripMenuItem();
			this.cutMarkWaveMenuItem = new ToolStripMenuItem();
			this.cutMarkTornMenuItem = new ToolStripMenuItem();
			this.highlightModeButton = new BindableToolStripDropDownButton();
			this.textHighlightMenuItem = new ToolStripMenuItem();
			this.areaHighlightMenuItem = new ToolStripMenuItem();
			this.grayscaleHighlightMenuItem = new ToolStripMenuItem();
			this.magnifyMenuItem = new ToolStripMenuItem();
			this.btnFillColor = new ToolStripColorButton();
			this.btnLineColor = new ToolStripColorButton();
			this.lineThicknessButton = new ToolStripDropDownButton();
			this.lineThicknessUpDown = new ToolStripNumericUpDown();
			this.textAlignmentButton = new ToolStripAlignmentButton();
			this.toolStripSeparator17 = new System.Windows.Forms.ToolStripSeparator();
			this.counterLabel = new ToolStripLabel();
			this.counterUpDown = new ToolStripNumericUpDown();
			this.fontFamilyComboBox = new FontFamilyComboBox();
			this.fontSizeUpDown = new ToolStripNumericUpDown();
			this.fontBoldButton = new BindableToolStripButton();
			this.fontItalicButton = new BindableToolStripButton();
			this.blurRadiusLabel = new ToolStripLabel();
			this.blurRadiusUpDown = new ToolStripNumericUpDown();
			this.brightnessLabel = new ToolStripLabel();
			this.brightnessUpDown = new ToolStripNumericUpDown();
			this.magnificationFactorLabel = new ToolStripLabel();
			this.magnificationFactorUpDown = new ToolStripNumericUpDown();
			this.pixelSizeLabel = new ToolStripLabel();
			this.pixelSizeUpDown = new ToolStripNumericUpDown();
			this.arrowHeadsDropDownButton = new BindableToolStripDropDownButton();
			this.counterShapeButton = new BindableToolStripDropDownButton();
			this.counterRoundedSquareMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.counterCircleMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.counterDropMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.counterClassicCircleMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.arrowHeadStartMenuItem = new ToolStripMenuItem();
			this.arrowHeadEndMenuItem = new ToolStripMenuItem();
			this.arrowHeadBothMenuItem = new ToolStripMenuItem();
			this.arrowHeadNoneMenuItem = new ToolStripMenuItem();

			this.shadowButton = new BindableToolStripButton();
			this.toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
			this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
			this.btnConfirm = new BindableToolStripButton();
			this.btnApplyToImage = new ToolStripButton();
			this.btnCancel = new BindableToolStripButton();
			this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.closeToolStripMenuItem = new ToolStripMenuItem();
            this.closeAllToolStripMenuItem = new ToolStripMenuItem();
            this.closeTabToolStripMenuItem = new ToolStripMenuItem();
            this.tabStrip = new Greenshot.Editor.Tabs.EditorTabStrip();
            this.fileSavedStatusContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.copyPathMenuItem = new ToolStripMenuItem();
			this.openDirectoryMenuItem = new ToolStripMenuItem();
			this.zoomMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.zoomInMenuItem = new ToolStripMenuItem();
			this.zoomOutMenuItem = new ToolStripMenuItem();
			this.zoomMenuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.zoomBestFitMenuItem = new ToolStripMenuItem();
			this.zoomMenuSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.zoom25MenuItem = new ToolStripMenuItem();
			this.zoom50MenuItem = new ToolStripMenuItem();
			this.zoom66MenuItem = new ToolStripMenuItem();
			this.zoom75MenuItem = new ToolStripMenuItem();
			this.zoomMenuSeparator3 = new System.Windows.Forms.ToolStripSeparator();
			this.zoomActualSizeMenuItem = new ToolStripMenuItem();
			this.zoomMenuSeparator4 = new System.Windows.Forms.ToolStripSeparator();
			this.zoom200MenuItem = new ToolStripMenuItem();
			this.zoom300MenuItem = new ToolStripMenuItem();
			this.zoom400MenuItem = new ToolStripMenuItem();
			this.zoom600MenuItem = new ToolStripMenuItem();
			this.zoomStatusDropDownBtn = new ToolStripDropDownButton();
			this.statusStripSpacer = new System.Windows.Forms.ToolStripStatusLabel();
			this.topToolStripContainer.BottomToolStripPanel.SuspendLayout();
			this.topToolStripContainer.ContentPanel.SuspendLayout();
			this.topToolStripContainer.LeftToolStripPanel.SuspendLayout();
			this.topToolStripContainer.TopToolStripPanel.SuspendLayout();
			this.topToolStripContainer.SuspendLayout();
			this.statusStrip1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.toolsToolStrip.SuspendLayout();
			this.menuStrip1.SuspendLayout();
			this.zoomMenuStrip.SuspendLayout();
			this.destinationsToolStrip.SuspendLayout();
			this.propertiesToolStrip.SuspendLayout();
			this.fileSavedStatusContextMenu.SuspendLayout();
			this.SuspendLayout();
			// 
			// topToolStripContainer
			// 
			this.topToolStripContainer.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.topToolStripContainer.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			// 
			// topToolStripContainer.BottomToolStripPanel
			// 
			this.topToolStripContainer.BottomToolStripPanel.Controls.Add(this.statusStrip1);
			// 
			// topToolStripContainer.ContentPanel
			// 
			this.topToolStripContainer.ContentPanel.AutoScroll = true;
			this.topToolStripContainer.ContentPanel.Controls.Add(this.tableLayoutPanel1);
			this.topToolStripContainer.ContentPanel.Controls.Add(this.tabStrip);
			this.topToolStripContainer.ContentPanel.Size = new System.Drawing.Size(761, 385);
			this.topToolStripContainer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.topToolStripContainer.Location = new System.Drawing.Point(0, 0);
			this.topToolStripContainer.Name = "toolStripContainer1";
			this.topToolStripContainer.Size = new System.Drawing.Size(785, 485);
			this.topToolStripContainer.TabIndex = 2;
			this.topToolStripContainer.Text = "toolStripContainer1";
			this.topToolStripContainer.TopToolStripPanel.Join(this.propertiesToolStrip, 0);
			// 
			// statusStrip1
			// 
			this.statusStrip1.Dock = System.Windows.Forms.DockStyle.None;
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.dimensionsLabel,
									this.statusLabel,
									this.statusStripSpacer,
									this.zoomStatusDropDownBtn});
			this.statusStrip1.Location = new System.Drawing.Point(0, 0);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new System.Drawing.Size(785, 24);
			this.statusStrip1.TabIndex = 3;
			this.statusStrip1.Text = "statusStrip1";
			// 
			// dimensionsLabel
			// 
			this.dimensionsLabel.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
									| System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
									| System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
			this.dimensionsLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken;
			this.dimensionsLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.dimensionsLabel.Name = "dimensionsLabel";
			this.dimensionsLabel.Text = "123x321";
			// 
			// statusLabel
			// 
			this.statusLabel.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
									| System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
									| System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
			this.statusLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken;
			this.statusLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.statusLabel.Name = "statusLabel";
			this.statusLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.StatusLabelClicked);
			// 
			// tabStrip
			// 
			this.tabStrip.Dock = System.Windows.Forms.DockStyle.Top;
			this.tabStrip.Name = "tabStrip";
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.Control;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 385F));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(761, 385);
			this.tableLayoutPanel1.TabIndex = 3;
			// 
			// panel1
			// 
			this.panel1.AutoScroll = true;
			this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(3, 3);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(755, 379);
			this.panel1.TabIndex = 2;
			// 
			// toolsToolStrip
			// 
			this.toolsToolStrip.ClickThrough = true;
			this.toolsToolStrip.Dock = System.Windows.Forms.DockStyle.None;
			this.toolsToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolsToolStrip.Renderer = new CustomToolStripProfessionalRenderer();
			this.toolsToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.btnCursor,
									this.toolStripSeparator1,
									this.btnRect,
									this.btnEllipse,
									this.btnLine,
									this.btnArrow,
									this.btnFreehand,
									this.btnText,
									this.btnSpeechBubble,
									this.btnStepLabel,
									this.btnEmoji,
									this.toolStripSeparator14,
									this.btnHighlight,
									this.btnObfuscate,
									this.toolStripSplitButton1,
									this.toolStripSeparator13,
									this.btnCrop,
									this.rotateCwToolstripButton,
									this.rotateCcwToolstripButton,
									this.btnResize});
			this.toolsToolStrip.Name = "toolsToolStrip";
			this.toolsToolStrip.Stretch = true;
			this.toolsToolStrip.TabIndex = 0;
			this.toolsToolStrip.BackColor = System.Drawing.SystemColors.Control;
			this.toolsToolStrip.OverflowButton.DropDown.BackColor = System.Drawing.SystemColors.Control;
			// 
			// btnCursor
			// 
			this.btnCursor.Checked = true;
			this.btnCursor.CheckOnClick = true;
			this.btnCursor.CheckState = System.Windows.Forms.CheckState.Checked;
			this.btnCursor.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCursor.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCursor.Name = "btnCursor";
			this.btnCursor.Click += new System.EventHandler(this.BtnCursorClick);
			// 
			// toolStripSeparator1
			// 
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			// 
			// btnRect
			// 
			this.btnRect.CheckOnClick = true;
			this.btnRect.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnRect.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnRect.Name = "btnRect";
			this.btnRect.Click += new System.EventHandler(this.BtnRectClick);
			// 
			// btnEllipse
			// 
			this.btnEllipse.CheckOnClick = true;
			this.btnEllipse.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnEllipse.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnEllipse.Name = "btnEllipse";
			this.btnEllipse.Click += new System.EventHandler(this.BtnEllipseClick);
			// 
			// btnLine
			// 
			this.btnLine.CheckOnClick = true;
			this.btnLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnLine.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnLine.Name = "btnLine";
			this.btnLine.Click += new System.EventHandler(this.BtnLineClick);
			// 
			// btnArrow
			// 
			this.btnArrow.CheckOnClick = true;
			this.btnArrow.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnArrow.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnArrow.Name = "btnArrow";
			this.btnArrow.Click += new System.EventHandler(this.BtnArrowClick);
			// 
			// btnFreehand
			// 
			this.btnFreehand.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnFreehand.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnFreehand.Name = "btnFreehand";
			this.btnFreehand.Click += new System.EventHandler(this.BtnFreehandClick);
			// 
			// btnText
			// 
			this.btnText.CheckOnClick = true;
			this.btnText.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnText.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnText.Name = "btnText";
			this.btnText.Click += new System.EventHandler(this.BtnTextClick);
			// 
			// btnSpeechBubble
			// 
			this.btnSpeechBubble.CheckOnClick = true;
			this.btnSpeechBubble.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnSpeechBubble.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnSpeechBubble.Name = "btnSpeechBubble";
			this.btnSpeechBubble.Click += new System.EventHandler(this.BtnSpeechBubbleClick);
			// 
			// btnStepLabel
			// 
			this.btnStepLabel.CheckOnClick = true;
			this.btnStepLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnStepLabel.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnStepLabel.Name = "btnStepLabel";
			this.btnStepLabel.Click += new System.EventHandler(this.BtnStepLabelClick);
			// 
			// btnStepEmoji
			// 
			this.btnEmoji.CheckOnClick = true;
			this.btnEmoji.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnEmoji.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnEmoji.Name = "btnEmoji";
			this.btnEmoji.Click += new System.EventHandler(this.BtnEmojiClick);
			// 
			// toolStripSeparator14
			// 
			this.toolStripSeparator14.Name = "toolStripSeparator14";
			// 
			// btnHighlight
			// 
			this.btnHighlight.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnHighlight.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnHighlight.Name = "btnHighlight";
			this.btnHighlight.Click += new System.EventHandler(this.BtnHighlightClick);
			// 
			// btnObfuscate
			// 
			this.btnObfuscate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnObfuscate.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnObfuscate.Name = "btnObfuscate";
			this.btnObfuscate.Click += new System.EventHandler(this.BtnObfuscateClick);
			// 
			// toolStripSplitButton1
			// 
			this.toolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.toolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.addBorderToolStripMenuItem,
									this.addDropshadowToolStripMenuItem,
									this.tornEdgesToolStripMenuItem,
									this.grayscaleToolStripMenuItem,
									this.invertToolStripMenuItem,
									this.removeTransparencyToolStripMenuItem,
									this.obfuscateTextToolStripMenuItem
									});
			this.toolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolStripSplitButton1.Name = "toolStripSplitButton1";
			this.toolStripSplitButton1.ShowDropDownArrow = true;
			this.toolStripSplitButton1.Text = "toolStripSplitButton1";
			// 
			// addBorderToolStripMenuItem
			// 
			this.addBorderToolStripMenuItem.Name = "addBorderToolStripMenuItem";
			this.addBorderToolStripMenuItem.Click += new System.EventHandler(this.AddBorderToolStripMenuItemClick);
			// 
			// addDropshadowToolStripMenuItem
			// 
			this.addDropshadowToolStripMenuItem.Name = "addDropshadowToolStripMenuItem";
			this.addDropshadowToolStripMenuItem.Click += new System.EventHandler(this.AddDropshadowToolStripMenuItemClick);
			// 
			// tornEdgesToolStripMenuItem
			// 
			this.tornEdgesToolStripMenuItem.Name = "tornEdgesToolStripMenuItem";
			this.tornEdgesToolStripMenuItem.Click += new System.EventHandler(this.TornEdgesToolStripMenuItemClick);
			// 
			// grayscaleToolStripMenuItem
			// 
			this.grayscaleToolStripMenuItem.Name = "grayscaleToolStripMenuItem";
			this.grayscaleToolStripMenuItem.Click += new System.EventHandler(this.GrayscaleToolStripMenuItemClick);
			// 
			// invertToolStripMenuItem
			// 
			this.invertToolStripMenuItem.Name = "invertToolStripMenuItem";
			this.invertToolStripMenuItem.Click += new System.EventHandler(this.InvertToolStripMenuItemClick);
			// 
			// removeTransparencyToolStripMenuItem
			// 
			this.removeTransparencyToolStripMenuItem.Name = "removeTransparencyToolStripMenuItem";
			this.removeTransparencyToolStripMenuItem.Click += new System.EventHandler(this.RemoveTransparencyToolStripMenuItemClick);
			// 
			// btnResize
			// 
			this.btnResize.Name = "btnResize";
			this.btnResize.Click += new System.EventHandler(this.BtnResizeClick);
			this.btnResize.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnResize.ImageTransparentColor = System.Drawing.Color.Magenta;
			// 
			// toolStripSeparator13
			// 
			this.toolStripSeparator13.Name = "toolStripSeparator13";
			// 
			// btnCrop
			// 
			this.btnCrop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCrop.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCrop.Name = "btnCrop";
			this.btnCrop.Click += new System.EventHandler(this.BtnCropClick);
			// 
			// rotateCwToolstripButton
			// 
			this.rotateCwToolstripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.rotateCwToolstripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.rotateCwToolstripButton.Name = "rotateCwToolstripButton";
			this.rotateCwToolstripButton.Click += new System.EventHandler(this.RotateCwToolstripButtonClick);
			// 
			// rotateCcwToolstripButton
			// 
			this.rotateCcwToolstripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.rotateCcwToolstripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.rotateCcwToolstripButton.Name = "rotateCcwToolstripButton";
			this.rotateCcwToolstripButton.Click += new System.EventHandler(this.RotateCcwToolstripButtonClick);
			// 
			// menuStrip1
			// 
			this.menuStrip1.ClickThrough = true;
			this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.menuStrip1.Stretch = true;
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.fileStripMenuItem,
									this.editToolStripMenuItem,
									this.pluginToolStripMenuItem,
									this.helpToolStripMenuItem});
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
			this.menuStrip1.TabIndex = 1;
			// 
			// fileStripMenuItem
			// 
			this.fileStripMenuItem.Name = "fileStripMenuItem";
			this.fileStripMenuItem.Size = new System.Drawing.Size(37, 20);
			this.fileStripMenuItem.Text = "File";
			this.fileStripMenuItem.DropDownOpening += new System.EventHandler(this.FileMenuDropDownOpening);
			// Fix for BUG-1653, the DropDownOpening is not called when there are no children.
			this.fileStripMenuItem.DropDownItems.Add(toolStripSeparator9);
			// 
			// editToolStripMenuItem
			// 
			this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.undoToolStripMenuItem,
									this.redoToolStripMenuItem,
									this.toolStripSeparator15,
									this.cutToolStripMenuItem,
									this.copyToolStripMenuItem,
									this.pasteToolStripMenuItem,
									this.toolStripSeparator4,
									this.duplicateToolStripMenuItem,
									this.selectAllToolStripMenuItem,
									this.removeObjectToolStripMenuItem,
									this.toolStripSeparator12,
									this.preferencesToolStripMenuItem,
									this.toolStripSeparator5,
									this.insert_window_toolstripmenuitem});
			this.editToolStripMenuItem.Name = "editToolStripMenuItem";
			this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
			this.editToolStripMenuItem.Text = "Edit";
			this.editToolStripMenuItem.Click += new System.EventHandler(this.EditToolStripMenuItemClick);
			// 
			// undoToolStripMenuItem
			// 
			this.undoToolStripMenuItem.Enabled = false;
			this.undoToolStripMenuItem.Name = "undoToolStripMenuItem";
			this.undoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
			this.undoToolStripMenuItem.Text = "Undo";
			this.undoToolStripMenuItem.Click += new System.EventHandler(this.UndoToolStripMenuItemClick);
			// 
			// redoToolStripMenuItem
			// 
			this.redoToolStripMenuItem.Enabled = false;
			this.redoToolStripMenuItem.Name = "redoToolStripMenuItem";
			this.redoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
			this.redoToolStripMenuItem.Text = "Redo";
			this.redoToolStripMenuItem.Click += new System.EventHandler(this.RedoToolStripMenuItemClick);
			// 
			// toolStripSeparator15
			// 
			this.toolStripSeparator15.Name = "toolStripSeparator15";
			// 
			// cutToolStripMenuItem
			// 
			this.cutToolStripMenuItem.Enabled = false;
			this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
			this.cutToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
			this.cutToolStripMenuItem.Click += new System.EventHandler(this.CutToolStripMenuItemClick);
			// 
			// copyToolStripMenuItem
			// 
			this.copyToolStripMenuItem.Enabled = false;
			this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
			this.copyToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
			this.copyToolStripMenuItem.Click += new System.EventHandler(this.CopyToolStripMenuItemClick);
			// 
			// pasteToolStripMenuItem
			// 
			this.pasteToolStripMenuItem.Enabled = false;
			this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
			this.pasteToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
			this.pasteToolStripMenuItem.Click += new System.EventHandler(this.PasteToolStripMenuItemClick);
			// 
			// toolStripSeparator4
			// 
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			// 
			// duplicateToolStripMenuItem
			// 
			this.duplicateToolStripMenuItem.Enabled = false;
			this.duplicateToolStripMenuItem.Name = "duplicateToolStripMenuItem";
			this.duplicateToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
			this.duplicateToolStripMenuItem.Click += new System.EventHandler(this.DuplicateToolStripMenuItemClick);
			// 
			// toolStripSeparator12
			// 
			this.toolStripSeparator12.Name = "toolStripSeparator12";
			// 
			// preferencesToolStripMenuItem
			// 
			this.preferencesToolStripMenuItem.Name = "preferencesToolStripMenuItem";
			this.preferencesToolStripMenuItem.Click += new System.EventHandler(this.PreferencesToolStripMenuItemClick);
			// 
			// toolStripSeparator5
			// 
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			// 
			// insert_window_toolstripmenuitem
			// 
			this.insert_window_toolstripmenuitem.Name = "insert_window_toolstripmenuitem";
			this.insert_window_toolstripmenuitem.MouseEnter += new System.EventHandler(this.Insert_window_toolstripmenuitemMouseEnter);
			// 
			// obfuscateTextToolStripMenuItem
			// 
			this.obfuscateTextToolStripMenuItem.Name = "obfuscateTextToolStripMenuItem";
			this.obfuscateTextToolStripMenuItem.Click += new System.EventHandler(this.ObfuscateTextToolStripMenuItemClick);
			// 
			// toolStripSeparator8
			// 
			this.toolStripSeparator8.Name = "toolStripSeparator8";
			// 
			// selectAllToolStripMenuItem
			// 
			this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
			this.selectAllToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
			this.selectAllToolStripMenuItem.Click += new System.EventHandler(this.SelectAllToolStripMenuItemClick);
			// 
			// removeObjectToolStripMenuItem
			// 
			this.removeObjectToolStripMenuItem.Enabled = false;
			this.removeObjectToolStripMenuItem.Name = "removeObjectToolStripMenuItem";
			this.removeObjectToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Delete;
			this.removeObjectToolStripMenuItem.Click += new System.EventHandler(this.RemoveObjectToolStripMenuItemClick);
			// 
			// toolStripSeparator7
			// 
			this.toolStripSeparator7.Name = "toolStripSeparator7";
			// 
			// upToTopButton
			// 
			this.upToTopButton.Enabled = false;
			this.upToTopButton.Name = "upToTopButton";
			this.upToTopButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.upToTopButton.Click += new System.EventHandler(this.UpToTopButtonClick);
			// 
			// upOneLevelButton
			// 
			this.upOneLevelButton.Enabled = false;
			this.upOneLevelButton.Name = "upOneLevelButton";
			this.upOneLevelButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.upOneLevelButton.Click += new System.EventHandler(this.UpOneLevelButtonClick);
			// 
			// downOneLevelButton
			// 
			this.downOneLevelButton.Enabled = false;
			this.downOneLevelButton.Name = "downOneLevelButton";
			this.downOneLevelButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.downOneLevelButton.Click += new System.EventHandler(this.DownOneLevelButtonClick);
			// 
			// downToBottomButton
			// 
			this.downToBottomButton.Enabled = false;
			this.downToBottomButton.Name = "downToBottomButton";
			this.downToBottomButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.downToBottomButton.Click += new System.EventHandler(this.DownToBottomButtonClick);
			// 
			// saveElementsButton
			// 
			this.saveElementsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.saveElementsButton.Name = "saveElementsButton";
			this.saveElementsButton.Click += new System.EventHandler(this.SaveElementsButtonClick);
			// 
			// loadElementsButton
			// 
			this.loadElementsButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.loadElementsButton.Name = "loadElementsButton";
			this.loadElementsButton.Click += new System.EventHandler(this.LoadElementsButtonClick);
			// 
			// pluginToolStripMenuItem
			// 
			this.pluginToolStripMenuItem.Name = "pluginToolStripMenuItem";
			this.pluginToolStripMenuItem.Text = "Plugins";
			this.pluginToolStripMenuItem.Visible = false;
			// 
			// helpToolStripMenuItem
			// 
			this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.helpToolStripMenuItem1,
									this.aboutToolStripMenuItem});
			this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
			this.helpToolStripMenuItem.Text = "Help";
			// 
			// helpToolStripMenuItem1
			// 
			this.helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
			this.helpToolStripMenuItem1.ShortcutKeys = System.Windows.Forms.Keys.F1;
			this.helpToolStripMenuItem1.Click += new System.EventHandler(this.HelpToolStripMenuItem1Click);
			// 
			// aboutToolStripMenuItem
			// 
			this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
			this.aboutToolStripMenuItem.Click += new System.EventHandler(this.AboutToolStripMenuItemClick);
			// 
			// destinationsToolStrip
			// 
			this.destinationsToolStrip.ClickThrough = true;
			this.destinationsToolStrip.Dock = System.Windows.Forms.DockStyle.Fill;
			this.destinationsToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.destinationsToolStrip.Name = "toolStrip1";
			this.destinationsToolStrip.Stretch = true;
			this.destinationsToolStrip.TabIndex = 0;
			this.destinationsToolStrip.Renderer = new CustomToolStripProfessionalRenderer();
			this.destinationsToolStrip.BackColor = System.Drawing.SystemColors.Control;
			this.destinationsToolStrip.OverflowButton.DropDown.BackColor = System.Drawing.SystemColors.Control;
			this.destinationsToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.btnUndo,
									this.btnRedo,
									this.btnClipboard,
									this.toolStripSeparator6,
									this.btnSave});
			// 
			// btnSave
			// 
			this.btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.btnSave.Name = "btnSave";
			this.btnSave.Click += new System.EventHandler(this.BtnSaveClick);
			// 
			// btnClipboard
			// 
			this.btnClipboard.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnClipboard.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnClipboard.Name = "btnClipboard";
			this.btnClipboard.Click += new System.EventHandler(this.BtnClipboardClick);
			// 
			// btnUndo
			// 
			this.btnUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnUndo.Enabled = false;
			this.btnUndo.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnUndo.Name = "btnUndo";
			this.btnUndo.Click += new System.EventHandler(this.BtnUndoClick);
			// 
			// btnRedo
			// 
			this.btnRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnRedo.Enabled = false;
			this.btnRedo.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnRedo.Name = "btnRedo";
			this.btnRedo.Click += new System.EventHandler(this.BtnRedoClick);
			// 
			// toolStripSeparator6
			// 
			this.toolStripSeparator6.Name = "toolStripSeparator6";
			// 
			// propertiesToolStrip
			// 
			this.propertiesToolStrip.ClickThrough = true;
			this.propertiesToolStrip.Dock = System.Windows.Forms.DockStyle.Fill;
			this.propertiesToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.propertiesToolStrip.Name = "propertiesToolStrip";
			this.propertiesToolStrip.Stretch = true;
			this.propertiesToolStrip.TabIndex = 2;
			this.propertiesToolStrip.Renderer = new CustomToolStripProfessionalRenderer();
			this.propertiesToolStrip.BackColor = System.Drawing.SystemColors.Control;
			this.propertiesToolStrip.OverflowButton.DropDown.BackColor = System.Drawing.SystemColors.Control;
			this.propertiesToolStrip.Paint += PropertiesToolStrip_Paint;
			this.propertiesToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.upToTopButton,
									this.upOneLevelButton,
									this.downOneLevelButton,
									this.downToBottomButton,
									this.toolStripSeparator7,
									this.saveElementsButton,
									this.loadElementsButton,
									this.toolStripSeparator8,
									this.btnLineColor,
									this.btnFillColor,
									this.toolStripSeparator,
									this.lineThicknessButton,
									this.lineThicknessUpDown,
									this.toolStripSeparator10,
									this.obfuscateModeButton,
									this.highlightModeButton,
									this.arrowHeadsDropDownButton,
									this.fontFamilyComboBox,
									this.fontSizeUpDown,
									this.fontBoldButton,
									this.fontItalicButton,
									this.textAlignmentButton,
									this.blurRadiusLabel,
									this.blurRadiusUpDown,
									this.brightnessLabel,
									this.brightnessUpDown,
									this.magnificationFactorLabel,
									this.magnificationFactorUpDown,
									this.pixelSizeLabel,
									this.pixelSizeUpDown,
									this.btnCropDefault,
									this.btnCropVertical,
									this.btnCropHorizontal,
									this.btnCropAuto,
									this.cutMarkLabel,
									this.cutMarkStyleButton,
									this.toothHeightLabel,
									this.toothHeightUpDown,
									this.toothRangeLabel,
									this.toothRangeUpDown,
									this.counterShapeButton,
									this.counterLabel,
									this.counterUpDown,
									this.toolStripSeparator17,
									this.shadowButton,
									this.btnConfirm,
									this.btnCancel,
									this.btnApplyToImage});
			// 
			// obfuscateModeButton
			// 
			this.obfuscateModeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
			this.obfuscateModeButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.pixelizeToolStripMenuItem,
									this.blurToolStripMenuItem});
			this.obfuscateModeButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.obfuscateModeButton.Name = "obfuscateModeButton";
			this.obfuscateModeButton.SelectedTag = FilterContainer.PreparedFilter.BLUR;
			this.obfuscateModeButton.Tag = FilterContainer.PreparedFilter.BLUR;
			// 
			this.obfuscateModeButton.DropDownItemClicked += FilterPresetDropDownItemClicked;
			// pixelizeToolStripMenuItem
			// 
			this.pixelizeToolStripMenuItem.Name = "pixelizeToolStripMenuItem";
			this.pixelizeToolStripMenuItem.Tag = FilterContainer.PreparedFilter.PIXELIZE;
			// 
			// blurToolStripMenuItem
			// 
			this.blurToolStripMenuItem.Name = "blurToolStripMenuItem";
			this.blurToolStripMenuItem.Tag = FilterContainer.PreparedFilter.BLUR;

			// 
			// btnCropDefault
			// 
			this.btnCropDefault.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCropDefault.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCropDefault.Name = "btnCropDefault";
			this.btnCropDefault.Tag = CropContainer.CropModes.Default;
			this.btnCropDefault.Click += new System.EventHandler(this.CropModeButtonClick);
			// 
			// btnCropVertical
			// 
			this.btnCropVertical.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCropVertical.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCropVertical.Name = "btnCropVertical";
			this.btnCropVertical.Tag = CropContainer.CropModes.Vertical;
			this.btnCropVertical.Click += new System.EventHandler(this.CropModeButtonClick);
			// 
			// btnCropHorizontal
			// 
			this.btnCropHorizontal.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCropHorizontal.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCropHorizontal.Name = "btnCropHorizontal";
			this.btnCropHorizontal.Tag = CropContainer.CropModes.Horizontal;
			this.btnCropHorizontal.Click += new System.EventHandler(this.CropModeButtonClick);
			// 
			// btnCropAuto
			// 
			this.btnCropAuto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCropAuto.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCropAuto.Name = "btnCropAuto";
			this.btnCropAuto.Tag = CropContainer.CropModes.AutoCrop;
			this.btnCropAuto.Click += new System.EventHandler(this.CropModeButtonClick);
			// 
			// cutMarkLabel
			// 
			this.cutMarkLabel.Name = "cutMarkLabel";
			// 
			// cutMarkStyleButton
			// 
			this.cutMarkStyleButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.cutMarkStyleButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.cutMarkNoneMenuItem,
									this.cutMarkLineMenuItem,
									this.cutMarkZigZagMenuItem,
									this.cutMarkWaveMenuItem,
									this.cutMarkTornMenuItem});
			this.cutMarkStyleButton.Name = "cutMarkStyleButton";
			this.cutMarkStyleButton.SelectedTag = CutMarkStyle.None;
			this.cutMarkStyleButton.Tag = CutMarkStyle.None;
			// 
			// cutMarkNoneMenuItem
			// 
			this.cutMarkNoneMenuItem.Name = "cutMarkNoneMenuItem";
			this.cutMarkNoneMenuItem.Tag = CutMarkStyle.None;
			// 
			// cutMarkLineMenuItem
			// 
			this.cutMarkLineMenuItem.Name = "cutMarkLineMenuItem";
			this.cutMarkLineMenuItem.Tag = CutMarkStyle.Line;
			// 
			// cutMarkZigZagMenuItem
			// 
			this.cutMarkZigZagMenuItem.Name = "cutMarkZigZagMenuItem";
			this.cutMarkZigZagMenuItem.Tag = CutMarkStyle.ZigZag;
			// 
			// cutMarkWaveMenuItem
			// 
			this.cutMarkWaveMenuItem.Name = "cutMarkWaveMenuItem";
			this.cutMarkWaveMenuItem.Tag = CutMarkStyle.Wave;
			// 
			// cutMarkTornMenuItem
			// 
			this.cutMarkTornMenuItem.Name = "cutMarkTornMenuItem";
			this.cutMarkTornMenuItem.Tag = CutMarkStyle.Torn;

			// 
			// highlightModeButton
			// 
			this.highlightModeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
			this.highlightModeButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.textHighlightMenuItem,
									this.areaHighlightMenuItem,
									this.grayscaleHighlightMenuItem,
									this.magnifyMenuItem});
			this.highlightModeButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.highlightModeButton.Name = "highlightModeButton";
			this.highlightModeButton.SelectedTag = FilterContainer.PreparedFilter.TEXT_HIGHTLIGHT;
			this.highlightModeButton.Tag = FilterContainer.PreparedFilter.TEXT_HIGHTLIGHT;
            this.highlightModeButton.DropDownItemClicked += FilterPresetDropDownItemClicked;
			// 
			// textHighlightMenuItem
			// 
			this.textHighlightMenuItem.Name = "textHighlightMenuItem";
			this.textHighlightMenuItem.Tag = FilterContainer.PreparedFilter.TEXT_HIGHTLIGHT;
			// 
			// areaHighlightMenuItem
			// 
			this.areaHighlightMenuItem.Name = "areaHighlightMenuItem";
			this.areaHighlightMenuItem.Tag = FilterContainer.PreparedFilter.AREA_HIGHLIGHT;
			// 
			// grayscaleHighlightMenuItem
			// 
			this.grayscaleHighlightMenuItem.Name = "grayscaleHighlightMenuItem";
			this.grayscaleHighlightMenuItem.Tag = FilterContainer.PreparedFilter.GRAYSCALE;
			// 
			// magnifyMenuItem
			// 
			this.magnifyMenuItem.Name = "magnifyMenuItem";
			this.magnifyMenuItem.Tag = FilterContainer.PreparedFilter.MAGNIFICATION;
			// 
			// btnFillColor
			// 
			this.btnFillColor.Name = "btnFillColor";
			this.btnFillColor.AllowsTransparent = true;
			this.btnFillColor.SelectedColor = System.Drawing.Color.Transparent;
			// 
			// btnLineColor
			// 
			this.btnLineColor.Name = "btnLineColor";
			this.btnLineColor.SelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(222)))), ((int)(((byte)(250)))));
			// 
			// counterLabel
			// 
			this.counterLabel.Name = "counterLabel";
			// 
			// counterUpDown
			// 
			this.counterUpDown.DecimalPlaces = 0;
			this.counterUpDown.Increment = 1;
			this.counterUpDown.Maximum = 9999;
			this.counterUpDown.Minimum = 0;
			this.counterUpDown.Name = "counterUpDown";
			this.counterUpDown.Text = "1";
			this.counterUpDown.Value = 1;
			this.counterUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.counterUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// toothHeightLabel
			// 
			this.toothHeightLabel.Name = "toothHeightLabel";
			// 
			// toothHeightUpDown
			// 
			this.toothHeightUpDown.DecimalPlaces = 0;
			this.toothHeightUpDown.Increment = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.toothHeightUpDown.Maximum = new decimal(new int[] {
									40,
									0,
									0,
									0});
			this.toothHeightUpDown.Minimum = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.toothHeightUpDown.Name = "toothHeightUpDown";
			this.toothHeightUpDown.Text = "12";
			this.toothHeightUpDown.Value = new decimal(new int[] {
									12,
									0,
									0,
									0});
			this.toothHeightUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.toothHeightUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// toothRangeLabel
			// 
			this.toothRangeLabel.Name = "toothRangeLabel";
			// 
			// toothRangeUpDown
			// 
			this.toothRangeUpDown.DecimalPlaces = 0;
			this.toothRangeUpDown.Increment = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.toothRangeUpDown.Maximum = new decimal(new int[] {
									40,
									0,
									0,
									0});
			this.toothRangeUpDown.Minimum = new decimal(new int[] {
									2,
									0,
									0,
									0});
			this.toothRangeUpDown.Name = "toothRangeUpDown";
			this.toothRangeUpDown.Text = "20";
			this.toothRangeUpDown.Value = new decimal(new int[] {
									20,
									0,
									0,
									0});
			this.toothRangeUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.toothRangeUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// lineThicknessButton
			// 
			this.lineThicknessButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.lineThicknessButton.Name = "lineThicknessButton";
			// 
			// textAlignmentButton
			// 
			this.textAlignmentButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.textAlignmentButton.Name = "textAlignmentButton";
			// 
			// toolStripSeparator17
			// 
			this.toolStripSeparator17.Name = "toolStripSeparator17";
			// 
			// lineThicknessUpDown
			// 
			this.lineThicknessUpDown.DecimalPlaces = 0;
			this.lineThicknessUpDown.Increment = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.lineThicknessUpDown.Maximum = new decimal(new int[] {
									100,
									0,
									0,
									0});
			this.lineThicknessUpDown.Minimum = new decimal(new int[] {
									0,
									0,
									0,
									0});
			this.lineThicknessUpDown.Name = "lineThicknessUpDown";
			this.lineThicknessUpDown.Text = "0";
			this.lineThicknessUpDown.Value = new decimal(new int[] {
									0,
									0,
									0,
									0});
			this.lineThicknessUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.lineThicknessUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// fontFamilyComboBox
			// 
			this.fontFamilyComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.fontFamilyComboBox.MaxDropDownItems = 20;
			this.fontFamilyComboBox.Name = "fontFamilyComboBox";
			this.fontFamilyComboBox.Size = new System.Drawing.Size(200, 20);
			this.fontFamilyComboBox.Text = "Aharoni";
			this.fontFamilyComboBox.Padding = new System.Windows.Forms.Padding(2,0,0,2);
			this.fontFamilyComboBox.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.fontFamilyComboBox.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
            this.fontFamilyComboBox.PropertyChanged += FontPropertyChanged;
			// 
			// fontSizeUpDown
			// 
			this.fontSizeUpDown.DecimalPlaces = 0;
			this.fontSizeUpDown.Increment = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.fontSizeUpDown.Maximum = new decimal(new int[] {
									500,
									0,
									0,
									0});
			this.fontSizeUpDown.Minimum = new decimal(new int[] {
									7,
									0,
									0,
									0});
			this.fontSizeUpDown.Name = "fontSizeUpDown";
			this.fontSizeUpDown.Text = "12";
			this.fontSizeUpDown.Value = new decimal(new int[] {
									12,
									0,
									0,
									0});
			this.fontSizeUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.fontSizeUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// fontBoldButton
			// 
			this.fontBoldButton.CheckOnClick = true;
			this.fontBoldButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.fontBoldButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.fontBoldButton.Name = "fontBoldButton";
			this.fontBoldButton.Text = "Bold";
			this.fontBoldButton.Click += new System.EventHandler(this.FontBoldButtonClick);
			// 
			// fontItalicButton
			// 
			this.fontItalicButton.CheckOnClick = true;
			this.fontItalicButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.fontItalicButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.fontItalicButton.Name = "fontItalicButton";
			this.fontItalicButton.Text = "Italic";
			this.fontItalicButton.Click += new System.EventHandler(this.FontItalicButtonClick);
			// 
			// blurRadiusLabel
			// 
			this.blurRadiusLabel.Name = "blurRadiusLabel";
			this.blurRadiusLabel.Text = "Blur radius";
			// 
			// blurRadiusUpDown
			// 
			this.blurRadiusUpDown.DecimalPlaces = 0;
			this.blurRadiusUpDown.Increment = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.blurRadiusUpDown.Maximum = new decimal(new int[] {
									100,
									0,
									0,
									0});
			this.blurRadiusUpDown.Minimum = new decimal(new int[] {
									0,
									0,
									0,
									0});
			this.blurRadiusUpDown.Name = "blurRadiusUpDown";
			this.blurRadiusUpDown.Text = "1";
			this.blurRadiusUpDown.Value = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.blurRadiusUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.blurRadiusUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// brightnessLabel
			// 
			this.brightnessLabel.Name = "brightnessLabel";
			this.brightnessLabel.Text = "Brightness";
			// 
			// brightnessUpDown
			// 
			this.brightnessUpDown.DecimalPlaces = 0;
			this.brightnessUpDown.Increment = new decimal(new int[] {
									5,
									0,
									0,
									0});
			this.brightnessUpDown.Maximum = new decimal(new int[] {
									200,
									0,
									0,
									0});
			this.brightnessUpDown.Minimum = new decimal(new int[] {
									0,
									0,
									0,
									0});
			this.brightnessUpDown.Name = "brightnessUpDown";
			this.brightnessUpDown.Text = "100";
			this.brightnessUpDown.Value = new decimal(new int[] {
									100,
									0,
									0,
									0});
			this.brightnessUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.brightnessUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// magnificationFactorLabel
			// 
			this.magnificationFactorLabel.Name = "magnificationFactorLabel";
			this.magnificationFactorLabel.Tag = FilterContainer.PreparedFilter.MAGNIFICATION;
			// 
			// magnificationFactorUpDown
			// 
			this.magnificationFactorUpDown.DecimalPlaces = 0;
			this.magnificationFactorUpDown.Increment = new decimal(new int[] {
									2,
									0,
									0,
									0});
			this.magnificationFactorUpDown.Maximum = new decimal(new int[] {
									8,
									0,
									0,
									0});
			this.magnificationFactorUpDown.Minimum = new decimal(new int[] {
									2,
									0,
									0,
									0});
			this.magnificationFactorUpDown.Name = "magnificationFactorUpDown";
			this.magnificationFactorUpDown.Text = "2";
			this.magnificationFactorUpDown.Value = new decimal(new int[] {
									2,
									0,
									0,
									0});
			this.magnificationFactorUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.magnificationFactorUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// pixelSizeLabel
			// 
			this.pixelSizeLabel.Name = "pixelSizeLabel";
			// 
			// pixelSizeUpDown
			// 
			this.pixelSizeUpDown.DecimalPlaces = 0;
			this.pixelSizeUpDown.Increment = new decimal(new int[] {
									1,
									0,
									0,
									0});
			this.pixelSizeUpDown.Maximum = new decimal(new int[] {
									100,
									0,
									0,
									0});
			this.pixelSizeUpDown.Minimum = new decimal(new int[] {
									2,
									0,
									0,
									0});
			this.pixelSizeUpDown.Name = "pixelSizeUpDown";
			this.pixelSizeUpDown.Text = "5";
			this.pixelSizeUpDown.Value = new decimal(new int[] {
									5,
									0,
									0,
									0});
			this.pixelSizeUpDown.GotFocus += new System.EventHandler(this.ToolBarFocusableElementGotFocus);
			this.pixelSizeUpDown.LostFocus += new System.EventHandler(this.ToolBarFocusableElementLostFocus);
			// 
			// counterShapeButton
			// 
			this.counterShapeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
			this.counterShapeButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.counterRoundedSquareMenuItem,
									this.counterCircleMenuItem,
									this.counterDropMenuItem,
									this.counterClassicCircleMenuItem});
			this.counterShapeButton.Name = "counterShapeButton";
			this.counterShapeButton.SelectedTag = CounterShape.RoundedSquare;
			this.counterShapeButton.Tag = CounterShape.RoundedSquare;
			// 
			// counterRoundedSquareMenuItem
			// 
			this.counterRoundedSquareMenuItem.Name = "counterRoundedSquareMenuItem";
			this.counterRoundedSquareMenuItem.Tag = CounterShape.RoundedSquare;
			// 
			// counterCircleMenuItem
			// 
			this.counterCircleMenuItem.Name = "counterCircleMenuItem";
			this.counterCircleMenuItem.Tag = CounterShape.Circle;
			// 
			// counterDropMenuItem
			// 
			this.counterDropMenuItem.Name = "counterDropMenuItem";
			this.counterDropMenuItem.Tag = CounterShape.Drop;
			// 
			// counterClassicCircleMenuItem
			// 
			this.counterClassicCircleMenuItem.Name = "counterClassicCircleMenuItem";
			this.counterClassicCircleMenuItem.Tag = CounterShape.ClassicCircle;
			// 
			// arrowHeadsDropDownButton
			// 
			this.arrowHeadsDropDownButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
			this.arrowHeadsDropDownButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.arrowHeadStartMenuItem,
									this.arrowHeadEndMenuItem,
									this.arrowHeadBothMenuItem,
									this.arrowHeadNoneMenuItem});
			this.arrowHeadsDropDownButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.arrowHeadsDropDownButton.Name = "arrowHeadsDropDownButton";
			this.arrowHeadsDropDownButton.SelectedTag = ArrowContainer.ArrowHeadCombination.END_POINT;
			this.arrowHeadsDropDownButton.Tag = ArrowContainer.ArrowHeadCombination.END_POINT;
			this.arrowHeadsDropDownButton.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.ArrowHeadsDropDownButtonDropDownItemClicked);
			// 
			// arrowHeadStartMenuItem
			// 
			this.arrowHeadStartMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;

			this.arrowHeadStartMenuItem.Name = "arrowHeadStartMenuItem";
			this.arrowHeadStartMenuItem.Tag = ArrowContainer.ArrowHeadCombination.START_POINT;
			// 
			// arrowHeadEndMenuItem
			// 
			this.arrowHeadEndMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;

			this.arrowHeadEndMenuItem.Name = "arrowHeadEndMenuItem";
			this.arrowHeadEndMenuItem.Tag = ArrowContainer.ArrowHeadCombination.END_POINT;
			// 
			// arrowHeadBothMenuItem
			// 
			this.arrowHeadBothMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;

			this.arrowHeadBothMenuItem.Name = "arrowHeadBothMenuItem";
			this.arrowHeadBothMenuItem.Tag = ArrowContainer.ArrowHeadCombination.BOTH;
			// 
			// arrowHeadNoneMenuItem
			// 
			this.arrowHeadNoneMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;

			this.arrowHeadNoneMenuItem.Name = "arrowHeadNoneMenuItem";
			this.arrowHeadNoneMenuItem.Tag = ArrowContainer.ArrowHeadCombination.NONE;
			// 
			// shadowButton
			// 
			this.shadowButton.CheckOnClick = true;
			this.shadowButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.shadowButton.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.shadowButton.Name = "shadowButton";
			// 
			// toolStripSeparator
			// 
			this.toolStripSeparator.Name = "toolStripSeparator";
			// 
			// toolStripSeparator10
			// 
			this.toolStripSeparator10.Name = "toolStripSeparator10";
			// 
			// btnApplyToImage
			// 
			this.btnApplyToImage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
			this.btnApplyToImage.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnApplyToImage.Name = "btnApplyToImage";
			this.btnApplyToImage.Click += new System.EventHandler(this.BtnApplyToImageClick);
			// 
			// btnConfirm
			// 
			this.btnConfirm.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnConfirm.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnConfirm.Name = "btnConfirm";
			this.btnConfirm.Text = "Confirm";
			this.btnConfirm.Click += new System.EventHandler(this.BtnConfirmClick);
			// 
			// btnCancel
			// 
			this.btnCancel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Text = "Cancel";
			this.btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
			// 
			// toolStripSeparator9
			// 
			this.toolStripSeparator9.Name = "toolStripSeparator9";
            // 
            // closeAllToolStripMenuItem
            // 
			this.closeAllToolStripMenuItem.Name = "closeAllToolStripMenuItem";
			this.closeAllToolStripMenuItem.Click += new System.EventHandler(this.CloseAllToolStripMenuItemClick);
            // 
            // closeTabToolStripMenuItem
            // 
            this.closeTabToolStripMenuItem.Name = "closeTabToolStripMenuItem";
            this.closeTabToolStripMenuItem.Click += new System.EventHandler(this.CloseTabToolStripMenuItemClick);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.CloseToolStripMenuItemClick);
            // 
            // fileSavedStatusContextMenu
            // 
            this.fileSavedStatusContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.copyPathMenuItem,
									this.openDirectoryMenuItem});
			this.fileSavedStatusContextMenu.Name = "contextMenuStrip1";
			// 
			// copyPathMenuItem
			// 
			this.copyPathMenuItem.Name = "copyPathMenuItem";
			this.copyPathMenuItem.Click += new System.EventHandler(this.CopyPathMenuItemClick);
			// 
			// openDirectoryMenuItem
			// 
			this.openDirectoryMenuItem.Name = "openDirectoryMenuItem";
			this.openDirectoryMenuItem.Click += new System.EventHandler(this.OpenDirectoryMenuItemClick);
			// 
			// zoomMenuStrip
			// 
			this.zoomMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.zoomInMenuItem,
			this.zoomOutMenuItem,
			this.zoomMenuSeparator1,
			this.zoomBestFitMenuItem,
			this.zoomMenuSeparator2,
			this.zoom25MenuItem,
			this.zoom50MenuItem,
			this.zoom66MenuItem,
			this.zoom75MenuItem,
			this.zoomMenuSeparator3,
			this.zoomActualSizeMenuItem,
			this.zoomMenuSeparator4,
			this.zoom200MenuItem,
			this.zoom300MenuItem,
			this.zoom400MenuItem,
			this.zoom600MenuItem});
			this.zoomMenuStrip.Name = "zoomMenuStrip";
			this.zoomMenuStrip.Size = new System.Drawing.Size(210, 292);
			// 
			// zoomInMenuItem
			// 
			this.zoomInMenuItem.Name = "zoomInMenuItem";
			this.zoomInMenuItem.ShortcutKeyDisplayString = "Ctrl++";
			this.zoomInMenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoomInMenuItem.Text = "Zoom In";
			this.zoomInMenuItem.Click += new System.EventHandler(this.ZoomInMenuItemClick);
			// 
			// zoomOutMenuItem
			// 
			this.zoomOutMenuItem.Name = "zoomOutMenuItem";
			this.zoomOutMenuItem.ShortcutKeyDisplayString = "Ctrl+-";
			this.zoomOutMenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoomOutMenuItem.Text = "Zoom Out";
			this.zoomOutMenuItem.Click += new System.EventHandler(this.ZoomOutMenuItemClick);
			// 
			// zoomMenuSeparator1
			// 
			this.zoomMenuSeparator1.Name = "zoomMenuSeparator1";
			this.zoomMenuSeparator1.Size = new System.Drawing.Size(206, 6);
			// 
			// zoomBestFitMenuItem
			// 
			this.zoomBestFitMenuItem.Name = "zoomBestFitMenuItem";
			this.zoomBestFitMenuItem.ShortcutKeyDisplayString = "Ctrl+9";
			this.zoomBestFitMenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoomBestFitMenuItem.Text = "Best Fit";
			this.zoomBestFitMenuItem.Click += new System.EventHandler(this.ZoomBestFitMenuItemClick);
			// 
			// zoomMenuSeparator2
			// 
			this.zoomMenuSeparator2.Name = "zoomMenuSeparator2";
			this.zoomMenuSeparator2.Size = new System.Drawing.Size(206, 6);
			// 
			// zoom25MenuItem
			// 
			this.zoom25MenuItem.Name = "zoom25MenuItem";
			this.zoom25MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom25MenuItem.Tag = "1/4";
			this.zoom25MenuItem.Text = "25%";
			this.zoom25MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoom50MenuItem
			// 
			this.zoom50MenuItem.Name = "zoom50MenuItem";
			this.zoom50MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom50MenuItem.Tag = "1/2";
			this.zoom50MenuItem.Text = "50%";
			this.zoom50MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoom66MenuItem
			// 
			this.zoom66MenuItem.Name = "zoom66MenuItem";
			this.zoom66MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom66MenuItem.Tag = "2/3";
			this.zoom66MenuItem.Text = "66%";
			this.zoom66MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoom75MenuItem
			// 
			this.zoom75MenuItem.Name = "zoom75MenuItem";
			this.zoom75MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom75MenuItem.Tag = "3/4";
			this.zoom75MenuItem.Text = "75%";
			this.zoom75MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoomMenuSeparator3
			// 
			this.zoomMenuSeparator3.Name = "zoomMenuSeparator3";
			this.zoomMenuSeparator3.Size = new System.Drawing.Size(206, 6);
			// 
			// zoomActualSizeMenuItem
			// 
			this.zoomActualSizeMenuItem.Name = "zoomActualSizeMenuItem";
			this.zoomActualSizeMenuItem.ShortcutKeyDisplayString = "Ctrl+0";
			this.zoomActualSizeMenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoomActualSizeMenuItem.Tag = "1/1";
			this.zoomActualSizeMenuItem.Text = "100% - Actual Size";
			this.zoomActualSizeMenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoomMenuSeparator4
			// 
			this.zoomMenuSeparator4.Name = "zoomMenuSeparator4";
			this.zoomMenuSeparator4.Size = new System.Drawing.Size(206, 6);
			// 
			// zoom200MenuItem
			// 
			this.zoom200MenuItem.Name = "zoom200MenuItem";
			this.zoom200MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom200MenuItem.Tag = "2/1";
			this.zoom200MenuItem.Text = "200%";
			this.zoom200MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoom300MenuItem
			// 
			this.zoom300MenuItem.Name = "zoom300MenuItem";
			this.zoom300MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom300MenuItem.Tag = "3/1";
			this.zoom300MenuItem.Text = "300%";
			this.zoom300MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoom400MenuItem
			// 
			this.zoom400MenuItem.Name = "zoom400MenuItem";
			this.zoom400MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom400MenuItem.Tag = "4/1";
			this.zoom400MenuItem.Text = "400%";
			this.zoom400MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// zoom600MenuItem
			// 
			this.zoom600MenuItem.Name = "zoom600MenuItem";
			this.zoom600MenuItem.Size = new System.Drawing.Size(209, 22);
			this.zoom600MenuItem.Tag = "6/1";
			this.zoom600MenuItem.Text = "600%";
			this.zoom600MenuItem.Click += new System.EventHandler(this.ZoomSetValueMenuItemClick);
			// 
			// statusStripSpacer
			// 
			this.statusStripSpacer.Name = "statusStripSpacer";
			this.statusStripSpacer.Size = new System.Drawing.Size(599, 19);
			this.statusStripSpacer.Spring = true;
			// 
			// zoomStatusDropDownBtn
			// 
			this.zoomStatusDropDownBtn.DropDown = this.zoomMenuStrip;
			this.zoomStatusDropDownBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.zoomStatusDropDownBtn.Name = "zoomStatusDropDownBtn";
			this.zoomStatusDropDownBtn.Size = new System.Drawing.Size(64, 22);
			this.zoomStatusDropDownBtn.Text = "100%";
			// 
			// ImageEditorForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(785, 485);
			this.Controls.Add(this.topToolStripContainer);
			this.KeyPreview = true;
			this.Name = "ImageEditorForm";
			this.Activated += new System.EventHandler(this.ImageEditorFormActivated);
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ImageEditorFormFormClosing);
			this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ImageEditorFormKeyDown);
			this.Resize += new System.EventHandler(this.ImageEditorFormResize);
			this.topToolStripContainer.BottomToolStripPanel.ResumeLayout(true);
			this.topToolStripContainer.ContentPanel.ResumeLayout(true);
			this.topToolStripContainer.LeftToolStripPanel.ResumeLayout(true);
			this.topToolStripContainer.TopToolStripPanel.ResumeLayout(true);
			this.topToolStripContainer.ResumeLayout(true);
			this.statusStrip1.ResumeLayout(true);
			this.tableLayoutPanel1.ResumeLayout(true);
			this.toolsToolStrip.ResumeLayout(true);
			this.zoomMenuStrip.ResumeLayout(false);
			this.menuStrip1.ResumeLayout(true);
			this.destinationsToolStrip.ResumeLayout(true);
			this.propertiesToolStrip.ResumeLayout(true);
			this.fileSavedStatusContextMenu.ResumeLayout(true);
			this.ResumeLayout(false);
		}

		private ToolStripMenuItem invertToolStripMenuItem;
		private ToolStripMenuItem removeTransparencyToolStripMenuItem;
		private ToolStripButton btnResize;
		private ToolStripMenuItem grayscaleToolStripMenuItem;
		private ToolStripButton rotateCcwToolstripButton;
		private ToolStripButton rotateCwToolstripButton;
		private ToolStripMenuItem addBorderToolStripMenuItem;
		private ToolStripMenuItem tornEdgesToolStripMenuItem;
		private ToolStripMenuItem addDropshadowToolStripMenuItem;
		private ToolStripDropDownButton toolStripSplitButton1;
		private System.Windows.Forms.ToolStripStatusLabel dimensionsLabel;
		private ToolStripMenuItem insert_window_toolstripmenuitem;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
		private ToolStripMenuItem grayscaleHighlightMenuItem;
		private ToolStripMenuItem areaHighlightMenuItem;
		private ToolStripMenuItem textHighlightMenuItem;
		private ToolStripMenuItem magnifyMenuItem;
		private ToolStripMenuItem arrowHeadStartMenuItem;
		private ToolStripMenuItem arrowHeadEndMenuItem;
		private ToolStripMenuItem arrowHeadBothMenuItem;
		private ToolStripMenuItem arrowHeadNoneMenuItem;
		private BindableToolStripButton btnCancel;
		private BindableToolStripButton btnConfirm;
		private ToolStripButton btnApplyToImage;
		private ToolStripMenuItem selectAllToolStripMenuItem;
		private BindableToolStripDropDownButton highlightModeButton;
		private ToolStripButton btnCropDefault;
		private ToolStripButton btnCropVertical;
		private ToolStripButton btnCropHorizontal;
		private ToolStripButton btnCropAuto;
		private ToolStripLabel cutMarkLabel;
		private BindableToolStripDropDownButton cutMarkStyleButton;
		private ToolStripLabel toothHeightLabel;
		private ToolStripNumericUpDown toothHeightUpDown;
		private ToolStripLabel toothRangeLabel;
		private ToolStripNumericUpDown toothRangeUpDown;
		private ToolStripMenuItem cutMarkNoneMenuItem;
		private ToolStripMenuItem cutMarkLineMenuItem;
		private ToolStripMenuItem cutMarkZigZagMenuItem;
		private ToolStripMenuItem cutMarkWaveMenuItem;
		private ToolStripMenuItem cutMarkTornMenuItem;
		private ToolStripMenuItem pixelizeToolStripMenuItem;
		private ToolStripMenuItem blurToolStripMenuItem;
		private BindableToolStripDropDownButton obfuscateModeButton;
		private ToolStripButton btnHighlight;
		private ToolStripButton loadElementsButton;
		private ToolStripButton saveElementsButton;
		private FontFamilyComboBox fontFamilyComboBox;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
		private BindableToolStripButton shadowButton;
		private BindableToolStripButton fontItalicButton;
		private BindableToolStripButton fontBoldButton;
		private ToolStripNumericUpDown fontSizeUpDown;
		private ToolStripNumericUpDown brightnessUpDown;
		private ToolStripLabel brightnessLabel;
		private ToolStripMenuItem pluginToolStripMenuItem;
		private BindableToolStripDropDownButton arrowHeadsDropDownButton;
		private BindableToolStripDropDownButton counterShapeButton;
		private System.Windows.Forms.ToolStripMenuItem counterRoundedSquareMenuItem;
		private System.Windows.Forms.ToolStripMenuItem counterCircleMenuItem;
		private System.Windows.Forms.ToolStripMenuItem counterDropMenuItem;
		private System.Windows.Forms.ToolStripMenuItem counterClassicCircleMenuItem;

		private ToolStripNumericUpDown pixelSizeUpDown;
		private ToolStripLabel pixelSizeLabel;
		private ToolStripNumericUpDown magnificationFactorUpDown;
		private ToolStripLabel magnificationFactorLabel;
		private ToolStripNumericUpDown blurRadiusUpDown;
		private ToolStripLabel blurRadiusLabel;
		private ToolStripEx propertiesToolStrip;
		private ToolStripNumericUpDown lineThicknessUpDown;
		private ToolStripLabel counterLabel;
		private ToolStripNumericUpDown counterUpDown;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator14;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator15;
		private ToolStripButton btnFreehand;
		private ToolStripButton btnObfuscate;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator13;
		private ToolStripButton btnCrop;
		private ToolStripMenuItem openDirectoryMenuItem;
		private ToolStripMenuItem copyPathMenuItem;
		private System.Windows.Forms.ContextMenuStrip fileSavedStatusContextMenu;
		private ToolStripButton downToBottomButton;
		private ToolStripButton upToTopButton;
		private ToolStripButton downOneLevelButton;
		private ToolStripButton upOneLevelButton;
		private ToolStripButton btnCursor;
		private ToolStripEx toolsToolStrip;
		private ToolStripButton btnArrow;
		private ToolStripButton btnText;
		private ToolStripButton btnSpeechBubble;
		private ToolStripButton btnStepLabel;
		private ToolStripButton btnEmoji;
		private ToolStripButton btnLine;
		private ToolStripMenuItem aboutToolStripMenuItem;
		private ToolStripMenuItem helpToolStripMenuItem1;
		private ToolStripMenuItem helpToolStripMenuItem;
		private ToolStripMenuItem preferencesToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;
        private ToolStripMenuItem closeToolStripMenuItem;
        private ToolStripMenuItem closeAllToolStripMenuItem;
        private ToolStripMenuItem closeTabToolStripMenuItem;
        private Greenshot.Editor.Tabs.EditorTabStrip tabStrip;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
		private ToolStripMenuItem duplicateToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
		private ToolStripMenuItem fileStripMenuItem;
		private ToolStripMenuItem removeObjectToolStripMenuItem;
		private ToolStripMenuItem obfuscateTextToolStripMenuItem;
		private ToolStripMenuItem undoToolStripMenuItem;
		private ToolStripMenuItem redoToolStripMenuItem;
		private ToolStripMenuItem pasteToolStripMenuItem;
		private ToolStripMenuItem copyToolStripMenuItem;
		private ToolStripMenuItem cutToolStripMenuItem;
		private ToolStripMenuItem editToolStripMenuItem;
		private MenuStripEx menuStrip1;
		private System.Windows.Forms.ToolStripStatusLabel statusLabel;
		private System.Windows.Forms.StatusStrip statusStrip1;
		private ToolStripButton btnUndo;
		private ToolStripButton btnRedo;
		private ToolStripButton btnClipboard;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
		private ToolStripButton btnEllipse;
		private ToolStripAccentButton btnSave;
		private ToolStripDropDownButton lineThicknessButton;
		private ToolStripAlignmentButton textAlignmentButton;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator17;
		private ToolStripButton btnRect;
		private System.Windows.Forms.ToolStripContainer topToolStripContainer;
		private ToolStripEx destinationsToolStrip;
		private NonJumpingPanel panel1;
		private ToolStripColorButton btnFillColor;
		private ToolStripColorButton btnLineColor;
		private System.Windows.Forms.ContextMenuStrip zoomMenuStrip;
		private ToolStripMenuItem zoomInMenuItem;
		private ToolStripMenuItem zoomOutMenuItem;
		private System.Windows.Forms.ToolStripSeparator zoomMenuSeparator1;
		private ToolStripMenuItem zoomBestFitMenuItem;
		private System.Windows.Forms.ToolStripSeparator zoomMenuSeparator2;
		private ToolStripMenuItem zoom25MenuItem;
		private ToolStripMenuItem zoom50MenuItem;
		private ToolStripMenuItem zoom66MenuItem;
		private ToolStripMenuItem zoom75MenuItem;
		private System.Windows.Forms.ToolStripSeparator zoomMenuSeparator3;
		private ToolStripMenuItem zoomActualSizeMenuItem;
		private System.Windows.Forms.ToolStripSeparator zoomMenuSeparator4;
		private ToolStripMenuItem zoom200MenuItem;
		private ToolStripMenuItem zoom300MenuItem;
		private ToolStripMenuItem zoom400MenuItem;
		private ToolStripMenuItem zoom600MenuItem;
		private ToolStripDropDownButton zoomStatusDropDownBtn;
		private System.Windows.Forms.ToolStripStatusLabel statusStripSpacer;
	}
}
