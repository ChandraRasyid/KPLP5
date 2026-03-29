using System;
using System.Collections.Generic;
using System.Text;

namespace tpmodul5_103082400003
{
    //internal class DataGeneric
    //{
        public class DataGeneric<T>
        {
            private T data;
                public DataGeneric(T data)
            {
                this.data = data;
            }
            public void PrintData()
            {
                Console.WriteLine("Data yang tersimpan adalah : " + data);
            }
        }
    //}
}
