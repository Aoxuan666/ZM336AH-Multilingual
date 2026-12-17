using Seprays.Core;
using Seprays.Cutting.Task;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting
{
   public class CutTaskFactory
    {
        public static ICut CreateInstance(DevicesType type)
        {
            ICut cut = null;
            switch (type)
            {
                case DevicesType.ZM360AT:
                    cut = new CutTask();
                    break;
                default:
                    cut = new CutTask();
                    break;
            }
            return cut;
        }
    }
}
