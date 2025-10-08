namespace Imc.Gui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            PesoEntry.Text = string.Empty;
            EstaturaEntry.Text = string.Empty;
            SituacionNutricionallabel.Text = string.Empty;
            ImcLabel.Text = string.Empty;
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {

            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal estatura = Convert.ToDecimal(EstaturaEntry.Text);
            decimal imc= peso / (estatura*estatura);
            // El G6 marca cuantos numeros se desea en este caso son 6 numeros que se mostraran
            ImcLabel.Text = imc.ToString("G6");
            SituacionNutricionallabel.Text = DeterminaEstadoNutricional(imc);
        }

        private void OnLimpiarButtonClicked(object sender, EventArgs e)
        {
            PesoEntry.Text = string.Empty;
            EstaturaEntry.Text = string.Empty;
            SituacionNutricionallabel.Text = string.Empty;
            ImcLabel.Text=string.Empty;
        }
        private decimal IndiceDeMasaCorpotal(decimal peso, decimal estatura)
        {
            return peso / (estatura*estatura);
        }
        private string DeterminaEstadoNutricional(decimal imc) {

            // la m es para un sufijo de los decimales
            if (imc < 18.5m)
            {
                return "Peso bajo";
            }
            if (imc < 25m)
            {
                return "Peso normal";
            }
            if (imc < 30m) {
                return "Sobrepeso";
            }
            if (imc <40m){
                return "Obesidad";
            }
                return "Obesidad extrema";          
        }
    }
}
