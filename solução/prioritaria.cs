using System;
using System.Collections.Generic;
using System.Text;

class entregaPrioritaria : entrega
{
    public entregaPrioritaria(string remetente, DataEnvio, double peso, double distancia) : base(remetente, DataEnvio, peso, distancia, 0.5)
    {
    }
}
