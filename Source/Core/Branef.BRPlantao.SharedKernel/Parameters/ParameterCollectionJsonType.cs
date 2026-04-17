using System;
using System.Collections.Generic;
using System.Data.Common;
using NHibernate;
using NHibernate.Engine;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;
using Branef.BRPlantao.SharedKernel.DataType;
using Newtonsoft.Json;

namespace Branef.BRPlantao.SharedKernel.Parameters
{
    public class ParameterCollectionJsonType : IUserType
    {
        private static readonly SqlType[] _sqlTypes = { new SqlType(System.Data.DbType.String) };

        public SqlType[] SqlTypes => _sqlTypes;
        public Type ReturnedType => typeof(ParameterCollection);
        public bool IsMutable => true;

        public object NullSafeGet(DbDataReader rs, string[] names, ISessionImplementor session, object owner)
        {
            var json = NHibernateUtil.String.NullSafeGet(rs, names, session, owner) as string;

            if (string.IsNullOrWhiteSpace(json))
                return new ParameterCollection();

            try
            {
                var coll = JsonConvert.DeserializeObject<ParameterCollection>(json);
                return coll ?? new ParameterCollection();
            }
            catch
            {
                return new ParameterCollection(json);
            }
        }

        public void NullSafeSet(DbCommand cmd, object value, int index, ISessionImplementor session)
        {
            string toStore = null;

            if (value is ParameterCollection coll)
            {
                toStore = JsonConvert.SerializeObject(coll);
            }
            else if (value is string s && !string.IsNullOrWhiteSpace(s))
            {
                toStore = s;
            }

            NHibernateUtil.String.NullSafeSet(cmd, toStore, index, session);
        }

        public object DeepCopy(object value)
        {
            if (value == null) return null;
            var json = JsonConvert.SerializeObject(value);
            return JsonConvert.DeserializeObject<ParameterCollection>(json);
        }

        public object Replace(object original, object target, object owner) => DeepCopy(original);
        public object Assemble(object cached, object owner) => DeepCopy(cached);
        public object Disassemble(object value) => DeepCopy(value);

        public new bool Equals(object x, object y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x == null || y == null) return false;
            var jx = JsonConvert.SerializeObject(x);
            var jy = JsonConvert.SerializeObject(y);
            return string.Equals(jx, jy, StringComparison.Ordinal);
        }

        public int GetHashCode(object x)
        {
            if (x == null) return 0;
            return JsonConvert.SerializeObject(x).GetHashCode(StringComparison.Ordinal);
        }
    }
}
