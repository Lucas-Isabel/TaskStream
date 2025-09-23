using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskStream.Contract.Model.DTO
{
    public class UserDTO: BaseIdentifiableClass
    {
        public string Url {  get; set; }
        public List<ColumnsDataDTO> Columns { get; set; }
    }
}
