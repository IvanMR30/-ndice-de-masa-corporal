using Imc.Model;
namespace Imc.Gui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            LimpiarInformacion();
        }

        private void LimpiarInformacion()
        {
            PesoEntry.Text = string.Empty;
            EstaturaEntry.Text = string.Empty;
            SituacionNutricionallabel.Text = string.Empty;
            ImcLabel.Text = string.Empty;
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {

            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal estatura = Convert.ToDecimal(EstaturaEntry.Text);
            decimal imc= IndiceDeMasaCorporalLib.IndiceDeMasaCorporal(peso, estatura);
            // El G6 marca cuantos numeros se desea en este caso son 6 numeros que se mostraran
            ImcLabel.Text = imc.ToString("G6");
            SituacionNutricionallabel.Text = IndiceDeMasaCorporalLib.DeterminaEstadoNutricional(imc);
        }

        private void OnLimpiarButtonClicked(object sender, EventArgs e)
        {
            LimpiarInformacion();
        }
        
    }
}
