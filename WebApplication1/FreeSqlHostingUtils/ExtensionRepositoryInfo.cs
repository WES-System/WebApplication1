using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreeSqlHostingUtils
{
    public static class ExtensionRepositoryInfo
    {
        public static async Task<T_object> Insert<T_object>(this T_object t_object,bool boolofSubtables = false)
        where T_object : FreeSqlDateArgsBase, new()
        {
            FreeSqlControl freeSqlContortBase = FreeSqlControl.GetInstance();
            return await freeSqlContortBase.InsertAsync(t_object, boolofSubtables);
        }
        public static async Task<T_object> Delete<T_object>(this T_object t_object,int numberOfSubtables = 0)
        where T_object : FreeSqlDateArgsBase, new()
        {
            FreeSqlControl freeSqlContortBase = FreeSqlControl.GetInstance();
            return await freeSqlContortBase.DeleteAsync(t_object, numberOfSubtables);
        }
        public static async Task<T_object> Update<T_object>(this T_object t_object, bool boolofSubtables = false)
        where T_object : FreeSqlDateArgsBase, new()
        {
            FreeSqlControl freeSqlContortBase = FreeSqlControl.GetInstance();
            return await freeSqlContortBase.UpdateAsync(t_object, boolofSubtables);
        }
        public static async Task<T_object> Select<T_object>(this T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            FreeSqlControl freeSqlContortBase = FreeSqlControl.GetInstance();
            return await freeSqlContortBase.SelectAsync(t_object);
        }

        public static async Task<bool> ListenerAdd<T_object>(this T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            FreeSqlControl freeSqlContortBase = FreeSqlControl.GetInstance();
            return await freeSqlContortBase.ListenerAddAsync(t_object);
        }
        public static async Task<bool> ListenerDelete<T_object>(this T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            FreeSqlControl freeSqlContortBase = FreeSqlControl.GetInstance();
            return await freeSqlContortBase.ListenerDeleteAsync(t_object);
        }
        public static async Task<bool> ListenerClear<T_object>(this T_object t_object)
        where T_object : FreeSqlDateArgsBase, new()
        {
            FreeSqlControl freeSqlContortBase = FreeSqlControl.GetInstance();
            return await freeSqlContortBase.ListenerClearAsync(t_object);
        }
    }
}
