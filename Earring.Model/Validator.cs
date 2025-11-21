using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Earring.Model
{
    public static class Validator
    {
        public static bool ValidateParameter(Parameter<float> parameter,  float value)
        {


            return (parameter.MaxValue >= value) && (value >= parameter.MinValue);
        }

    }
}
