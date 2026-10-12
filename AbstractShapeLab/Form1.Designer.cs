namespace AbstractShapeLab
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
            labelShapeType = new Label();
            comboBoxShapeType = new ComboBox();
            labelColor = new Label();
            textBoxColor = new TextBox();
            labelRadius = new Label();
            textBoxRadius = new TextBox();
            labelLength = new Label();
            textBoxLength = new TextBox();
            labelWidth = new Label();
            textBoxWidth = new TextBox();
            buttonAddShape = new Button();
            buttonShowShapes = new Button();
            buttonClear = new Button();
            listBoxShapes = new ListBox();
            SuspendLayout();
            // 
            // labelShapeType
            // 
            labelShapeType.AutoSize = true;
            labelShapeType.Location = new Point(43, 50);
            labelShapeType.Name = "labelShapeType";
            labelShapeType.Size = new Size(67, 15);
            labelShapeType.TabIndex = 0;
            labelShapeType.Text = "Shape Type";
            // 
            // comboBoxShapeType
            // 
            comboBoxShapeType.FormattingEnabled = true;
            comboBoxShapeType.Items.AddRange(new object[] { "Circle", "Rectangle" });
            comboBoxShapeType.Location = new Point(149, 47);
            comboBoxShapeType.Name = "comboBoxShapeType";
            comboBoxShapeType.Size = new Size(121, 23);
            comboBoxShapeType.TabIndex = 1;
            // 
            // labelColor
            // 
            labelColor.AutoSize = true;
            labelColor.Location = new Point(43, 103);
            labelColor.Name = "labelColor";
            labelColor.Size = new Size(36, 15);
            labelColor.TabIndex = 2;
            labelColor.Text = "Color";
            // 
            // textBoxColor
            // 
            textBoxColor.BorderStyle = BorderStyle.FixedSingle;
            textBoxColor.Location = new Point(149, 96);
            textBoxColor.Name = "textBoxColor";
            textBoxColor.Size = new Size(100, 23);
            textBoxColor.TabIndex = 3;
            // 
            // labelRadius
            // 
            labelRadius.AutoSize = true;
            labelRadius.Location = new Point(48, 165);
            labelRadius.Name = "labelRadius";
            labelRadius.Size = new Size(42, 15);
            labelRadius.TabIndex = 4;
            labelRadius.Text = "Radius";
            // 
            // textBoxRadius
            // 
            textBoxRadius.BorderStyle = BorderStyle.FixedSingle;
            textBoxRadius.Location = new Point(149, 153);
            textBoxRadius.Name = "textBoxRadius";
            textBoxRadius.Size = new Size(100, 23);
            textBoxRadius.TabIndex = 5;
            // 
            // labelLength
            // 
            labelLength.AutoSize = true;
            labelLength.Location = new Point(43, 219);
            labelLength.Name = "labelLength";
            labelLength.Size = new Size(44, 15);
            labelLength.TabIndex = 6;
            labelLength.Text = "Length";
            // 
            // textBoxLength
            // 
            textBoxLength.BorderStyle = BorderStyle.FixedSingle;
            textBoxLength.Location = new Point(149, 211);
            textBoxLength.Name = "textBoxLength";
            textBoxLength.Size = new Size(100, 23);
            textBoxLength.TabIndex = 7;
            // 
            // labelWidth
            // 
            labelWidth.AutoSize = true;
            labelWidth.Location = new Point(48, 273);
            labelWidth.Name = "labelWidth";
            labelWidth.Size = new Size(39, 15);
            labelWidth.TabIndex = 8;
            labelWidth.Text = "Width";
            // 
            // textBoxWidth
            // 
            textBoxWidth.BorderStyle = BorderStyle.FixedSingle;
            textBoxWidth.Location = new Point(149, 270);
            textBoxWidth.Name = "textBoxWidth";
            textBoxWidth.Size = new Size(100, 23);
            textBoxWidth.TabIndex = 9;
            // 
            // buttonAddShape
            // 
            buttonAddShape.Location = new Point(48, 332);
            buttonAddShape.Name = "buttonAddShape";
            buttonAddShape.Size = new Size(75, 23);
            buttonAddShape.TabIndex = 10;
            buttonAddShape.Text = "Add Shape";
            buttonAddShape.UseVisualStyleBackColor = true;
            // 
            // buttonShowShapes
            // 
            buttonShowShapes.Location = new Point(238, 332);
            buttonShowShapes.Name = "buttonShowShapes";
            buttonShowShapes.Size = new Size(90, 23);
            buttonShowShapes.TabIndex = 11;
            buttonShowShapes.Text = "Show Shapes";
            buttonShowShapes.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(140, 403);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(75, 23);
            buttonClear.TabIndex = 12;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            // 
            // listBoxShapes
            // 
            listBoxShapes.FormattingEnabled = true;
            listBoxShapes.ItemHeight = 15;
            listBoxShapes.Location = new Point(433, 50);
            listBoxShapes.Name = "listBoxShapes";
            listBoxShapes.Size = new Size(320, 154);
            listBoxShapes.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBoxShapes);
            Controls.Add(buttonClear);
            Controls.Add(buttonShowShapes);
            Controls.Add(buttonAddShape);
            Controls.Add(textBoxWidth);
            Controls.Add(labelWidth);
            Controls.Add(textBoxLength);
            Controls.Add(labelLength);
            Controls.Add(textBoxRadius);
            Controls.Add(labelRadius);
            Controls.Add(textBoxColor);
            Controls.Add(labelColor);
            Controls.Add(comboBoxShapeType);
            Controls.Add(labelShapeType);
            Name = "Form1";
            Text = "Shape Area Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelShapeType;
        private ComboBox comboBoxShapeType;
        private Label labelColor;
        private TextBox textBoxColor;
        private Label labelRadius;
        private TextBox textBoxRadius;
        private Label labelLength;
        private TextBox textBoxLength;
        private Label labelWidth;
        private TextBox textBoxWidth;
        private Button buttonAddShape;
        private Button buttonShowShapes;
        private Button buttonClear;
        private ListBox listBoxShapes;
    }
}
