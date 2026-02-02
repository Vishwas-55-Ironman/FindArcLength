using System.Drawing.Drawing2D;

namespace FindArcLength;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.DoubleBuffered = true; // Reduce flicker for gradient
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        cmbType.SelectedIndex = 0; // Default to Dia
        cmbPrecision.SelectedIndex = 2; // Default to 1/16
    }

    private void btnCalculate_Click(object sender, EventArgs e)
    {
        try
        {
            double value = Methods.ParseValue(txtValue.Text);
            double angle = 0;
            
            // Handle angle with up to two decimals
            if (!double.TryParse(txtAngle.Text, out angle))
            {
                MessageBox.Show("Please enter a valid numeric angle.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool isDiameter = cmbType.SelectedItem.ToString() == "Dia";
            string precision = cmbPrecision.SelectedItem.ToString();

            double arcLength = Methods.CalculateArcLength(value, isDiameter, angle);
            string formatted = Methods.FormatToPrecision(arcLength, precision);

            lblResult.Text = $"Arc Length: {formatted}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Form1_Paint(object sender, PaintEventArgs e)
    {
        // Draw gradient background
        using (LinearGradientBrush brush = new LinearGradientBrush(
            this.ClientRectangle,
            Color.FromArgb(255, 209, 237), // Light Pink
            Color.FromArgb(127, 184, 255), // Light Blue
            45F))
        {
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        this.Invalidate(); // Redraw gradient on resize
    }
}

