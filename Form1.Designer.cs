namespace FindArcLength;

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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblEnter = new System.Windows.Forms.Label();
        this.cmbType = new System.Windows.Forms.ComboBox();
        this.txtValue = new System.Windows.Forms.TextBox();
        this.lblAngle = new System.Windows.Forms.Label();
        this.txtAngle = new System.Windows.Forms.TextBox();
        this.btnCalculate = new System.Windows.Forms.Button();
        this.cmbPrecision = new System.Windows.Forms.ComboBox();
        this.lblResult = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
        this.lblTitle.Location = new System.Drawing.Point(130, 30);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(326, 45);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Arc Length Calculator";
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        // 
        // lblEnter
        // 
        this.lblEnter.AutoSize = true;
        this.lblEnter.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.lblEnter.Location = new System.Drawing.Point(50, 110);
        this.lblEnter.Name = "lblEnter";
        this.lblEnter.Size = new System.Drawing.Size(46, 21);
        this.lblEnter.TabIndex = 1;
        this.lblEnter.Text = "Enter";
        this.lblEnter.BackColor = System.Drawing.Color.Transparent;
        // 
        // cmbType
        // 
        this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbType.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.cmbType.FormattingEnabled = true;
        this.cmbType.Items.AddRange(new object[] {
        "Dia",
        "Rad"});
        this.cmbType.Location = new System.Drawing.Point(120, 107);
        this.cmbType.Name = "cmbType";
        this.cmbType.Size = new System.Drawing.Size(80, 29);
        this.cmbType.TabIndex = 2;
        // 
        // txtValue
        // 
        this.txtValue.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.txtValue.Location = new System.Drawing.Point(210, 107);
        this.txtValue.Name = "txtValue";
        this.txtValue.Size = new System.Drawing.Size(150, 29);
        this.txtValue.TabIndex = 3;
        // 
        // lblAngle
        // 
        this.lblAngle.AutoSize = true;
        this.lblAngle.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.lblAngle.Location = new System.Drawing.Point(50, 160);
        this.lblAngle.Name = "lblAngle";
        this.lblAngle.Size = new System.Drawing.Size(91, 21);
        this.lblAngle.TabIndex = 4;
        this.lblAngle.Text = "Enter Angle";
        this.lblAngle.BackColor = System.Drawing.Color.Transparent;
        // 
        // txtAngle
        // 
        this.txtAngle.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.txtAngle.Location = new System.Drawing.Point(210, 157);
        this.txtAngle.Name = "txtAngle";
        this.txtAngle.Size = new System.Drawing.Size(150, 29);
        this.txtAngle.TabIndex = 5;
        // 
        // btnCalculate
        // 
        this.btnCalculate.BackColor = System.Drawing.Color.DeepSkyBlue;
        this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCalculate.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
        this.btnCalculate.ForeColor = System.Drawing.Color.White;
        this.btnCalculate.Location = new System.Drawing.Point(210, 210);
        this.btnCalculate.Name = "btnCalculate";
        this.btnCalculate.Size = new System.Drawing.Size(150, 45);
        this.btnCalculate.TabIndex = 6;
        this.btnCalculate.Text = "Calculate";
        this.btnCalculate.UseVisualStyleBackColor = false;
        this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
        // 
        // cmbPrecision
        // 
        this.cmbPrecision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbPrecision.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.cmbPrecision.FormattingEnabled = true;
        this.cmbPrecision.Items.AddRange(new object[] {
        "1/4",
        "1/8",
        "1/16",
        "1/32",
        "1/64"});
        this.cmbPrecision.Location = new System.Drawing.Point(380, 220);
        this.cmbPrecision.Name = "cmbPrecision";
        this.cmbPrecision.Size = new System.Drawing.Size(80, 29);
        this.cmbPrecision.TabIndex = 7;
        // 
        // lblResult
        // 
        this.lblResult.AutoSize = true;
        this.lblResult.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
        this.lblResult.Location = new System.Drawing.Point(210, 280);
        this.lblResult.Name = "lblResult";
        this.lblResult.Size = new System.Drawing.Size(0, 25);
        this.lblResult.TabIndex = 8;
        this.lblResult.BackColor = System.Drawing.Color.Transparent;
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(600, 400);
        this.Controls.Add(this.lblResult);
        this.Controls.Add(this.cmbPrecision);
        this.Controls.Add(this.btnCalculate);
        this.Controls.Add(this.txtAngle);
        this.Controls.Add(this.lblAngle);
        this.Controls.Add(this.txtValue);
        this.Controls.Add(this.cmbType);
        this.Controls.Add(this.lblEnter);
        this.Controls.Add(this.lblTitle);
        this.Name = "Form1";
        this.Text = "Arc Length Calculator";
        this.Load += new System.EventHandler(this.Form1_Load);
        this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblEnter;
    private System.Windows.Forms.ComboBox cmbType;
    private System.Windows.Forms.TextBox txtValue;
    private System.Windows.Forms.Label lblAngle;
    private System.Windows.Forms.TextBox txtAngle;
    private System.Windows.Forms.Button btnCalculate;
    private System.Windows.Forms.ComboBox cmbPrecision;
    private System.Windows.Forms.Label lblResult;
}
