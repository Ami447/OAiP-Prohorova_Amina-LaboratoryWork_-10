using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trizbd67
{
    public partial class AptekaEntities
    {
        private static AptekaEntities _context;

        public static AptekaEntities GetContext()
        {
            if (_context == null)
                _context = new AptekaEntities();

            return _context;
        }
    }
}
