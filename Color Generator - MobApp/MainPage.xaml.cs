
namespace Color_Generator___MobApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            var red = sldRed.Value;
            var green = sldGreen.Value;
            var blue = sldBlue.Value;

            Color color = Color.FromRgb(red, green, blue);

            SetColor(color);                 
        }
        private void txtHex_Completed(object sender, EventArgs e)
        {
            var input = txtHex.Text?.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            if (!input.StartsWith("#"))
                input = "#" + input;

            bool IsHexChar(char c) =>
                (c >= '0' && c <= '9') ||
                (c >= 'A' && c <= 'F') ||
                (c >= 'a' && c <= 'f');

            bool IsValidHex(string hex) => hex.All(IsHexChar);

            string hexPart = input.Substring(1);

            if (hexPart.Length == 3) // #RGB shorthand
            {
                hexPart = string.Concat(hexPart.Select(c => new string(c, 2)));
            }
            else if (hexPart.Length >= 4 && hexPart.Length < 6) // length 4 or 5
            {
                // Pad the hex string to length 6 by repeating last char
                hexPart = hexPart.PadRight(6, hexPart.Last());
            }
            else if (hexPart.Length != 6)
            {
                DisplayAlert("Error", "Invalid HEX code length. Use 3 to 6 hex digits.", "OK");
                return;
            }

            if (!IsValidHex(hexPart))
            {
                DisplayAlert("Error", "Invalid HEX code characters.", "OK");
                return;
            }

            int r = Convert.ToInt32(hexPart.Substring(0, 2), 16);
            int g = Convert.ToInt32(hexPart.Substring(2, 2), 16);
            int b = Convert.ToInt32(hexPart.Substring(4, 2), 16);

            var color = Color.FromRgb(r / 255.0, g / 255.0, b / 255.0);
            SetColor(color);

            sldRed.Value = color.Red;
            sldGreen.Value = color.Green;
            sldBlue.Value = color.Blue;
        }
        private void SetColor(Color color)
        {
            btnRandom.BackgroundColor = color;
            Container.BackgroundColor = color;
            lblHex.Text = color.ToHex();        
        }

        private void btnRandom_Clicked(object sender, EventArgs e)
        {
            var rand = new Random();

            var color = Color.FromRgb(
                rand.Next(0, 256),
                rand.Next(0, 256),
                rand.Next(0, 256));

            SetColor(color);

            sldRed.Value = color.Red;
            sldGreen.Value = color.Green;
            sldBlue.Value = color.Blue;

        }
       
    }
}
