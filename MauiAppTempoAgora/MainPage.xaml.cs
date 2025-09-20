using System.Numerics;
using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        
    

        public MainPage()
        {
            InitializeComponent();
        }
        
        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {

                if(!string.IsNullOrEmpty(txt_cidade.Text))
                    
                {
                    if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                    {
                        await DisplayAlert("Sem conexão", "Conecte-se a internet para consultar a previsão", "OK");
                        return;
                    }

                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);
                    lbl_res.Text = "";
                    if (t != null) 
                    {
                        
                        lbl_temp_max.Text = $" {t.temp_max}°C";
                        lbl_temp_min.Text = $" {t.temp_min}°C";
                        lbl_description.Text =  t.description;
                        lbl_lat_lon.Text = $"Latitude: {t.lat} | Longitude: {t.lon}";
                        lbl_sun.Text = $"Nascer do Sol: {t.sunrise} | Pôr do Sol: {t.sunset}";
                        lbl_wind_visibility.Text = $"Velocidade do vento: {t.speed} | Visibilidade: {t.visibility}";
                        img_temp_max.IsVisible = true;
                        img_temp_min.IsVisible = true;
                    } else
                    {

                        lbl_res.Text = $"Cidade '{txt_cidade.Text}' não encontrada. Certifique-se que o nome foi escrito corretamente";
                    }

                } else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }

            } catch(Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }
    }

}
