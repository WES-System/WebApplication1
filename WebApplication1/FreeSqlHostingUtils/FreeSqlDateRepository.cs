using FreeSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreeSqlHostingUtils
{
    public class FreeSqlDateRepository<Object> : BaseRepository<Object, int>
    where Object : FreeSqlDateArgsBase
    {
        public FreeSqlDateRepository(IFreeSql fsql) : base(fsql, null, null) { }

        //在这里增加 CURD 以外的方法
    }
}
