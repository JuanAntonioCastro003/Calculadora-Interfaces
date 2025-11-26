namespace CalculadoraMaorí;

using Dangl.Calculator;

public partial class CalculadoraMaori : ContentPage
{
    string current = "";

    public CalculadoraMaori()
    {
        InitializeComponent();
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        var b = (Button)sender;
        var text = b.Text;

        if (text == "AC")
        {
            current = "";
            Display.Text = "0";
            return;
        }

        if (text == "=")
        {
            try
            {
                var result = Calculator.Calculate(current);
                Display.Text = result.Result.ToString();
                current = result.Result.ToString();
            }
            catch
            {
                Display.Text = "Error";
                current = "";
            }
            return;
        }

        if (text == "⌫")
        {
            if (current.Length > 0)
                current = current[..^1];

            Display.Text = current == "" ? "0" : current;
            return;
        }

        current += text;
        Display.Text = current;
    }
}