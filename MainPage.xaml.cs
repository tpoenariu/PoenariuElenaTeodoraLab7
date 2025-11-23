namespace PoenariuElenaTeodoraLab7
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnSalut_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
                lblMesaj.Text = "Te rog introdu un nume!";
            else
                lblMesaj.Text = $"Salut, {txtNume.Text}!";
        }
    }
}
