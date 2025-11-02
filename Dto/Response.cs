using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarianTablet.Shared.Dto
{
	public class Response
	{
		public string status {  get; set; }
		public string message { get; set; }
		public object data { get; set; }
	}
}
