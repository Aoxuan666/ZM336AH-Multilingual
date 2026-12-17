using System.Resources;

namespace Language
{
    class Langu
    {
        public static ResourceManager rm = new ResourceManager("Seprays.EdgeFound.Resources.Resource", typeof(Seprays.EdgeFound.Resources.Resource).Assembly);
        private static Langu Lang = null;
        public void changeL(int index)
        {
          //  当前语言序号 0：中文 1：英文
            if (index == 0)
                rm = new ResourceManager("Seprays.EdgeFound.Resources.Resource", typeof(Seprays.EdgeFound.Resources.Resource).Assembly);
            else
                rm = new ResourceManager("Seprays.EdgeFound.Resources.ResourceEn", typeof(Seprays.EdgeFound.Resources.ResourceEn).Assembly);


        }
        public static Langu Langst()
        {
            if (Lang == null)
                Lang = new Langu();
            return Lang;



        }

    }
}

