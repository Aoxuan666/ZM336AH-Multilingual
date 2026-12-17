using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using System.Reflection;
using Seprays.Palletize;
using Seprays.Core;
using System.Windows;
using System.Security;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace ZMSYSTEM.Common
{
    public class BinaryFormatterClass
    {
        private static object _saveObject = new object();
        public static string filename;
        public static BinaryFormatter binaryFormatter = new BinaryFormatter();
        [HandleProcessCorruptedStateExceptions]
        [SecurityCritical]
        public static void Serialize(object obj)
        {
            lock (_saveObject)
            {
                try
                {
                   
                    
                    FileStream fileStream = new FileStream(filename, FileMode.OpenOrCreate);
                    //binaryFormatter = new BinaryFormatter();
                    binaryFormatter.Serialize(fileStream, obj);
                    fileStream.Close();
                    fileStream.Dispose();
                    //Thread.Sleep(200);
                }
                catch (Exception ex)
                {
                    LoggerHelper.Logger.Error(Lang.T("保存工程文件异常"), ex);
                }
            }
        }

        [HandleProcessCorruptedStateExceptions]
        [SecurityCritical]
        public static object Deserialize()
        {
            FileStream fileStream=null;
            try
            {
                //BinaryFormatter binaryFormatter = new BinaryFormatter();
                 fileStream = new FileStream(filename, FileMode.Open);
                binaryFormatter.Binder = new UBinder();

                object obj = binaryFormatter.Deserialize(fileStream);


                fileStream.Close();
                fileStream.Dispose();
                return obj;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                fileStream?.Close();
                fileStream?.Dispose();
                return null;
            }

        }


        public class UBinder : SerializationBinder
        {
           
            public override Type BindToType(string assemblyName, string typeName)
            {
               

                Type typeToDeserialize = null; 
                String assemVer1 = Assembly.GetExecutingAssembly().FullName;

                typeToDeserialize = Type.GetType(String.Format("{0}, {1}",
                    typeName, assemVer1));

                return typeToDeserialize;
            }
        }
    }
}
