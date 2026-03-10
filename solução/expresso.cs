using System;
using System.Collections.Generic;
using System.Text;

class entregaexpresso : entrega
{
    public entregaexpresso(string remetente, DataEnvio, double peso, double distancia) : base(remetente, Dataenvio, peso, distancia, 1)
    {
    }
}
