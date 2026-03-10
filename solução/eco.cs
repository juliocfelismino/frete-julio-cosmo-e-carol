using System;
using System.Collections.Generic;
using System.Text;

class entregaEco : entrega
{
    public entregaEco(string remetente, DataEnvio, double peso, double distancia) : base( remetente, DataEnvio, peso, distancia, 3)
    {
    }
}
