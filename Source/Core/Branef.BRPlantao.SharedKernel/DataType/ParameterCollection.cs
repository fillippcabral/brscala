using Conecti.Common.Collections;
using Newtonsoft.Json;

namespace Branef.BRPlantao.SharedKernel.DataType
{
    public class ParameterCollection : JsonList<Parameter>
    {
        public ParameterCollection() { }

        public ParameterCollection(IDictionary<string, string> values)
        {
            foreach (var item in values)
                Add(item.Key, item.Value);
        }

        public ParameterCollection(string parameterString)
        {
            AddRange(JsonConvert.DeserializeObject<ParameterCollection>(parameterString));
        }

        public void Add(string key, string value)
        {
            Add(new Parameter(key, value));
        }

        public string GetValue(string key)
        {
            var exists = (from n in this
                          where n.Key == key
                          select n).FirstOrDefault();

            if (exists != null)
                return exists.Value;

            return null;
        }

        public void SetValue(string key, string value)
        {
            var exists = (from n in this
                          where n.Key == key
                          select n).FirstOrDefault();

            if (exists != null)
            {
                exists.Value = value;
            }
            else
            {
                Add(key, value);
            }
        }

        public IDictionary<string, dynamic> ToDictionary()
        {
            var values = new Dictionary<string, dynamic>();

            foreach (var item in this)
            {
                values.Add(item.Key, item.Value);
            }

            return values;
        }

    }

    public class Parameter
    {
        public Parameter() { }

        public Parameter(string key, string value)
        {
            Key = key;
            Value = value;
        }

        public string Key { get; set; }

        public string Value { get; set; }
    }
}
