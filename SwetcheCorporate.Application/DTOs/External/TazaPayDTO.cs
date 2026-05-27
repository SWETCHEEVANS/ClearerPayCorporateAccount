using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SwetcheCorporate.Application.DTOs.External
{
    public class TazaPayDTO { }

    public class TazapayVirtualAcctountRequestDto
    {
        public string type { get; set; }
        public string payment_method_type { get; set; }
        public string country { get; set; }
        public List<string> currencies { get; set; }
        public string description { get; set; }
        public string alias { get; set; }
    }
}
