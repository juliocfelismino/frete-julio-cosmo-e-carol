using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

class entrega
{
    public string Remetente { get; set; }
    public DateTime DataEnvio { get; set; } 
    public double Peso { get; set; }
    public double Distancia { get; set; }
   
   

        protected double Coeficiente;

    public entrega(string remetente, DateTime DataEnvio, double peso, double distancia)
    {
        Remetente = remetente;
        DataEnvio = DataEnvio;
        Peso = peso;
        Distancia = distancia;
        Coeficiente = Coeficiente; 

     
    }
    public double CalcularPreco()
    { return (Distancia * 10 + Peso / 10) / Coeficiente;  
    }
    public string GerarCodigo ()
    { return Remetente + DataEnvio.ToString("yyyyMMdd") + Peso;
    }
}
