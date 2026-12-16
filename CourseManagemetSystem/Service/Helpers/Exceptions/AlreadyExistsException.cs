using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Helpers.Exceptions
{
    public class AlreadyExistsException:Exception
    {
        public AlreadyExistsException(string message) : base(message)
        {

        }
    }
}
