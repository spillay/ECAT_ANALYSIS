using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Nop.Plugin.SITA.ECatalogue.Models
{
    public class PGRowModel
    {
        public List<string> DocumentNames { get; set; }
        public string Goal { get; set; }
        public int Points { get; set; }
        public int Percentage { get; set; }
    }
    public class PGRowInputModel
    {
        public PGRowModel Row { get; set; }
        public Dictionary<string, string> Goals { get; set; }
        public List<string> DocumentNames { get; set; }
        public int Points { get; set; }
        public string Placeholder { get; set; }
        public  int RowIndex { get; set; }
    }

    public partial class PreferentialGoalsModel
    {
        public PreferentialGoalsModel()
        {
            Rows = new List<PGRowModel>();
        }

        public int MaxTotalPoints { get; set; }
        public List<PGRowModel> Rows { get; set; }

        public Event Event { get; set; }
        public Dictionary<string, string> Goals { get; set; }
        public List<string> DocumentNames { get; set; }
        public string Convert() {
            return JsonConvert.SerializeObject(this);
        }
        static public PreferentialGoalsModel FromJson(string json) {
            return JsonConvert.DeserializeObject<PreferentialGoalsModel>(json);
        }
    }
}
