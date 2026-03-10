using System;
using System.Collections.Generic;
using System.Text;

class entreganormal : entrega
{
    public entreganormal(string remetente, DataEnvio, double peso, double distancia) : base(remetente, DataEnvio, peso, distancia, 2)
    {
    }
}