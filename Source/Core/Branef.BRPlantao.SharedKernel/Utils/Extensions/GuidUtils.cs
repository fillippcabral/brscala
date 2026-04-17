namespace Branef.BRPlantao.SharedKernel.Utils.Extensions
{
    public static class GuidUtils
    {
        public static bool HasNoEmpty(this IEnumerable<Guid> ids)
        {
            return ids != null && !ids.Contains(Guid.Empty);
        }

        public static bool HasNoDuplicates(this IEnumerable<Guid> ids)
        {
            if (ids is null)
                return true;

            var seen = new HashSet<Guid>();
            return ids.All(id => seen.Add(id));
        }
    }
}
