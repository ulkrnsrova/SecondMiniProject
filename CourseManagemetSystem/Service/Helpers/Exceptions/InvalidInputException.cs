using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Helpers.Exceptions
{
    public class InvalidInputException:Exception
    {
        public InvalidInputException(string message) : base(message)
        {

        }
    }
}
