class GPS
{
    
    public string direcao { get; set; }
    public decimal distancia { get; set; }

    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public GPS(string direcao, decimal distancia)
    {
        while (direcao != "S")
        {
        this.direcao = direcao;
        this.distancia = distancia;
        mover();
            
        Console.WriteLine($"Latitude: {Latitude}, Longitude: {Longitude}");
        Console.WriteLine("Editar localização? (digite a direção e distancia, 'S' tecla para sair)");
        direcao = Console.ReadLine();
        distancia = decimal.Parse(Console.ReadLine());
        }
        
    }

     private void AjustLat()
    {
        if (Latitude > 90)
        {
            Latitude = -90 + (Latitude - 90);
        }
        else if (Latitude < -90)
        {
            Latitude = 90 + (Latitude + 90);
        }
    }

    private void AjustLong()
    {
        if (Longitude > 180)
        {
            Longitude = -180 + (Longitude - 180);
        }
        else if (Longitude < -180)
        {
            Longitude = 180 + (Longitude + 180);
        }
    }

    private void mover()
    {
        if (direcao == "Norte")
            {
                Latitude += distancia;
                AjustLat();
            }
            else if (direcao == "Sul")
            {
                Latitude -= distancia;
                AjustLat();
            }
            else if (direcao == "Leste")
            {
                Longitude += distancia;
                AjustLong();
            }
            else if (direcao == "Oeste")
            {
                Longitude -= distancia;
                AjustLong();
            }
    }

    
}












// public class LocalizacaoClass
// {
//     public decimal Latitude { get; set; }
//     public decimal Longitude { get; set; }

//     public LocalizacaoClass(decimal latitude, decimal longitude)
//     {
//         Latitude = latitude;
//         Longitude = longitude;
//     }

//     public void MoverNorte(decimal distancia)
//     {
//         Latitude += distancia;
//         AjustarLatitude();
//     }

//     public void MoverSul(decimal distancia)
//     {
//         Latitude -= distancia;
//         AjustarLatitude();
//     }

//     public void MoverLeste(decimal distancia)
//     {
//         Longitude += distancia;
//         AjustarLongitude();
//     }

//     public void MoverOeste(decimal distancia)
//     {
//         Longitude -= distancia;
//         AjustarLongitude();
//     }

//     private void AjustarLatitude()
//     {
//         if (Latitude > 90)
//             Latitude = -90 + (Latitude - 90);
//         else if (Latitude < -90)
//             Latitude = 90 + (Latitude + 90);
//     }

//     private void AjustarLongitude()
//     {
//         if (Longitude > 180)
//             Longitude = -180 + (Longitude - 180);
//         else if (Longitude < -180)
//             Longitude = 180 + (Longitude + 180);
//     }
// }