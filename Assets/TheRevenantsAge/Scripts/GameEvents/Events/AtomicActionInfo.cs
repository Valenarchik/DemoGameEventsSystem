using System.Collections.Generic;
using System.Linq;
using CustomUtilities;

namespace TheRevenantsAge.GameEvents
{
    public sealed class AtomicActionInfo
    {
        public static readonly AtomicActionInfo Empty = new();

        private string value;

        public void SetStringValue(string value)
        {
            this.value = value;
        }
        
        public static AtomicActionInfo Merge(params AtomicActionInfo[] infos)
        {
            var result = "";

            foreach (var atomicAction in infos)
            {
                result += $"{atomicAction.value}\n";
            }
            
            return new AtomicActionInfo()
            {
                value = result
            };
        }

        public Dictionary<string, object> AsDictionary()
        {
            return Converter.AsDictionary(this);
        }
    }
}